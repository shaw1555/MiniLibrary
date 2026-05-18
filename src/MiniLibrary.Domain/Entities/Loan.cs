using MiniLibrary.Domain.ValueObjects;

namespace MiniLibrary.Domain.Entities;

/// <summary>
/// One lend cycle for a copy. Child entity inside the <see cref="BookCopy"/> aggregate.
/// </summary>
public sealed class Loan
{
    public LoanId Id { get; }
    public MemberId MemberId { get; }
    public DueDate DueDate { get; }
    public DateOnly LentOn { get; }
    public DateOnly? ReturnedOn { get; private set; }

    public bool IsActive => ReturnedOn is null;

    private Loan(LoanId id, MemberId memberId, DueDate dueDate, DateOnly lentOn)
    {
        Id = id;
        MemberId = memberId;
        DueDate = dueDate;
        LentOn = lentOn;
    }

    internal static Loan Start(MemberId memberId, DueDate dueDate, DateOnly lentOn) =>
        new(LoanId.Generate(), memberId, dueDate, lentOn);

    public static Loan Restore(
        LoanId id,
        MemberId memberId,
        DueDate dueDate,
        DateOnly lentOn,
        DateOnly? returnedOn) =>
        new(id, memberId, dueDate, lentOn) { ReturnedOn = returnedOn };

    internal void CompleteReturn(DateOnly returnDate)
    {
        if (!IsActive)
            throw new Errors.DomainException("Loan is already returned");
        if (returnDate < LentOn)
            throw new Errors.DomainException("Return date cannot be before lend date");
        ReturnedOn = returnDate;
    }
}
