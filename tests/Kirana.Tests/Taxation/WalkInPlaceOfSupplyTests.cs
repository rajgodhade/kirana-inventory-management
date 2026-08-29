using Kirana.Application.Authentication;
using Kirana.Application.Billing;
using Kirana.Application.Purchasing;
using Kirana.Application.Reports;
using Kirana.Application.Returns;
using Kirana.Application.Taxation;
using Kirana.Domain.Entities;
using Kirana.Domain.Taxation;
using Kirana.Infrastructure.Persistence;
using Kirana.Tests.TestSupport;
using Microsoft.EntityFrameworkCore;

namespace Kirana.Tests.Taxation;

/// <summary>
/// Phase 18C. A captured walk-in sale has no recipient on record, so the historical store state is
/// the place-of-supply evidence and the supply is intra-state. The rule is evidence-based: it never
/// fires for legacy transactions, never consults current master data, and never touches purchases.
/// </summary>
public sealed class WalkInPlaceOfSupplyTests : IDisposable
{
    private static readonly DateTime Captured = new(2026, 8, 29, 10, 0, 0, DateTimeKind.Utc);

    private readonly SqliteDbContextFixture _fixture = new();

    // ---------------- decision matrix (pure resolver) ----------------

    [Fact]
    public void CapturedWalkIn_WithValidStoreState_IsIntraStateAtTheStore()
    {
        var result = GstJurisdictionResolver.Shared.ResolveSale(WalkIn("27"));

        Assert.Equal(GstJurisdiction.IntraState, result.Jurisdiction);
        Assert.Equal(GstJurisdictionUnresolvedReason.None, result.UnresolvedReason);
        Assert.Equal("27", result.SellerStateCode);
        Assert.Equal("27", result.BuyerStateCode);
    }

    [Fact]
    public void CapturedWalkIn_WithoutStoreState_IsUnresolved()
    {
        var result = GstJurisdictionResolver.Shared.ResolveSale(WalkIn(null));

        Assert.Equal(GstJurisdiction.Unresolved, result.Jurisdiction);
        Assert.Equal(GstJurisdictionUnresolvedReason.MissingStoreState, result.UnresolvedReason);
    }

    [Theory]
    [InlineData("XX")]
    [InlineData("99")]
    [InlineData("2")]
    public void CapturedWalkIn_WithNonCatalogStoreState_IsUnresolved(string stateCode)
    {
        var result = GstJurisdictionResolver.Shared.ResolveSale(WalkIn(stateCode));

        Assert.Equal(GstJurisdiction.Unresolved, result.Jurisdiction);
        Assert.Equal(GstJurisdictionUnresolvedReason.InvalidStoreState, result.UnresolvedReason);
    }

    /// <summary>The guard that must never be weakened: a legacy walk-in stays unresolved even though
    /// its store state would otherwise satisfy the new rule.</summary>
    [Fact]
    public void LegacyWalkIn_StaysUnresolved_EvenWithAUsableStoreState()
    {
        var sale = WalkIn("27");
        sale.GstIdentitySnapshotCapturedAtUtc = null;

        var result = GstJurisdictionResolver.Shared.ResolveSale(sale);

        Assert.Equal(GstJurisdiction.Unresolved, result.Jurisdiction);
        Assert.Equal(GstJurisdictionUnresolvedReason.LegacyTransaction, result.UnresolvedReason);
        Assert.Null(result.SellerStateCode);
        Assert.Null(result.BuyerStateCode);
    }

    // ---------------- identified customers are untouched ----------------

    [Fact]
    public void IdentifiedCustomer_SameState_IsStillIntraState() =>
        Assert.Equal(GstJurisdiction.IntraState,
            GstJurisdictionResolver.Shared.ResolveSale(Identified("27", "27")).Jurisdiction);

    [Fact]
    public void IdentifiedCustomer_DifferentState_IsStillInterState() =>
        Assert.Equal(GstJurisdiction.InterState,
            GstJurisdictionResolver.Shared.ResolveSale(Identified("27", "29")).Jurisdiction);

