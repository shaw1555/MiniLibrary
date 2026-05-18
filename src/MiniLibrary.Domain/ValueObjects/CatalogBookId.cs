namespace MiniLibrary.Domain.ValueObjects;

/// <summary>Identity of a book title in the catalog (not a physical copy).</summary>
public sealed record CatalogBookId
{
    public string Value { get; }

    private CatalogBookId(string value) => Value = value;

    public static CatalogBookId Create(string raw)
    {
        var value = raw?.Trim();
        if (string.IsNullOrEmpty(value))
            throw new Errors.DomainException("CatalogBookId cannot be empty");
        return new CatalogBookId(value);
    }

    public static CatalogBookId Generate() => new(Guid.NewGuid().ToString());

    public override string ToString() => Value;
}
