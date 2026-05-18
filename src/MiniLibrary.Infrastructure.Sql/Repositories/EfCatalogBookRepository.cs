using Microsoft.EntityFrameworkCore;
using MiniLibrary.Domain.Entities;
using MiniLibrary.Domain.Repositories;
using MiniLibrary.Domain.ValueObjects;
using MiniLibrary.Infrastructure.Sql.Persistence;

namespace MiniLibrary.Infrastructure.Sql.Repositories;

public sealed class EfCatalogBookRepository : ICatalogBookRepository
{
    private readonly MiniLibraryDbContext _db;

    public EfCatalogBookRepository(MiniLibraryDbContext db) => _db = db;

    public async Task<CatalogBook?> GetByIdAsync(CatalogBookId id, CancellationToken cancellationToken = default)
    {
        var row = await _db.CatalogBooks.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id.Value, cancellationToken);
        return row is null
            ? null
            : CatalogBook.Restore(
                CatalogBookId.Create(row.Id),
                Isbn.Create(row.Isbn),
                BookTitle.Create(row.Title));
    }

    public async Task SaveAsync(CatalogBook book, CancellationToken cancellationToken = default)
    {
        var existing = await _db.CatalogBooks.FindAsync([book.Id.Value], cancellationToken);
        if (existing is null)
        {
            _db.CatalogBooks.Add(new CatalogBookRecord
            {
                Id = book.Id.Value,
                Isbn = book.Isbn.ToString(),
                Title = book.Title.ToString()
            });
        }

        await _db.SaveChangesAsync(cancellationToken);
    }
}
