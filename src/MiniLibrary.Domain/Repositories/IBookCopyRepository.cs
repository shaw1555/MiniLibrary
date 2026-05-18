using MiniLibrary.Domain.Entities;
using MiniLibrary.Domain.ValueObjects;

namespace MiniLibrary.Domain.Repositories;

/// <summary>
/// Port: load and persist <see cref="BookCopy"/> aggregates (copy + current/historical loan state).
/// </summary>
public interface IBookCopyRepository
{
    Task<BookCopy?> GetByIdAsync(CopyId id, CancellationToken cancellationToken = default);

    /// <summary>Persist the whole aggregate after domain changes (lend, return, etc.).</summary>
    Task SaveAsync(BookCopy copy, CancellationToken cancellationToken = default);
}
