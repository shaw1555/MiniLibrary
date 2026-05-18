namespace MiniLibrary.Domain.ValueObjects;

/// <summary>Title of a book in the catalog.</summary>
public sealed record BookTitle
{
    private const int MaxLength = 500;

    public string Value { get; }

    private BookTitle(string value) => Value = value;

    public static BookTitle Create(string raw)
    {
        var value = raw?.Trim();
        if (string.IsNullOrEmpty(value))
            throw new Errors.DomainException("Book title cannot be empty");
        if (value.Length > MaxLength)
            throw new Errors.DomainException($"Book title cannot exceed {MaxLength} characters");
        return new BookTitle(value);
    }

    public override string ToString() => Value;
}
