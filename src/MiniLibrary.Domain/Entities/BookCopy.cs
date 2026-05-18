using MiniLibrary.Domain.ValueObjects;

namespace MiniLibrary.Domain.Entities;

/// <summary>
/// Aggregate root: one physical copy and its lending lifecycle.
/// All lend/return rules go through this type.
/// </summary>
public sealed class BookCopy
{
    private Loan? _activeLoan;

    public CopyId Id { get; }
    public CatalogBookId CatalogBookId { get; }

    /// <summary>True when the copy can be lent (not currently on an active loan).</summary>
    public bool IsAvailable => _activeLoan is null || !_activeLoan.IsActive;

    /// <summary>Current loan while on loan; null when available.</summary>
    public Loan? ActiveLoan => _activeLoan is { IsActive: true } ? _activeLoan : null;

    /// <summary>Loan data for persistence (active or most recently returned).</summary>
    public Loan? LastLoan => _activeLoan;

    private BookCopy(CopyId id, CatalogBookId catalogBookId)
    {
        Id = id;
        CatalogBookId = catalogBookId;
    }

    public static BookCopy AddCopy(CatalogBookId catalogBookId) =>
        new(CopyId.Generate(), catalogBookId);

    public static BookCopy Restore(CopyId id, CatalogBookId catalogBookId, Loan? loan = null)
    {
        var copy = new BookCopy(id, catalogBookId);
        copy._activeLoan = loan;
        return copy;
    }

    /// <param name="lendDate">Calendar day of lending (usually today).</param>
    public void Lend(MemberId memberId, DueDate dueDate, DateOnly lendDate)
    {
        if (!IsAvailable)
            throw new Errors.DomainException("Copy is not available");

        var lendDay = DueDate.FromDateOnly(lendDate);
        if (dueDate.IsBefore(lendDay))
            throw new Errors.DomainException("Due date cannot be before the lend date");

        _activeLoan = Loan.Start(memberId, dueDate, lendDate);
    }

    /// <param name="returnDate">Calendar day of return (usually today).</param>
    public void Return(DateOnly returnDate)
    {
        if (_activeLoan is null || !_activeLoan.IsActive)
            throw new Errors.DomainException("Copy is not on loan");

        _activeLoan.CompleteReturn(returnDate);
    }
}
