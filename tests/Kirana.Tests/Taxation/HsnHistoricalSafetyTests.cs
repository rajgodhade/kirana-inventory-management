using Kirana.Application.Authentication;
using Kirana.Application.Barcodes;
using Kirana.Application.Billing;
using Kirana.Application.Printing;
using Kirana.Application.Products;
using Kirana.Application.Purchasing;
using Kirana.Application.Returns;
using Kirana.Domain.Entities;
using Kirana.Infrastructure.Persistence;
using Kirana.Tests.TestSupport;
using Microsoft.EntityFrameworkCore;

namespace Kirana.Tests.Taxation;

/// <summary>
/// Phase 18B historical safety. Product.HsnCode is prospective master data; the HSN on a completed
/// SaleItem/PurchaseItem is historical evidence and must survive any later product edit.
/// </summary>
public sealed class HsnHistoricalSafetyTests : IDisposable
{
    private const string OriginalHsn = "04012000";
    private const string EditedHsn = "21069099";
    private const string SecondEditHsn = "1905";

    private readonly SqliteDbContextFixture _fixture = new();
    private readonly ProductService _products;
    private readonly SaleService _sales;
    private readonly PurchaseService _purchases;
    private readonly SalesReturnService _salesReturns;
    private readonly int _ownerId;

    public HsnHistoricalSafetyTests()
    {
        _ownerId = _fixture.SeedOwnerAsync().GetAwaiter().GetResult().Id;
        _fixture.SeedOpenRegisterAsync(_ownerId).GetAwaiter().GetResult();

        var db = _fixture.Context;
        var sequence = new EfSequenceGenerator(db);
        var audit = new EfAuditLogger(db);
        var permissions = new PermissionEnforcer(db);
        _products = new ProductService(db, sequence, audit, new BarcodeService(db, sequence, audit, permissions),
            permissions, new ProductPricingService(db, audit, permissions));
        _sales = new SaleService(db, sequence, audit, permissions);
        _purchases = new PurchaseService(db, sequence, audit, permissions);
        _salesReturns = new SalesReturnService(db, sequence, audit, permissions);
    }

    // ---------- sale ----------

    [Fact]
    public async Task Completed_sale_captures_the_product_hsn()
    {
        var product = await SeedProductAsync(OriginalHsn);

        var sale = await SellAsync(product, 2m);

        Assert.Equal(OriginalHsn, sale.Items.Single().HsnCodeSnapshot);
    }

    [Fact]
    public async Task Editing_product_hsn_twice_never_touches_a_completed_sale()
    {
        var product = await SeedProductAsync(OriginalHsn);
        var sale = await SellAsync(product, 1m);

        await ChangeHsnAsync(product.Id, EditedHsn);
        Assert.Equal(OriginalHsn, await SaleHsnAsync(sale.Id));

        await ChangeHsnAsync(product.Id, SecondEditHsn);
        Assert.Equal(OriginalHsn, await SaleHsnAsync(sale.Id));

        // The master really did move; only history is pinned.
        Assert.Equal(SecondEditHsn, (await _fixture.Context.Products.AsNoTracking()
            .SingleAsync(p => p.Id == product.Id)).HsnCode);
    }

    [Fact]
    public async Task Historical_invoice_renders_the_snapshot_not_the_current_product()
    {
        var product = await SeedProductAsync(OriginalHsn);
        var sale = await SellAsync(product, 1m);
        await ChangeHsnAsync(product.Id, EditedHsn);

        var document = new InvoiceDocumentBuilder().Build(await LoadSaleAsync(sale.Id), CurrentStore());

        Assert.Equal(OriginalHsn, Assert.Single(document.Lines).HsnCode);
    }

    [Fact]
    public async Task Snapshot_survives_a_fresh_dbcontext()
    {
        using var fileFixture = new SqliteFileDbContextFixture();
        var owner = await fileFixture.SeedOwnerAsync();
        await fileFixture.SeedOpenRegisterAsync(owner.Id);
        var db = fileFixture.Context;
        var sequence = new EfSequenceGenerator(db);
        var audit = new EfAuditLogger(db);
        var permissions = new PermissionEnforcer(db);
        var products = new ProductService(db, sequence, audit, new BarcodeService(db, sequence, audit, permissions),
            permissions, new ProductPricingService(db, audit, permissions));
        var sales = new SaleService(db, sequence, audit, permissions);

        var product = await SeedProductAsync(OriginalHsn, products, db, owner.Id);
        var sale = await sales.CompleteSaleAsync(new CompleteSaleRequest
        {
            CashierUserId = owner.Id,
            Lines = [new SaleLineInput { ProductId = product.Id, Quantity = 1m }],
            Payments = [new SalePaymentInput { Method = PaymentMethod.Cash, Amount = 100m, AmountTendered = 100m }],
        });
        await ChangeHsnAsync(product.Id, EditedHsn, products, db, owner.Id);
        db.ChangeTracker.Clear();

        var options = new DbContextOptionsBuilder<KiranaDbContext>()
            .UseSqlite($"Data Source={fileFixture.Paths.DatabaseFilePath}").Options;
        await using var reopened = new KiranaDbContext(options);

        var persisted = await reopened.SaleItems.AsNoTracking().SingleAsync(i => i.SaleId == sale.Id);
        Assert.Equal(OriginalHsn, persisted.HsnCodeSnapshot);
    }