    /// <summary>The walk-in shortcut must not swallow an identified customer whose state is unknown;
    /// that is a data gap, not a counter sale.</summary>
    [Fact]
    public void IdentifiedCustomer_MissingState_IsStillUnresolved()
    {
        var result = GstJurisdictionResolver.Shared.ResolveSale(Identified("27", null));

        Assert.Equal(GstJurisdiction.Unresolved, result.Jurisdiction);
        Assert.Equal(GstJurisdictionUnresolvedReason.MissingCustomerState, result.UnresolvedReason);
    }

    // ---------------- purchases must be unaffected ----------------

    [Fact]
    public void Purchase_StillComparesSupplierAgainstStore_AndIgnoresTheWalkInRule()
    {
        var sameState = new Purchase
        {
            GstIdentitySnapshotCapturedAtUtc = Captured,
            SupplierStateCodeSnapshot = "27",
            StoreStateCodeSnapshot = "27",
        };
        var crossState = new Purchase
        {
            GstIdentitySnapshotCapturedAtUtc = Captured,
            SupplierStateCodeSnapshot = "29",
            StoreStateCodeSnapshot = "27",
        };
        // No supplier state is a genuine gap: there is no walk-in concept on the purchase side.
        var noSupplier = new Purchase
        {
            GstIdentitySnapshotCapturedAtUtc = Captured,
            SupplierStateCodeSnapshot = null,
            StoreStateCodeSnapshot = "27",
        };

        Assert.Equal(GstJurisdiction.IntraState, GstJurisdictionResolver.Shared.ResolvePurchase(sameState).Jurisdiction);
        Assert.Equal(GstJurisdiction.InterState, GstJurisdictionResolver.Shared.ResolvePurchase(crossState).Jurisdiction);
        var gap = GstJurisdictionResolver.Shared.ResolvePurchase(noSupplier);
        Assert.Equal(GstJurisdiction.Unresolved, gap.Jurisdiction);
        Assert.Equal(GstJurisdictionUnresolvedReason.MissingSupplierState, gap.UnresolvedReason);
    }

    // ---------------- classification stays B2C ----------------

    [Fact]
    public void CapturedWalkIn_IsB2CAndIntraState_Together()
    {
        var context = GstTaxContextResolver.Shared.ResolveSale(WalkIn("27"));

        Assert.Equal(GstTransactionClass.B2C, context.Classification);
        Assert.Equal(GstJurisdiction.IntraState, context.Jurisdiction);
        Assert.Equal(GstIdentityClassificationReason.ExplicitWalkInCustomer, context.ClassificationResolution.Reason);
    }

    // ---------------- the existing calculator does the split ----------------

    [Fact]
    public void CapturedWalkIn_SplitsCgstSgstThroughTheExistingCalculator()
    {
        var result = GstTaxCalculator.Shared.Calculate(
            GstTaxContextResolver.Shared.ResolveSale(WalkIn("27")), 100m, 18m);

        Assert.Equal(18m, result.TotalGst);
        Assert.Equal(9m, result.Cgst);
        Assert.Equal(9m, result.Sgst);
        Assert.Equal(0m, result.Igst);
        Assert.True(result.ComponentsReconcile);
    }

    // ---------------- resolution writes nothing ----------------

    [Fact]
    public void Resolving_MutatesNothingOnTheSale()
    {
        var sale = WalkIn("27");

        GstTaxContextResolver.Shared.ResolveSale(sale);

        Assert.Null(sale.CustomerStateCodeSnapshot);
        Assert.Null(sale.CustomerId);
        Assert.Equal("27", sale.StoreStateCodeSnapshot);
        Assert.Equal(Captured, sale.GstIdentitySnapshotCapturedAtUtc);
    }

    // ---------------- end to end: history survives master edits ----------------

