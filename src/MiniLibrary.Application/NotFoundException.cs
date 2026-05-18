namespace MiniLibrary.Application;

/// <summary>Application-level: requested resource does not exist.</summary>
public sealed class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
}
