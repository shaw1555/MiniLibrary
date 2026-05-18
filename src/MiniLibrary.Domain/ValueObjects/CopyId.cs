namespace MiniLibrary.Domain.ValueObjects;

/// <summary>Identity of one physical book copy on the shelf.</summary>
public sealed record CopyId
{
    public string Value { get; }

    private CopyId(string value) => Value = value;

    public static CopyId Create(string raw)
    {
        var value = raw?.Trim();
        if (string.IsNullOrEmpty(value))
            throw new Errors.DomainException("CopyId cannot be empty");
        return new CopyId(value);
    }

    public static CopyId Generate() => new(Guid.NewGuid().ToString());

    public override string ToString() => Value;
}