    [Fact]
    public async Task CompletedWalkIn_KeepsIntraState_AfterEveryCurrentStoreIdentityEdit()
    {
        var owner = await _fixture.SeedOwnerAsync();
        await _fixture.SeedOpenRegisterAsync(owner.Id);
        var db = _fixture.Context;
        var sales = new SaleService(db, new EfSequenceGenerator(db), new EfAuditLogger(db), new PermissionEnforcer(db));

        var store = await db.Stores.SingleAsync();
        store.IsGstEnabled = true;
        store.StateCode = "27";
        store.Gstin = "27AAPFU0939F1ZV";
        store.GstRegistrationType = GstRegistrationType.Regular;
        store.LegalName = "Original Legal Name";
        var product = SeedProduct();
        db.Add(product);
        db.Inventories.Add(new Inventory { Product = product, QuantityOnHand = 100m });
        await db.SaveChangesAsync();

        var sale = await sales.CompleteSaleAsync(new CompleteSaleRequest
        {
            CashierUserId = owner.Id,
            Lines = [new SaleLineInput { ProductId = product.Id, Quantity = 1m }],
            Payments = [new SalePaymentInput { Method = PaymentMethod.Cash, Amount = 118m, AmountTendered = 118m }],
        });
        Assert.Null(sale.CustomerId);
        Assert.Equal(GstJurisdiction.IntraState, GstJurisdictionResolver.Shared.ResolveSale(sale).Jurisdiction);

        // Move every piece of current store identity, including the state itself.
        store.StateCode = "29";
        store.Gstin = "29AAACB2894G1ZJ";
        store.GstRegistrationType = GstRegistrationType.Composition;
        store.LegalName = "Renamed Legal Entity";
        store.Address = "Somewhere else entirely";
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        var historical = await db.Sales.AsNoTracking().SingleAsync(s => s.Id == sale.Id);
        var resolved = GstJurisdictionResolver.Shared.ResolveSale(historical);

        Assert.Equal(GstJurisdiction.IntraState, resolved.Jurisdiction);
        Assert.Equal("27", resolved.SellerStateCode);
        Assert.Equal("27", resolved.BuyerStateCode);
    }

    [Fact]
    public async Task WalkInReturn_InheritsIntraState_AndSurvivesStoreEdits()
    {
        var owner = await _fixture.SeedOwnerAsync();
        await _fixture.SeedOpenRegisterAsync(owner.Id);
        var db = _fixture.Context;
        var sequence = new EfSequenceGenerator(db);
        var audit = new EfAuditLogger(db);
        var permissions = new PermissionEnforcer(db);
        var sales = new SaleService(db, sequence, audit, permissions);
        var returns = new SalesReturnService(db, sequence, audit, permissions);

        var store = await db.Stores.SingleAsync();
        store.IsGstEnabled = true;
        store.StateCode = "27";
        var product = SeedProduct();
        db.Add(product);
        db.Inventories.Add(new Inventory { Product = product, QuantityOnHand = 100m });
        await db.SaveChangesAsync();

        var sale = await sales.CompleteSaleAsync(new CompleteSaleRequest
        {
            CashierUserId = owner.Id,
            Lines = [new SaleLineInput { ProductId = product.Id, Quantity = 4m }],
            Payments = [new SalePaymentInput { Method = PaymentMethod.Cash, Amount = 472m, AmountTendered = 472m }],
        });
        var saleItemId = sale.Items.Single().Id;

        var first = await returns.ProcessReturnAsync(new CreateSalesReturnRequest
        {
            SaleId = sale.Id, ProcessedByUserId = owner.Id, RefundMethod = RefundMethod.Cash,
            Lines = [new SalesReturnLineInput { SaleItemId = saleItemId, Quantity = 1m }],
        });

        store.StateCode = "29";
        await db.SaveChangesAsync();

        var second = await returns.ProcessReturnAsync(new CreateSalesReturnRequest
        {
            SaleId = sale.Id, ProcessedByUserId = owner.Id, RefundMethod = RefundMethod.Cash,
            Lines = [new SalesReturnLineInput { SaleItemId = saleItemId, Quantity = 1m }],
        });
        db.ChangeTracker.Clear();

        // Both partial returns resolve through the one originating sale, so both stay intra-state
        // at the state that applied when the sale happened.
        foreach (var returnId in new[] { first.Id, second.Id })
        {
            var salesReturn = await db.SalesReturns.AsNoTracking().Include(r => r.Sale)
                .SingleAsync(r => r.Id == returnId);

            var context = GstTaxContextResolver.Shared.ResolveSalesReturn(salesReturn);
            Assert.Equal(GstJurisdiction.IntraState, context.Jurisdiction);
            Assert.Equal("27", context.SellerStateCode);
            Assert.Equal(GstTransactionClass.B2C, context.Classification);
        }
    }

