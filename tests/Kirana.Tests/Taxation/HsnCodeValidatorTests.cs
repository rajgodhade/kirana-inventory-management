using Kirana.Domain.Taxation;

namespace Kirana.Tests.Taxation;

/// <summary>
/// Structural HSN policy (Phase 18B): 4, 6 or 8 digits, nothing else. Missing is permitted so
/// pre-existing products stay editable. Existence in an official GST HSN master is never asserted.
/// </summary>
public class HsnCodeValidatorTests
{
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    public void Missing_hsn_is_permitted(string? value)
    {
        var result = HsnCodeValidator.Validate(value);

        Assert.Equal(HsnValidationStatus.Missing, result.Status);
        Assert.False(result.IsValid);
        Assert.True(result.IsAcceptableForWrite);
        Assert.Null(result.ErrorMessage);
        HsnCodeValidator.EnsureValidForWrite(value);
    }

    [Theory]
    [InlineData("1234")]
    [InlineData("123456")]
    [InlineData("12345678")]
    [InlineData("0401")]
    [InlineData("04012000")]
    [InlineData("00000000")]
    public void Four_six_and_eight_digit_codes_are_valid(string value)
    {
        var result = HsnCodeValidator.Validate(value);

        Assert.Equal(HsnValidationStatus.Valid, result.Status);
        Assert.True(result.IsValid);
        Assert.True(result.IsAcceptableForWrite);
        HsnCodeValidator.EnsureValidForWrite(value);
    }

    [Theory]
    [InlineData("1")]
    [InlineData("12")]
    [InlineData("123")]
    [InlineData("12345")]
    [InlineData("1234567")]
    [InlineData("123456789")]
    public void Unsupported_digit_lengths_are_rejected(string value) => AssertRejected(value);

    [Theory]
    [InlineData("12AB34")]
    [InlineData("ABCD")]
    [InlineData("12-3456")]
    [InlineData("1234.56")]
    [InlineData("12 34")]
    [InlineData("1234 5678")]
    [InlineData("+1234")]
    [InlineData("१२३४")]
    public void Non_numeric_codes_are_rejected(string value) => AssertRejected(value);

    /// <summary>Surrounding whitespace is tolerated; the code inside still has to be well formed.</summary>
    [Theory]
    [InlineData(" 1234 ")]
    [InlineData("\t04012000\t")]
    public void Surrounding_whitespace_does_not_invalidate_a_good_code(string value) =>
        Assert.Equal(HsnValidationStatus.Valid, HsnCodeValidator.Validate(value).Status);

    [Fact]
    public void Rejection_message_states_the_rule()
    {
        var message = HsnCodeValidator.Validate("12345").ErrorMessage;

        Assert.NotNull(message);
        Assert.Contains("4, 6, or 8", message);
    }

    [Fact]
    public void EnsureValidForWrite_throws_only_for_malformed_values()
    {
        var ex = Assert.Throws<ArgumentException>(() => HsnCodeValidator.EnsureValidForWrite("12345"));
        Assert.Contains("4, 6, or 8", ex.Message);
    }

    /// <summary>Validation is a pure function: same input, same answer, no shared state.</summary>
    [Fact]
    public void Validation_is_deterministic_and_side_effect_free()
    {
        for (var i = 0; i < 100; i++)
        {
            Assert.Equal(HsnValidationStatus.Valid, HsnCodeValidator.Validate("040120 00".Replace(" ", string.Empty)).Status);
            Assert.Equal(HsnValidationStatus.StructurallyInvalid, HsnCodeValidator.Validate("12345").Status);
            Assert.Equal(HsnValidationStatus.Missing, HsnCodeValidator.Validate(null).Status);
        }
    }

    /// <summary>Guards the documented boundary: HSN is never derived from a GST rate.</summary>
    [Theory]
    [InlineData("5")]
    [InlineData("12")]
    [InlineData("18")]
    [InlineData("28")]
    public void Gst_rate_shaped_values_are_not_valid_hsn(string rateLike) => AssertRejected(rateLike);

    private static void AssertRejected(string value)
    {
        var result = HsnCodeValidator.Validate(value);

        Assert.Equal(HsnValidationStatus.StructurallyInvalid, result.Status);
        Assert.False(result.IsValid);
        Assert.False(result.IsAcceptableForWrite);
        Assert.NotNull(result.ErrorMessage);
        Assert.Throws<ArgumentException>(() => HsnCodeValidator.EnsureValidForWrite(value));
    }
}
