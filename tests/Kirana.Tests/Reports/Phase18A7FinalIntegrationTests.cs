using System.Text.Json;
using Kirana.Application.Authentication;
using Kirana.Application.Reports;
using Kirana.Domain.Entities;
using Kirana.Domain.Taxation;
using Kirana.Infrastructure.Persistence;
using Kirana.Tests.TestSupport;
using Microsoft.EntityFrameworkCore;

namespace Kirana.Tests.Reports;

/// <summary>Phase 18A-7 final integration coverage over one complete isolated GST population.</summary>
public sealed class Phase18A7FinalIntegrationTests
{
    [Fact]
    public async Task CompletePopulation_ReconcilesFiltersReturnsAndHistoricalMasterMutations()
    {
        using var fixture = new SqliteDbContextFixture();
        var data = await SeedCompletePopulationAsync(fixture);
        var db = fixture.Context;
        var range = ReportDateRange.Resolve(ReportDatePreset.Today);
        var service = new SalesReportService(db, new PermissionEnforcer(db));

        var original = await service.GetGstReportAsync(range, data.OwnerId);

        Assert.Equal(1_050m, original.SalesTaxableAmount);
        Assert.Equal(137m, original.SalesGstCollected);
        Assert.Equal(50m, original.SalesReturnedTaxableValue);
        Assert.Equal(2.5m, original.SalesReturnedGst);
        Assert.Equal(1_000m, original.NetSalesTaxableValue);
        Assert.Equal(134.5m, original.NetSalesGst);

        Assert.Equal(original.SalesTaxableAmount,
            original.SalesB2bTaxableValue + original.SalesB2cTaxableValue + original.SalesUnresolvedIdentityTaxableValue);
        Assert.Equal(original.SalesTaxableAmount,
            original.SalesIntraStateTaxableValue + original.SalesInterStateTaxableValue + original.SalesUnresolvedJurisdictionTaxableValue);
        Assert.Equal(original.SalesGstCollected,
            original.SalesB2bGst + original.SalesB2cGst + original.SalesUnresolvedIdentityGst);
        Assert.Equal(300m, original.SalesB2bTaxableValue);
        Assert.Equal(700m, original.SalesB2cTaxableValue);
        Assert.Equal(50m, original.SalesUnresolvedIdentityTaxableValue);
        Assert.Equal(400m, original.SalesIntraStateTaxableValue);
        Assert.Equal(600m, original.SalesInterStateTaxableValue);
        Assert.Equal(50m, original.SalesUnresolvedJurisdictionTaxableValue);
        Assert.Equal(5, original.SalesBillCount);
        Assert.Equal(2, original.SalesB2bBillCount);
        Assert.Equal(2, original.SalesB2cBillCount);
        Assert.Equal(1, original.SalesUnresolvedBillCount);

        Assert.Equal([5m, 18m], original.SalesByRate.Select(row => row.RatePercent).ToArray());
        Assert.All(original.SalesByRate, row =>
        {
            Assert.Equal(row.TaxAmount, row.Cgst + row.Sgst + row.Igst + row.UnresolvedGst);
            Assert.Equal(row.TaxableAmount,
                row.B2bTaxableAmount + row.B2cTaxableAmount + row.UnresolvedIdentityTaxableAmount);
        });
        Assert.Equal(20m, original.SalesByRate.Single(row => row.RatePercent == 5m).TaxAmount);
        Assert.Equal(117m, original.SalesByRate.Single(row => row.RatePercent == 18m).TaxAmount);

        Assert.Equal(130m, original.PurchaseTaxableAmount);
        Assert.Equal(16.9m, original.PurchaseGstPaid);
        Assert.Equal(original.PurchaseTaxableAmount,
            original.PurchaseIntraStateTaxableValue + original.PurchaseInterStateTaxableValue + original.PurchaseUnresolvedJurisdictionTaxableValue);
        Assert.All(original.PurchasesByRate,
            row => Assert.Equal(row.TaxAmount, row.Cgst + row.Sgst + row.Igst + row.UnresolvedGst));

        var filtered = await service.GetGstReportAsync(
            range, data.OwnerId, filter: new ReportFilter { CustomerId = data.B2bIntraCustomerId });
        Assert.Equal(100m, filtered.SalesTaxableAmount);
        Assert.Equal(5m, filtered.SalesGstCollected);
        Assert.Equal(50m, filtered.SalesReturnedTaxableValue);
        Assert.Equal(2.5m, filtered.SalesReturnedGst);
        Assert.Equal(50m, filtered.NetSalesTaxableValue);
        Assert.Equal(2.5m, filtered.NetSalesGst);
        Assert.Equal(1, filtered.SalesBillCount);

        var retail = await service.GetGstReportAsync(
            range, data.OwnerId, filter: new ReportFilter { PriceLevel = PriceLevel.Retail });
        Assert.Equal(450m, retail.SalesTaxableAmount);
        Assert.Equal(29m, retail.SalesGstCollected);
        Assert.Equal(50m, retail.SalesReturnedTaxableValue);

        // Clearing the filters restores every serialized report value and ordered rate bucket.
        var roundTrip = await service.GetGstReportAsync(range, data.OwnerId);
        Assert.Equal(Serialize(original), Serialize(roundTrip));

        // Reprice products and replace every mutable GST identity input. The completed population
        // must remain byte-for-byte/value-for-value identical because only snapshots are read.
        var store = await db.Stores.SingleAsync();
        store.Name = "Changed store";
        store.LegalName = "Changed legal name";
        store.Gstin = "29AAACB2894G1ZJ";
        store.StateCode = "29";
        store.GstRegistrationType = GstRegistrationType.Unregistered;
        store.Address = "Changed store address";
        foreach (var customer in await db.Customers.ToListAsync())
        {
            customer.Name = "Changed customer";
            customer.Gstin = "29AAACB2894G1ZJ";
            customer.StateCode = "29";
            customer.GstRegistrationType = GstRegistrationType.Unregistered;
            customer.Address = "Changed customer address";
        }
        foreach (var supplier in await db.Suppliers.ToListAsync())
        {
            supplier.Name = "Changed supplier";
            supplier.Gstin = null;
            supplier.StateCode = "29";
            supplier.GstRegistrationType = GstRegistrationType.Unregistered;
            supplier.Address = "Changed supplier address";
        }
        foreach (var product in await db.Products.ToListAsync())
        {
            product.PurchasePrice = 9_999m;
            product.SellingPrice = 8_888m;
            product.GstRatePercent = 28m;
        }
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        var afterMasterChanges = await service.GetGstReportAsync(range, data.OwnerId);
        Assert.Equal(Serialize(original), Serialize(afterMasterChanges));
    }

