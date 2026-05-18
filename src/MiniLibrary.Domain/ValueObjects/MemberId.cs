namespace MiniLibrary.Domain.ValueObjects;

/// <summary>Stable identity of a registered library member.</summary>
public sealed record MemberId
{
    public string Value { get; }

    private MemberId(string value) => Value = value;

    public static MemberId Create(string raw)
    {
        var value = raw?.Trim();
        if (string.IsNullOrEmpty(value))
            throw new Errors.DomainException("MemberId cannot be empty");
        return new MemberId(value);
    }

    public static MemberId Generate() => new(Guid.NewGuid().ToString());

    public override string ToString() => Value;
}
