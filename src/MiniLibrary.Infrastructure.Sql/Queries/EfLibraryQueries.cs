using Microsoft.EntityFrameworkCore;
using MiniLibrary.Application.Queries;

namespace MiniLibrary.Infrastructure.Sql.Queries;

public sealed class EfLibraryQueries : ILibraryQueries
{
    private readonly MiniLibraryDbContext _db;

    public EfLibraryQueries(MiniLibraryDbContext db) => _db = db;

    public async Task<IReadOnlyList<MemberDto>> ListMembersAsync(CancellationToken cancellationToken = default) =>
        await _db.Members.AsNoTracking()
            .OrderBy(x => x.Name)
            .Select(x => new MemberDto(x.Id, x.Name))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<CatalogBookDto>> ListCatalogBooksAsync(CancellationToken cancellationToken = default) =>
        await _db.CatalogBooks.AsNoTracking()
            .OrderBy(x => x.Title)
            .Select(x => new CatalogBookDto(x.Id, x.Isbn, x.Title))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<BookCopyDto>> ListCopiesAsync(CancellationToken cancellationToken = default)
    {
        var copies = await _db.BookCopies.AsNoTracking()
            .Include(x => x.CatalogBook)
            .OrderBy(x => x.CatalogBook!.Title)
            .ToListAsync(cancellationToken);

        var activeLoans = await _db.Loans.AsNoTracking()
            .Where(x => x.ReturnedOn == null)
            .Include(x => x.Member)
            .ToListAsync(cancellationToken);

        var loanByCopy = activeLoans.ToDictionary(x => x.CopyId);

        return copies.Select(c =>
        {
            loanByCopy.TryGetValue(c.Id, out var loan);
            return new BookCopyDto(
                c.Id,
                c.CatalogBookId,
                c.CatalogBook.Title,
                loan is null,
                loan?.MemberId,
                loan?.Member.Name,
                loan?.DueDate.ToString("yyyy-MM-dd"),
                loan?.LentOn);
        }).ToList();
    }

    public async Task<BookCopyDto?> GetCopyAsync(string copyId, CancellationToken cancellationToken = default)
    {
        var list = await ListCopiesAsync(cancellationToken);
        return list.FirstOrDefault(x => x.Id == copyId);
    }
}
