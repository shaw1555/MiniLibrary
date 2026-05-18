using MiniLibrary.Domain.Entities;
using MiniLibrary.Domain.Repositories;
using MiniLibrary.Domain.ValueObjects;

namespace MiniLibrary.Domain.Tests.Fakes;

/// <summary>
/// Test-only in-memory adapters. Step 7 will add real infrastructure implementations.
/// Mirrors: book_copies + loans tables.
/// </summary>
public sealed class InMemoryMemberRepository : IMemberRepository
{
    private readonly Dictionary<string, Member> _store = new();

    public Task<Member?> GetByIdAsync(MemberId id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_store.TryGetValue(id.Value, out var member) ? member : null);

    public Task SaveAsync(Member member, CancellationToken cancellationToken = default)
    {
        _store[member.Id.Value] = member;
        return Task.CompletedTask;
    }
}

public sealed class InMemoryCatalogBookRepository : ICatalogBookRepository
{
    private readonly Dictionary<string, CatalogBook> _store = new();

    public Task<CatalogBook?> GetByIdAsync(CatalogBookId id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_store.TryGetValue(id.Value, out var book) ? book : null);

    public Task SaveAsync(CatalogBook book, CancellationToken cancellationToken = default)
    {
        _store[book.Id.Value] = book;
        return Task.CompletedTask;
    }
}

public sealed class InMemoryBookCopyRepository : IBookCopyRepository
{
    private readonly Dictionary<string, StoredCopy> _copies = new();

    public Task<BookCopy?> GetByIdAsync(CopyId id, CancellationToken cancellationToken = default)
    {
        if (!_copies.TryGetValue(id.Value, out var stored))
            return Task.FromResult<BookCopy?>(null);

        Loan? loan = null;
        if (stored.Loan is not null)
        {
            loan = Loan.Restore(
                stored.Loan.LoanId,
                stored.Loan.MemberId,
                stored.Loan.DueDate,
                stored.Loan.LentOn,
                stored.Loan.ReturnedOn);
        }

        return Task.FromResult<BookCopy?>(
            BookCopy.Restore(id, stored.CatalogBookId, loan));
    }

    public Task SaveAsync(BookCopy copy, CancellationToken cancellationToken = default)
    {
        StoredLoan? loan = null;
        if (copy.LastLoan is { } l)
        {
            loan = new StoredLoan(l.Id, l.MemberId, l.DueDate, l.LentOn, l.ReturnedOn);
        }

        _copies[copy.Id.Value] = new StoredCopy(copy.CatalogBookId, loan);
        return Task.CompletedTask;
    }

    private sealed record StoredCopy(CatalogBookId CatalogBookId, StoredLoan? Loan);

    private sealed record StoredLoan(
        LoanId LoanId,
        MemberId MemberId,
        DueDate DueDate,
        DateOnly LentOn,
        DateOnly? ReturnedOn);
}
