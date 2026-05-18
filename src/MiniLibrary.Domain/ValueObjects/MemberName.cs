namespace MiniLibrary.Domain.ValueObjects;

/// <summary>Display name of a library member (can change over time).</summary>
public sealed record MemberName
{
    private const int MaxLength = 200;

    public string Value { get; }

    private MemberName(string value) => Value = value;

    public static MemberName Create(string raw)
    {
        var value = raw?.Trim();
        if (string.IsNullOrEmpty(value))
            throw new Errors.DomainException("Member name cannot be empty");
        if (value.Length > MaxLength)
            throw new Errors.DomainException($"Member name cannot exceed {MaxLength} characters");
        return new MemberName(value);
    }

    public override string ToString() => Value;
}