    [Fact]
    public async Task ReportGeneration_IsReadOnlyAcrossEveryRequiredTableAndMonetaryValue()
    {
        using var fixture = new SqliteDbContextFixture();
        var data = await SeedCompletePopulationAsync(fixture);
        var db = fixture.Context;
        db.ChangeTracker.Clear();

        var before = await FingerprintAsync(db);
        var service = new SalesReportService(db, new PermissionEnforcer(db));
        var range = ReportDateRange.Resolve(ReportDatePreset.Today);

        await service.GetGstReportAsync(range, data.OwnerId);
        await service.GetGstReportAsync(
            range, data.OwnerId, filter: new ReportFilter { CustomerId = data.B2bIntraCustomerId });
        var after = await FingerprintAsync(db);

        Assert.Equal(before, after);
        Assert.False(db.ChangeTracker.HasChanges());
    }

    private static string Serialize(GstReport report) => JsonSerializer.Serialize(report);

    private static async Task<string> FingerprintAsync(KiranaDbContext db) => JsonSerializer.Serialize(new
    {
        Sales = await db.Sales.AsNoTracking().OrderBy(x => x.Id).Select(x => new
        {
            x.Id, x.TaxableTotal, x.TaxTotal, x.RoundOffAmount, x.GrandTotal,
            x.StoreGstinSnapshot, x.StoreStateCodeSnapshot, x.CustomerGstinSnapshot,
            x.CustomerStateCodeSnapshot, x.CustomerGstRegistrationTypeSnapshot,
        }).ToListAsync(),
        SaleItems = await db.SaleItems.AsNoTracking().OrderBy(x => x.Id).Select(x => new
        {
            x.Id, x.Quantity, x.GstRatePercentSnapshot, x.TaxableAmount, x.GstAmount, x.LineTotal,
        }).ToListAsync(),
        SalesReturns = await db.SalesReturns.AsNoTracking().OrderBy(x => x.Id).Select(x => new
        {
            x.Id, x.TotalReturnAmount, x.RefundAmount,
        }).ToListAsync(),
        SalesReturnItems = await db.SalesReturnItems.AsNoTracking().OrderBy(x => x.Id).Select(x => new
        {
            x.Id, x.SaleItemId, x.Quantity, x.LineRefundAmount,
        }).ToListAsync(),
        Purchases = await db.Purchases.AsNoTracking().OrderBy(x => x.Id).Select(x => new
        {
            x.Id, x.TaxableTotal, x.TaxTotal, x.RoundOffAmount, x.GrandTotal,
            x.StoreGstinSnapshot, x.StoreStateCodeSnapshot, x.SupplierGstinSnapshot,
            x.SupplierStateCodeSnapshot, x.SupplierGstRegistrationTypeSnapshot,
        }).ToListAsync(),
        PurchaseItems = await db.PurchaseItems.AsNoTracking().OrderBy(x => x.Id).Select(x => new
        {
            x.Id, x.Quantity, x.GstRatePercentSnapshot, x.TaxableAmount, x.GstAmount, x.LineTotal,
        }).ToListAsync(),
        PurchaseReturns = await db.PurchaseReturns.AsNoTracking().OrderBy(x => x.Id).Select(x => new
        {
            x.Id, x.TotalReturnAmount,
        }).ToListAsync(),
        PurchaseReturnItems = await db.PurchaseReturnItems.AsNoTracking().OrderBy(x => x.Id).Select(x => new
        {
            x.Id, x.PurchaseItemId, x.Quantity, x.LineReturnAmount,
        }).ToListAsync(),
        Stores = await db.Stores.AsNoTracking().OrderBy(x => x.Id).Select(x => new
        {
            x.Id, x.Name, x.LegalName, x.Gstin, x.StateCode, x.GstRegistrationType, x.Address,
        }).ToListAsync(),
        Customers = await db.Customers.AsNoTracking().OrderBy(x => x.Id).Select(x => new
        {
            x.Id, x.Name, x.Gstin, x.StateCode, x.GstRegistrationType, x.Address, x.CreditBalance,
        }).ToListAsync(),
        Suppliers = await db.Suppliers.AsNoTracking().OrderBy(x => x.Id).Select(x => new
        {
            x.Id, x.Name, x.Gstin, x.StateCode, x.GstRegistrationType, x.Address, x.OutstandingBalance,
        }).ToListAsync(),
        Payments = await db.Payments.AsNoTracking().OrderBy(x => x.Id).Select(x => new
        {
            x.Id, x.SaleId, x.Amount, x.AmountTendered, x.ChangeGiven,
        }).ToListAsync(),
        CreditPayments = await db.CreditPayments.AsNoTracking().OrderBy(x => x.Id).Select(x => new
        {
            x.Id, x.CustomerId, x.Amount, x.Method,
        }).ToListAsync(),
        AuditLogs = await db.AuditLogs.AsNoTracking().OrderBy(x => x.Id).Select(x => new
        {
            x.Id, x.Action, x.Entity, x.EntityId, x.PreviousValue, x.NewValue,
        }).ToListAsync(),
    });

