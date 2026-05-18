using System.Text.RegularExpressions;

namespace MiniLibrary.Domain.ValueObjects;

/// <summary>International Standard Book Number (ISBN-13).</summary>
public sealed record Isbn
{
    private static readonly Regex ThirteenDigits = new(@"^\d{13}$", RegexOptions.Compiled);

    public string Digits { get; }

    private Isbn(string digits) => Digits = digits;

    public static Isbn Create(string raw)
    {
        var normalized = raw.Replace("-", "").Replace(" ", "");
        if (!ThirteenDigits.IsMatch(normalized))
            throw new Errors.DomainException("ISBN must be 13 digits (ISBN-13)");
        if (!IsValidCheckDigit(normalized))
            throw new Errors.DomainException("ISBN check digit is invalid");
        return new Isbn(normalized);
    }

    public string Formatted()
    {
        var d = Digits;
        return $"{d[..3]}-{d[3]}-{d.Substring(4, 2)}-{d.Substring(6, 6)}-{d[12]}";
    }

    public override string ToString() => Digits;

    private static bool IsValidCheckDigit(string isbn13)
    {
        var sum = 0;
        for (var i = 0; i < 12; i++)
        {
            var digit = isbn13[i] - '0';
            sum += i % 2 == 0 ? digit : digit * 3;
        }
        var check = (10 - (sum % 10)) % 10;
        return check == isbn13[12] - '0';
    }
}
