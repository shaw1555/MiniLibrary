namespace MiniLibrary.Domain.Errors;

/// <summary>Thrown when domain rules or value-object invariants are violated.</summary>
public sealed class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}
