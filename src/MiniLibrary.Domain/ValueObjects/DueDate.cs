using System.Text.RegularExpressions;

namespace MiniLibrary.Domain.ValueObjects;

/// <summary>Calendar due date (no time-of-day), stored as YYYY-MM-DD.</summary>
public sealed record DueDate
{
    private static readonly Regex IsoDate = new(@"^\d{4}-\d{2}-\d{2}$", RegexOptions.Compiled);

    public string IsoDateString { get; }

    private DueDate(string isoDate) => IsoDateString = isoDate;

    public static DueDate FromIsoDate(string raw)
    {
        var value = raw?.Trim();
        if (string.IsNullOrEmpty(value) || !IsoDate.IsMatch(value))
            throw new Errors.DomainException("Due date must be YYYY-MM-DD");

        if (!DateOnly.TryParseExact(value, "yyyy-MM-dd", out var date))
            throw new Errors.DomainException("Due date is not a valid calendar day");

        return new DueDate(date.ToString("yyyy-MM-dd"));
    }

    public static DueDate FromDateOnly(DateOnly date) =>
        FromIsoDate(date.ToString("yyyy-MM-dd"));

    public bool IsBefore(DueDate other) => IsoDateString.CompareTo(other.IsoDateString) < 0;

    public bool IsAfter(DueDate other) => IsoDateString.CompareTo(other.IsoDateString) > 0;

    public override string ToString() => IsoDateString;
}
