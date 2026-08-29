using System.Text;
using Kirana.Application.Authentication;
using Kirana.Application.Barcodes;
using Kirana.Application.Products;
using Kirana.Infrastructure.Persistence;
using Kirana.Tests.TestSupport;
using Microsoft.EntityFrameworkCore;

namespace Kirana.Tests.Products;

/// <summary>
/// Import writes Product.HsnCode directly instead of going through ProductService, so the Phase 18B
/// structural rule has to be enforced on the row as well or the file becomes a way around it.
/// </summary>
public sealed class ProductImportHsnValidationTests : IDisposable
{
    private const string Header =
        "Name,SKU,Barcode,Category,Brand,Unit,Purchase Price,MRP,Selling Price,GST %,HSN Code,Minimum Stock,Reorder Quantity,Opening Stock";

    private readonly SqliteDbContextFixture _fixture = new();
    private readonly ProductImportService _sut;
    private readonly int _ownerId;

    public ProductImportHsnValidationTests()
    {
        _ownerId = _fixture.SeedOwnerAsync().GetAwaiter().GetResult().Id;
        var db = _fixture.Context;
        var sequence = new EfSequenceGenerator(db);
        var audit = new EfAuditLogger(db);
        var permissions = new PermissionEnforcer(db);
        var barcodes = new BarcodeService(db, sequence, audit, permissions);
        _sut = new ProductImportService(db, sequence, audit, barcodes, permissions,
            new ProductPricingService(db, audit, permissions));
    }

    private Task<ProductImportPreview> PreviewAsync(params string[] rows) =>
        _sut.BuildPreviewAsync(
            new MemoryStream(Encoding.UTF8.GetBytes(Header + "\r\n" + string.Join("\r\n", rows) + "\r\n")),
            "products.csv", _ownerId);

    private static string Row(string hsn) =>
        $"Imported Product,IMP-1,,Grocery,Tata,Piece,18,25,22,5,{hsn},10,20,100";

    [Theory]
    [InlineData("1234")]
    [InlineData("123456")]
    [InlineData("04012000")]
    public async Task Valid_hsn_rows_import_cleanly(string hsn)
    {
        var preview = await PreviewAsync(Row(hsn));

        Assert.Equal(0, preview.ErrorCount);
    }

    [Fact]
    public async Task Blank_hsn_is_still_importable()
    {
        var preview = await PreviewAsync(Row(string.Empty));

        Assert.Equal(0, preview.ErrorCount);
    }

    [Theory]
    [InlineData("123")]
    [InlineData("12345")]
    [InlineData("1234567")]
    [InlineData("12AB34")]
    public async Task Malformed_hsn_rows_are_flagged_and_skipped(string hsn)
    {
        var preview = await PreviewAsync(Row(hsn));

        var row = Assert.Single(preview.Rows);
        Assert.Equal(ProductImportRowStatus.Error, row.Status);
        Assert.Contains(row.Errors, e => e.Contains("HSN", StringComparison.OrdinalIgnoreCase));
    }

    /// <summary>The whole point: a malformed HSN in a file must never reach the products table.</summary>
    [Fact]
    public async Task Malformed_hsn_never_reaches_the_database()
    {
        var preview = await PreviewAsync(Row("12345"));

        await _sut.CommitAsync(preview, _ownerId);

        Assert.Equal(0, await _fixture.Context.Products.CountAsync());
    }

    public void Dispose() => _fixture.Dispose();
}
