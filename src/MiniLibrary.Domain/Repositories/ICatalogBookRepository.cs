using MiniLibrary.Domain.Entities;
using MiniLibrary.Domain.ValueObjects;

namespace MiniLibrary.Domain.Repositories;

/// <summary>Port: load and persist <see cref="CatalogBook"/> catalog entries.</summary>
public interface ICatalogBookRepository
{
    Task<CatalogBook?> GetByIdAsync(CatalogBookId id, CancellationToken cancellationToken = default);

    Task SaveAsync(CatalogBook book, CancellationToken cancellationToken = default);
}