    // ---------- purchase ----------

    [Fact]
    public async Task Completed_purchase_captures_and_pins_the_product_hsn()
    {
        var product = await SeedProductAsync(OriginalHsn);
        var supplier = await SeedSupplierAsync();

        var purchase = await _purchases.FinalizePurchaseAsync(new CreatePurchaseRequest
        {
            SupplierId = supplier.Id,
            CreatedByUserId = _ownerId,
            Lines = [new PurchaseLineInput { ProductId = product.Id, Quantity = 3m, UnitPrice = 40m }],
        });
        Assert.Equal(OriginalHsn, purchase.Items.Single().HsnCodeSnapshot);

        await ChangeHsnAsync(product.Id, EditedHsn);

        var reloaded = await _fixture.Context.PurchaseItems.AsNoTracking()
            .SingleAsync(i => i.PurchaseId == purchase.Id);
        Assert.Equal(OriginalHsn, reloaded.HsnCodeSnapshot);
    }

    // ---------- returns inherit, they do not re-snapshot ----------

    [Fact]
    public async Task Partial_sales_returns_all_resolve_to_the_originating_sale_item_hsn()
    {
        var product = await SeedProductAsync(OriginalHsn);
        var sale = await SellAsync(product, 4m);
        var saleItemId = sale.Items.Single().Id;

        var first = await ReturnAsync(sale.Id, saleItemId, 1m);
        await ChangeHsnAsync(product.Id, EditedHsn);
        var second = await ReturnAsync(sale.Id, saleItemId, 2m);

        foreach (var returnId in new[] { first.Id, second.Id })
        {
            var line = await _fixture.Context.SalesReturnItems.AsNoTracking()
                .Include(i => i.SaleItem)
                .SingleAsync(i => i.SalesReturnId == returnId);

            Assert.Equal(saleItemId, line.SaleItemId);
            Assert.Equal(OriginalHsn, line.SaleItem.HsnCodeSnapshot);
        }
    }

    /// <summary>Returns must not carry their own HSN column: a second source of truth would be free
    /// to drift from the originating line.</summary>
    [Fact]
    public void Return_lines_do_not_declare_their_own_hsn_snapshot()
    {
        Assert.Null(typeof(SalesReturnItem).GetProperty("HsnCodeSnapshot"));
        Assert.Null(typeof(PurchaseReturnItem).GetProperty("HsnCodeSnapshot"));
    }

    // ---------- legacy ----------

    [Fact]
    public async Task Product_without_hsn_leaves_the_snapshot_null_rather_than_inventing_one()
    {
        var product = await SeedProductAsync(hsn: null);
        var sale = await SellAsync(product, 1m);
        Assert.Null(sale.Items.Single().HsnCodeSnapshot);

        // Giving the product an HSN afterwards must not retro-fill the completed line.
        await ChangeHsnAsync(product.Id, EditedHsn);

        Assert.Null(await SaleHsnAsync(sale.Id));
        var document = new InvoiceDocumentBuilder().Build(await LoadSaleAsync(sale.Id), CurrentStore());
        Assert.Null(Assert.Single(document.Lines).HsnCode);
    }

    // ---------- unrelated master edits ----------

