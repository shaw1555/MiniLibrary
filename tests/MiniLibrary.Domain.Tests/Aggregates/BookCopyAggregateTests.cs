using MiniLibrary.Domain.Entities;
using MiniLibrary.Domain.Errors;
using MiniLibrary.Domain.ValueObjects;

namespace MiniLibrary.Domain.Tests.Aggregates;

public class BookCopyAggregateTests
{
    private static readonly DateOnly LendDay = new(2026, 5, 16);

    [Fact]
    public void New_copy_is_available()
    {
        var copy = CreateCopy();
        Assert.True(copy.IsAvailable);
        Assert.Null(copy.ActiveLoan);
    }

    [Fact]
    public void Lend_makes_copy_unavailable()
    {
        var copy = CreateCopy();
        var member = Member.Register(MemberName.Create("Alice"));

        copy.Lend(member.Id, DueDate.FromIsoDate("2026-06-01"), LendDay);

        Assert.False(copy.IsAvailable);
        Assert.NotNull(copy.ActiveLoan);
        Assert.Equal(member.Id, copy.ActiveLoan!.MemberId);
    }

    [Fact]
    public void Cannot_lend_copy_twice()
    {
        var copy = CreateCopy();
        var alice = Member.Register(MemberName.Create("Alice"));
        var bob = Member.Register(MemberName.Create("Bob"));

        copy.Lend(alice.Id, DueDate.FromIsoDate("2026-06-01"), LendDay);

        var ex = Assert.Throws<DomainException>(() =>
            copy.Lend(bob.Id, DueDate.FromIsoDate("2026-07-01"), LendDay));

        Assert.Contains("not available", ex.Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void Cannot_lend_with_due_date_before_lend_day()
    {
        var copy = CreateCopy();
        var member = Member.Register(MemberName.Create("Alice"));

        Assert.Throws<DomainException>(() =>
            copy.Lend(member.Id, DueDate.FromIsoDate("2026-05-01"), LendDay));
    }

    [Fact]
    public void Return_makes_copy_available_again()
    {
        var copy = CreateCopy();
        var member = Member.Register(MemberName.Create("Alice"));
        copy.Lend(member.Id, DueDate.FromIsoDate("2026-06-01"), LendDay);

        copy.Return(new DateOnly(2026, 5, 20));

        Assert.True(copy.IsAvailable);
        Assert.Null(copy.ActiveLoan);
    }

    [Fact]
    public void Can_lend_again_after_return()
    {
        var copy = CreateCopy();
        var member = Member.Register(MemberName.Create("Alice"));
        copy.Lend(member.Id, DueDate.FromIsoDate("2026-06-01"), LendDay);
        copy.Return(new DateOnly(2026, 5, 20));

        copy.Lend(member.Id, DueDate.FromIsoDate("2026-07-01"), new DateOnly(2026, 5, 21));

        Assert.False(copy.IsAvailable);
    }

    [Fact]
    public void Cannot_return_when_not_on_loan()
    {
        var copy = CreateCopy();
        Assert.Throws<DomainException>(() => copy.Return(LendDay));
    }

    private static BookCopy CreateCopy()
    {
        var catalog = CatalogBook.AddToCatalog(
            Isbn.Create("9780132350884"),
            BookTitle.Create("Clean Code"));
        return BookCopy.AddCopy(catalog.Id);
    }
}