    private static async Task<SeededPopulation> SeedCompletePopulationAsync(SqliteDbContextFixture fixture)
    {
        var owner = await fixture.SeedOwnerAsync();
        var db = fixture.Context;
        var store = await db.Stores.SingleAsync();
        store.IsGstEnabled = true;
        store.Name = "Snapshot Store";
        store.LegalName = "Snapshot Store Legal";
        store.Gstin = "27AAPFU0939F1ZV";
        store.StateCode = "27";
        store.GstRegistrationType = GstRegistrationType.Regular;
        store.Address = "Original store address";

        var b2bIntra = Customer("C-B2B-INTRA", "B2B intra", "27", GstRegistrationType.Regular, "27AAPFU0939F1ZV");
        var b2bInter = Customer("C-B2B-INTER", "B2B inter", "29", GstRegistrationType.Composition, "29AAACB2894G1ZJ");
        var b2cIntra = Customer("C-B2C-INTRA", "B2C intra", "27", GstRegistrationType.Unregistered, null);
        var b2cInter = Customer("C-B2C-INTER", "B2C inter", "29", GstRegistrationType.Unregistered, null);
        var registeredSupplier = Supplier("S-REG", "Registered supplier", "27", GstRegistrationType.Regular, "27AAPFU0939F1ZV");
        var interSupplier = Supplier("S-INTER", "Inter supplier", "29", GstRegistrationType.Composition, "29AAACB2894G1ZJ");
        var five = Product("P-GST-5", 5m);
        var eighteen = Product("P-GST-18", 18m);
        db.AddRange(b2bIntra, b2bInter, b2cIntra, b2cInter, registeredSupplier, interSupplier, five, eighteen);
        await db.SaveChangesAsync();

        var sale1 = Sale("INV-A7-1", b2bIntra, five, 10m, 100m, 5m, PriceLevel.Retail, owner.Id, captured: true);
        var sale2 = Sale("INV-A7-2", b2bInter, eighteen, 1m, 200m, 36m, PriceLevel.Wholesale, owner.Id, captured: true);
        var sale3 = Sale("INV-A7-3", b2cIntra, five, 1m, 300m, 15m, PriceLevel.Retail, owner.Id, captured: true);
        var sale4 = Sale("INV-A7-4", b2cInter, eighteen, 1m, 400m, 72m, PriceLevel.Wholesale, owner.Id, captured: true);
        // Complete-looking snapshot values deliberately lack the capture marker: legacy must stay unresolved.
        var legacy = Sale("INV-A7-LEGACY", null, eighteen, 1m, 50m, 9m, PriceLevel.Retail, owner.Id, captured: false);
        db.AddRange(sale1, sale2, sale3, sale4, legacy);

        var purchase1 = Purchase("PUR-A7-1", registeredSupplier, five, 50m, 2.5m, owner.Id);
        var purchase2 = Purchase("PUR-A7-2", interSupplier, eighteen, 80m, 14.4m, owner.Id);
        db.AddRange(purchase1, purchase2);
        await db.SaveChangesAsync();

        var origin = sale1.Items.Single();
        db.SalesReturns.AddRange(
            SalesReturn("RET-A7-1", sale1, origin, five, 2m, 21m, owner.Id),
            SalesReturn("RET-A7-2", sale1, origin, five, 3m, 31.5m, owner.Id));

        var purchaseOrigin = purchase1.Items.Single();
        db.PurchaseReturns.Add(new PurchaseReturn
        {
            ReturnNumber = "PRET-A7-1",
            Purchase = purchase1,
            PurchaseNumberSnapshot = purchase1.PurchaseNumber,
            Supplier = registeredSupplier,
            ReturnDateUtc = DateTime.UtcNow,
            TotalReturnAmount = 5.25m,
            ProcessedByUserId = owner.Id,
            Items =
            [
                new PurchaseReturnItem
                {
                    PurchaseItem = purchaseOrigin,
                    Product = five,
                    ProductNameSnapshot = five.Name,
                    ProductCodeSnapshot = five.ProductCode,
                    UnitSnapshot = "Piece",
                    PurchasePriceSnapshot = 50m,
                    GstRatePercentSnapshot = 5m,
                    Quantity = 0.1m,
                    LineReturnAmount = 5.25m,
                },
            ],
        });
        db.CreditPayments.Add(new CreditPayment
        {
            ReceiptNumber = "CP-A7-1",
            Customer = b2bIntra,
            Amount = 10m,
            Method = PaymentMethod.Cash,
            PaymentDateUtc = DateTime.UtcNow,
            RecordedByUserId = owner.Id,
        });
        db.AuditLogs.Add(new AuditLog
        {
            UserId = owner.Id,
            Action = "Phase18A7Seed",
            Entity = "GST",
            EntityId = "isolated",
            NewValue = "complete population",
        });
        await db.SaveChangesAsync();
        db.ChangeTracker.Clear();

        return new(owner.Id, b2bIntra.Id);
    }

