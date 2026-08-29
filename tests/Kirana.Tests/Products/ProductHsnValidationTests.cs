using Kirana.Application.Authentication;
using Kirana.Application.Barcodes;
using Kirana.Application.Products;
using Kirana.Domain.Entities;
using Kirana.Infrastructure.Persistence;
using Kirana.Tests.TestSupport;
using Microsoft.EntityFrameworkCore;

namespace Kirana.Tests.Products;

/// <summary>
/// Phase 18B: the structural HSN rule is enforced at the service boundary, so it holds no matter
/// which UI or importer supplies the value. A missing HSN stays legal.
/// </summary>
public sealed class ProductHsnValidationTests : IDisposable
{
    private readonly SqliteDbContextFixture _fixture = new();
    private readonly ProductService _sut;
    private readonly int _ownerId;

    public ProductHsnValidationTests()
    {
        _ownerId = _fixture.SeedOwnerAsync().GetAwaiter().GetResult().Id;
        var db = _fixture.Context;
        var sequence = new EfSequenceGenerator(db);
        var audit = new EfAuditLogger(db);
        var permissions = new PermissionEnforcer(db);
        _sut = new ProductService(db, sequence, audit, new BarcodeService(db, sequence, audit, permissions),
            permissions, new ProductPricingService(db, audit, permissions));
    }

    [Theory]
    [InlineData("1234")]
    [InlineData("123456")]
    [InlineData("04012000")]
    public async Task Create_accepts_a_structurally_valid_hsn(string hsn)
    {
        var product = await _sut.CreateAsync(Request(hsn));

        Assert.Equal(hsn, product.HsnCode);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Create_allows_a_missing_hsn(string? hsn)
    {
        var product = await _sut.CreateAsync(Request(hsn));

        Assert.Equal(hsn, product.HsnCode);
    }

    [Theory]
    [InlineData("123")]
    [InlineData("12345")]
    [InlineData("1234567")]
    [InlineData("123456789")]
    [InlineData("12AB34")]
    [InlineData("12-3456")]
    public async Task Create_rejects_a_malformed_hsn(string hsn)
    {
        var ex = await Assert.ThrowsAsync<ArgumentException>(() => _sut.CreateAsync(Request(hsn)));

        Assert.Contains("4, 6, or 8", ex.Message);
    }

    /// <summary>A rejected create must leave nothing behind — validation runs before any writes.</summary>
    [Fact]
    public async Task Rejected_create_persists_no_product()
    {
        var before = await _fixture.Context.Products.CountAsync();

        await Assert.ThrowsAsync<ArgumentException>(() => _sut.CreateAsync(Request("12345")));

        Assert.Equal(before, await _fixture.Context.Products.CountAsync());
    }

    [Fact]
    public async Task Update_rejects_a_malformed_hsn_and_leaves_the_stored_value_intact()
    {
        var product = await _sut.CreateAsync(Request("04012000"));

        await Assert.ThrowsAsync<ArgumentException>(() => _sut.UpdateAsync(product.Id, Update(product, "12345")));

        var reloaded = await _fixture.Context.Products.AsNoTracking().SingleAsync(p => p.Id == product.Id);
        Assert.Equal("04012000", reloaded.HsnCode);
    }

    [Fact]
    public async Task Update_accepts_a_valid_hsn_change()
    {
        var product = await _sut.CreateAsync(Request("04012000"));

        await _sut.UpdateAsync(product.Id, Update(product, "1905"));

        var reloaded = await _fixture.Context.Products.AsNoTracking().SingleAsync(p => p.Id == product.Id);
        Assert.Equal("1905", reloaded.HsnCode);
    }

    [Fact]
    public async Task Update_can_clear_an_hsn()
    {
        var product = await _sut.CreateAsync(Request("04012000"));

        await _sut.UpdateAsync(product.Id, Update(product, null));

        var reloaded = await _fixture.Context.Products.AsNoTracking().SingleAsync(p => p.Id == product.Id);
        Assert.Null(reloaded.HsnCode);
    }

    /// <summary>Rejecting an edit must not emit an audit trail for a change that never happened.</summary>
    [Fact]
    public async Task Rejected_update_writes_no_audit_entry()
    {
        var product = await _sut.CreateAsync(Request("04012000"));
        var before = await _fixture.Context.AuditLogs.CountAsync();

        await Assert.ThrowsAsync<ArgumentException>(() => _sut.UpdateAsync(product.Id, Update(product, "12AB34")));

        Assert.Equal(before, await _fixture.Context.AuditLogs.CountAsync());
    }

    private CreateProductRequest Request(string? hsn) => new()
    {
        Name = "HSN Product " + Guid.NewGuid().ToString("N")[..6],
        Unit = UnitOfMeasure.Piece,
        PurchasePrice = 40m,
        Mrp = 130m,
        SellingPrice = 100m,
        GstRatePercent = 18m,
        HsnCode = hsn,
        PricingType = PricingType.Exclusive,
        PerformedByUserId = _ownerId,
    };

    private UpdateProductRequest Update(Product product, string? hsn) => new()
    {
        Name = product.Name,
        Unit = product.Unit,
        PurchasePrice = product.PurchasePrice,
        Mrp = product.Mrp,
        SellingPrice = product.SellingPrice,
        GstRatePercent = product.GstRatePercent,
        HsnCode = hsn,
        PricingType = product.PricingType,
        PerformedByUserId = _ownerId,
    };

    public void Dispose() => _fixture.Dispose();
}