    /// <summary>Report-level reconciliation across a mixed book, including a legacy sale that must
    /// stay out of the resolved buckets.</summary>
    [Fact]
    public async Task GstReport_ReconcilesWalkInIntraState_AndLeavesLegacyUnresolved()
    {
        var owner = await _fixture.SeedOwnerAsync();
        await _fixture.SeedOpenRegisterAsync(owner.Id);
        var db = _fixture.Context;
        var sales = new SaleService(db, new EfSequenceGenerator(db), new EfAuditLogger(db), new PermissionEnforcer(db));

        var store = await db.Stores.SingleAsync();
        store.IsGstEnabled = true;
        store.StateCode = "27";
        var product = SeedProduct();
        db.Add(product);
        db.Inventories.Add(new Inventory { Product = product, QuantityOnHand = 100m });
        await db.SaveChangesAsync();

        await sales.CompleteSaleAsync(new CompleteSaleRequest
        {
            CashierUserId = owner.Id,
            Lines = [new SaleLineInput { ProductId = product.Id, Quantity = 1m }],
            Payments = [new SalePaymentInput { Method = PaymentMethod.Cash, Amount = 118m, AmountTendered = 118m }],
        });

        db.Add(new Sale
        {
            InvoiceNumber = "INV-LEGACY-WALKIN",
            SaleDateUtc = DateTime.UtcNow,
            CustomerId = null,
            GstIdentitySnapshotCapturedAtUtc = null,   // legacy: predates Phase 18A-2 capture
            StoreStateCodeSnapshot = null,
            TaxableTotal = 100m,
            TaxTotal = 18m,
            GrandTotal = 118m,
            Status = SaleStatus.Completed,
            Items =
            [
                new SaleItem
                {
                    ProductId = product.Id,
                    ProductNameSnapshot = "Legacy Product",
                    ProductCodeSnapshot = "PRD-LEGACY",
                    UnitSnapshot = "PCS",
                    GstRatePercentSnapshot = 18m,
                    Quantity = 1m,
                    UnitPriceSnapshot = 100m,
                    TaxableAmount = 100m,
                    GstAmount = 18m,
                    LineTotal = 118m,
                },
            ],
        });
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        var report = await new SalesReportService(db, new PermissionEnforcer(db)).GetGstReportAsync(
            ReportDateRange.Resolve(ReportDatePreset.Today), owner.Id);

        var bucket = Assert.Single(report.SalesByRate);
        Assert.Equal(bucket.TaxAmount, bucket.Cgst + bucket.Sgst + bucket.Igst + bucket.UnresolvedGst);
        Assert.True(bucket.Cgst > 0m);
        Assert.Equal(bucket.Cgst, bucket.Sgst);
        Assert.Equal(0m, bucket.Igst);

        // The captured walk-in resolved; the legacy one did not.
        Assert.Equal(100m, report.SalesIntraStateTaxableValue);
        Assert.Equal(0m, report.SalesInterStateTaxableValue);
        Assert.Equal(100m, report.SalesUnresolvedJurisdictionTaxableValue);
    }

    // ---------------- helpers ----------------

    private static Sale WalkIn(string? storeStateCode) => new()
    {
        GstIdentitySnapshotCapturedAtUtc = Captured,
        CustomerId = null,
        StoreStateCodeSnapshot = storeStateCode,
        CustomerStateCodeSnapshot = null,
    };

    private static Sale Identified(string? storeStateCode, string? customerStateCode) => new()
    {
        GstIdentitySnapshotCapturedAtUtc = Captured,
        CustomerId = 1,
        StoreStateCodeSnapshot = storeStateCode,
        CustomerStateCodeSnapshot = customerStateCode,
    };

    private static Product SeedProduct() => new Product()
    {
        ProductCode = "PRD-WALKIN",
        Name = "Walk-in Product",
        Unit = UnitOfMeasure.Piece,
        PurchasePrice = 40m,
        Mrp = 130m,
        SellingPrice = 100m,
        GstRatePercent = 18m,
        PricingType = PricingType.Exclusive,
        IsActive = true,
    }.WithRetailPrice();

    public void Dispose() => _fixture.Dispose();
}