    private static Customer Customer(
        string code, string name, string stateCode, GstRegistrationType registrationType, string? gstin) => new()
    {
        CustomerCode = code,
        Name = name,
        Address = $"{name} address",
        StateCode = stateCode,
        GstRegistrationType = registrationType,
        Gstin = gstin,
        IsActive = true,
    };

    private static Supplier Supplier(
        string code, string name, string stateCode, GstRegistrationType registrationType, string? gstin) => new()
    {
        SupplierCode = code,
        Name = name,
        Address = $"{name} address",
        StateCode = stateCode,
        GstRegistrationType = registrationType,
        Gstin = gstin,
        IsActive = true,
    };

    private static Product Product(string code, decimal rate) => new Product
    {
        ProductCode = code,
        Name = code,
        Unit = UnitOfMeasure.Piece,
        PurchasePrice = 100m,
        Mrp = 150m,
        SellingPrice = 100m,
        GstRatePercent = rate,
        IsTaxInclusive = false,
        IsActive = true,
    }.WithRetailPrice();

    private static Sale Sale(
        string number, Customer? customer, Product product, decimal quantity, decimal taxable,
        decimal gst, PriceLevel priceLevel, int ownerId, bool captured)
    {
        var sale = new Sale
        {
            InvoiceNumber = number,
            SaleDateUtc = DateTime.UtcNow,
            Customer = customer,
            CashierUserId = ownerId,
            GstIdentitySnapshotCapturedAtUtc = captured ? DateTime.UtcNow : null,
            StoreTradeNameSnapshot = "Snapshot Store",
            StoreLegalNameSnapshot = "Snapshot Store Legal",
            StoreGstinSnapshot = "27AAPFU0939F1ZV",
            StoreStateCodeSnapshot = "27",
            StoreGstRegistrationTypeSnapshot = GstRegistrationType.Regular,
            StoreAddressSnapshot = "Original store address",
            // The legacy row intentionally looks complete. The missing capture marker must still
            // prevent these values from becoming historical evidence.
            CustomerNameSnapshot = customer?.Name ?? "Legacy party",
            CustomerGstinSnapshot = customer?.Gstin ?? "27AAPFU0939F1ZV",
            CustomerStateCodeSnapshot = customer?.StateCode ?? "27",
            CustomerGstRegistrationTypeSnapshot = customer?.GstRegistrationType ?? GstRegistrationType.Regular,
            CustomerAddressSnapshot = customer?.Address ?? "Legacy address",
            SubTotal = taxable,
            TaxableTotal = taxable,
            TaxTotal = gst,
            GrandTotal = taxable + gst,
            PriceLevel = priceLevel,
            Status = SaleStatus.Completed,
        };
        sale.Items.Add(new SaleItem
        {
            Product = product,
            ProductNameSnapshot = product.Name,
            ProductCodeSnapshot = product.ProductCode,
            UnitSnapshot = "Piece",
            Quantity = quantity,
            UnitPriceSnapshot = taxable / quantity,
            UnitCostSnapshot = product.PurchasePrice,
            GstRatePercentSnapshot = product.GstRatePercent ?? 0m,
            TaxableAmount = taxable,
            GstAmount = gst,
            LineTotal = taxable + gst,
        });
        sale.Payments.Add(new Payment
        {
            Method = PaymentMethod.Cash,
            Amount = sale.GrandTotal,
            AmountTendered = sale.GrandTotal,
        });
        return sale;
    }