    [Fact]
    public async Task Editing_unrelated_product_fields_leaves_the_hsn_snapshot_alone()
    {
        var product = await SeedProductAsync(OriginalHsn);
        var sale = await SellAsync(product, 1m);
        var supplier = await SeedSupplierAsync();
        var purchase = await _purchases.FinalizePurchaseAsync(new CreatePurchaseRequest
        {
            SupplierId = supplier.Id,
            CreatedByUserId = _ownerId,
            Lines = [new PurchaseLineInput { ProductId = product.Id, Quantity = 1m, UnitPrice = 40m }],
        });

        // Name, GST rate and purchase price all move; HSN itself is left exactly as it was.
        await _products.UpdateAsync(product.Id, new UpdateProductRequest
        {
            Name = "Renamed Product",
            Unit = product.Unit,
            PurchasePrice = 99m,
            Mrp = product.Mrp,
            SellingPrice = product.SellingPrice,
            GstRatePercent = 5m,
            HsnCode = OriginalHsn,
            PricingType = product.PricingType,
            PerformedByUserId = _ownerId,
        });

        Assert.Equal(OriginalHsn, await SaleHsnAsync(sale.Id));
        Assert.Equal(OriginalHsn, (await _fixture.Context.PurchaseItems.AsNoTracking()
            .SingleAsync(i => i.PurchaseId == purchase.Id)).HsnCodeSnapshot);
    }

    // ---------- helpers ----------

    private Task<Product> SeedProductAsync(string? hsn) =>
        SeedProductAsync(hsn, _products, _fixture.Context, _ownerId);

    private static async Task<Product> SeedProductAsync(
        string? hsn, ProductService products, KiranaDbContext db, int ownerId)
    {
        var product = await products.CreateAsync(new CreateProductRequest
        {
            Name = "HSN Product " + Guid.NewGuid().ToString("N")[..6],
            Unit = UnitOfMeasure.Piece,
            PurchasePrice = 40m,
            Mrp = 130m,
            SellingPrice = 100m,
            GstRatePercent = 18m,
            HsnCode = hsn,
            PricingType = PricingType.Exclusive,
            PerformedByUserId = ownerId,
        });
        db.Inventories.Add(new Inventory { ProductId = product.Id, QuantityOnHand = 500m });
        await db.SaveChangesAsync();
        return product;
    }

    private async Task<Supplier> SeedSupplierAsync()
    {
        var supplier = new Supplier
        {
            SupplierCode = "SUP-" + Guid.NewGuid().ToString("N")[..6],
            Name = "HSN Supplier",
            IsActive = true,
        };
        _fixture.Context.Suppliers.Add(supplier);
        await _fixture.Context.SaveChangesAsync();
        return supplier;
    }

    private Task ChangeHsnAsync(int productId, string? hsn) =>
        ChangeHsnAsync(productId, hsn, _products, _fixture.Context, _ownerId);

    private static async Task ChangeHsnAsync(
        int productId, string? hsn, ProductService products, KiranaDbContext db, int ownerId)
    {
        var product = await db.Products.AsNoTracking().SingleAsync(p => p.Id == productId);
        await products.UpdateAsync(productId, new UpdateProductRequest
        {
            Name = product.Name,
            Unit = product.Unit,
            PurchasePrice = product.PurchasePrice,
            Mrp = product.Mrp,
            SellingPrice = product.SellingPrice,
            GstRatePercent = product.GstRatePercent,
            HsnCode = hsn,
            PricingType = product.PricingType,
            PerformedByUserId = ownerId,
        });
    }

    private Task<Sale> SellAsync(Product product, decimal quantity) =>
        _sales.CompleteSaleAsync(new CompleteSaleRequest
        {
            CashierUserId = _ownerId,
            Lines = [new SaleLineInput { ProductId = product.Id, Quantity = quantity }],
            Payments = [new SalePaymentInput { Method = PaymentMethod.Cash, Amount = quantity * 100m, AmountTendered = quantity * 100m }],
        });

    private Task<SalesReturn> ReturnAsync(int saleId, int saleItemId, decimal quantity) =>
        _salesReturns.ProcessReturnAsync(new CreateSalesReturnRequest
        {
            SaleId = saleId,
            ProcessedByUserId = _ownerId,
            RefundMethod = RefundMethod.Cash,
            Lines = [new SalesReturnLineInput { SaleItemId = saleItemId, Quantity = quantity }],
        });

    private async Task<string?> SaleHsnAsync(int saleId) =>
        (await _fixture.Context.SaleItems.AsNoTracking().SingleAsync(i => i.SaleId == saleId)).HsnCodeSnapshot;

    private async Task<Sale> LoadSaleAsync(int saleId) =>
        await _fixture.Context.Sales.AsNoTracking()
            // Product is loaded on purpose: a regression that fell back to current master data
            // would then produce a real value here rather than a null that hides the mistake.
            .Include(s => s.Items).ThenInclude(i => i.Product)
            .Include(s => s.Payments)
            .SingleAsync(s => s.Id == saleId);

    private Store CurrentStore() => _fixture.Context.Stores.AsNoTracking().Single();

    public void Dispose() => _fixture.Dispose();
}
