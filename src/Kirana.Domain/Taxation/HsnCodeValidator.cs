using System.Text.RegularExpressions;

namespace Kirana.Domain.Taxation;

public enum HsnValidationStatus
{
    /// <summary>No HSN supplied. Permitted — see <see cref="HsnCodeValidator"/>.</summary>
    Missing,
    StructurallyInvalid,
    Valid,
}

public sealed record HsnCodeValidationResult(HsnValidationStatus Status, string? ErrorMessage = null)
{
    public bool IsValid => Status == HsnValidationStatus.Valid;

    /// <summary>True when the value may be persisted. Missing is acceptable; only a supplied but
    /// malformed code is refused.</summary>
    public bool IsAcceptableForWrite => Status != HsnValidationStatus.StructurallyInvalid;
}

/// <summary>
/// Single HSN structural validation policy, shared by product create/update, CSV/XLSX import and
/// the product edit dialog — mirroring <see cref="GstinValidator"/>.
///
/// <para><b>Structural validation only.</b> A code that passes here is well-formed, not proven to
/// exist: the application holds no authoritative GST HSN master, so existence is never asserted.
/// HSN is likewise never inferred from a product name, GST rate, category, brand or GSTIN.</para>
///
/// <para>Missing is deliberately permitted. Existing products predate this rule and must stay
/// editable, and nothing here backfills or rewrites historical transaction snapshots.</para>
/// </summary>
public static partial class HsnCodeValidator
{
    public static HsnCodeValidationResult Validate(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return new(HsnValidationStatus.Missing);
        }

        return HsnPattern().IsMatch(value.Trim())
            ? new(HsnValidationStatus.Valid)
            : new(HsnValidationStatus.StructurallyInvalid,
                "HSN code must be 4, 6, or 8 digits — no letters, spaces, or punctuation.");
    }

    /// <summary>Throws when a supplied HSN is malformed. A missing HSN passes.</summary>
    public static void EnsureValidForWrite(string? value)
    {
        var result = Validate(value);
        if (!result.IsAcceptableForWrite)
        {
            throw new ArgumentException(result.ErrorMessage);
        }
    }

    // GST uses 4-, 6- and 8-digit HSN. 5 and 7 digits are not valid tariff granularities.
    [GeneratedRegex("^(?:[0-9]{4}|[0-9]{6}|[0-9]{8})$", RegexOptions.CultureInvariant)]
    private static partial Regex HsnPattern();
}