    private static Purchase Purchase(
        string number, Supplier supplier, Product product, decimal taxable, decimal gst, int ownerId)
    {
        var purchase = new Purchase
        {
            PurchaseNumber = number,
            PurchaseDateUtc = DateTime.UtcNow,
            Supplier = supplier,
            CreatedByUserId = ownerId,
            GstIdentitySnapshotCapturedAtUtc = DateTime.UtcNow,
            StoreTradeNameSnapshot = "Snapshot Store",
            StoreLegalNameSnapshot = "Snapshot Store Legal",
            StoreGstinSnapshot = "27AAPFU0939F1ZV",
            StoreStateCodeSnapshot = "27",
            StoreGstRegistrationTypeSnapshot = GstRegistrationType.Regular,
            SupplierNameSnapshot = supplier.Name,
            SupplierCodeSnapshot = supplier.SupplierCode,
            SupplierGstinSnapshot = supplier.Gstin,
            SupplierStateCodeSnapshot = supplier.StateCode,
            SupplierGstRegistrationTypeSnapshot = supplier.GstRegistrationType,
            SupplierAddressSnapshot = supplier.Address,
            SubTotal = taxable,
            TaxableTotal = taxable,
            TaxTotal = gst,
            GrandTotal = taxable + gst,
            OutstandingAmount = taxable + gst,
            Status = PurchaseStatus.Completed,
        };
        purchase.Items.Add(new PurchaseItem
        {
            Product = product,
            ProductNameSnapshot = product.Name,
            ProductCodeSnapshot = product.ProductCode,
            UnitSnapshot = "Piece",
            Quantity = 1m,
            PurchasePriceSnapshot = taxable,
            GstRatePercentSnapshot = product.GstRatePercent ?? 0m,
            TaxableAmount = taxable,
            GstAmount = gst,
            LineTotal = taxable + gst,
        });
        return purchase;
    }

    private static SalesReturn SalesReturn(
        string number, Sale sale, SaleItem item, Product product, decimal quantity, decimal amount, int ownerId) => new()
    {
        ReturnNumber = number,
        Sale = sale,
        InvoiceNumberSnapshot = sale.InvoiceNumber,
        Customer = sale.Customer,
        ReturnDateUtc = DateTime.UtcNow,
        TotalReturnAmount = amount,
        RefundAmount = amount,
        RefundMethod = RefundMethod.Cash,
        ProcessedByUserId = ownerId,
        Items =
        [
            new SalesReturnItem
            {
                SaleItem = item,
                Product = product,
                ProductNameSnapshot = item.ProductNameSnapshot,
                ProductCodeSnapshot = item.ProductCodeSnapshot,
                UnitSnapshot = item.UnitSnapshot,
                UnitPriceSnapshot = item.UnitPriceSnapshot,
                GstRatePercentSnapshot = item.GstRatePercentSnapshot,
                Quantity = quantity,
                LineRefundAmount = amount,
            },
        ],
    };

    private sealed record SeededPopulation(int OwnerId, int B2bIntraCustomerId);
}
