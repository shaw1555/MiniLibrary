namespace MiniLibrary.Domain.ValueObjects;

/// <summary>Identity of one lend/return cycle.</summary>
public sealed record LoanId
{
    public string Value { get; }

    private LoanId(string value) => Value = value;

    internal static LoanId Generate() => new(Guid.NewGuid().ToString());

    public static LoanId Create(string raw)
    {
        var value = raw?.Trim();
        if (string.IsNullOrEmpty(value))
            throw new Errors.DomainException("LoanId cannot be empty");
        return new LoanId(value);
    }

    public override string ToString() => Value;
}
