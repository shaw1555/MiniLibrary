using Microsoft.EntityFrameworkCore;
using MiniLibrary.Domain.Entities;
using MiniLibrary.Domain.Repositories;
using MiniLibrary.Domain.ValueObjects;
using MiniLibrary.Infrastructure.Sql.Persistence;

namespace MiniLibrary.Infrastructure.Sql.Repositories;

public sealed class EfBookCopyRepository : IBookCopyRepository
{
    private readonly MiniLibraryDbContext _db;

    public EfBookCopyRepository(MiniLibraryDbContext db) => _db = db;

    public async Task<BookCopy?> GetByIdAsync(CopyId id, CancellationToken cancellationToken = default)
    {
        var copyRow = await _db.BookCopies.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id.Value, cancellationToken);
        if (copyRow is null)
            return null;

        var loanRow = await _db.Loans.AsNoTracking()
            .Where(x => x.CopyId == id.Value)
            .OrderByDescending(x => x.LentOn)
            .FirstOrDefaultAsync(cancellationToken);

        Loan? loan = null;
        if (loanRow is not null)
        {
            loan = Loan.Restore(
                LoanId.Create(loanRow.Id),
                MemberId.Create(loanRow.MemberId),
                DueDate.FromIsoDate(loanRow.DueDate.ToString("yyyy-MM-dd")),
                loanRow.LentOn,
                loanRow.ReturnedOn);
        }

        return BookCopy.Restore(
            CopyId.Create(copyRow.Id),
            CatalogBookId.Create(copyRow.CatalogBookId),
            loan);
    }

    public async Task SaveAsync(BookCopy copy, CancellationToken cancellationToken = default)
    {
        var copyRow = await _db.BookCopies.FindAsync([copy.Id.Value], cancellationToken);
        if (copyRow is null)
        {
            copyRow = new BookCopyRecord { Id = copy.Id.Value, CatalogBookId = copy.CatalogBookId.Value };
            _db.BookCopies.Add(copyRow);
        }

        if (copy.LastLoan is { } loan)
        {
            var loanRow = await _db.Loans.FindAsync([loan.Id.Value], cancellationToken);
            if (loanRow is null)
            {
                _db.Loans.Add(new LoanRecord
                {
                    Id = loan.Id.Value,
                    CopyId = copy.Id.Value,
                    MemberId = loan.MemberId.Value,
                    DueDate = DateOnly.Parse(loan.DueDate.ToString()),
                    LentOn = loan.LentOn,
                    ReturnedOn = loan.ReturnedOn
                });
            }
            else
            {
                loanRow.MemberId = loan.MemberId.Value;
                loanRow.DueDate = DateOnly.Parse(loan.DueDate.ToString());
                loanRow.LentOn = loan.LentOn;
                loanRow.ReturnedOn = loan.ReturnedOn;
            }
        }

        await _db.SaveChangesAsync(cancellationToken);
    }
}
