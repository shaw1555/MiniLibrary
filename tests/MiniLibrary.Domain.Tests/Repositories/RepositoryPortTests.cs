using MiniLibrary.Domain.Entities;
using MiniLibrary.Domain.ValueObjects;
using MiniLibrary.Infrastructure.InMemory;

namespace MiniLibrary.Domain.Tests.Repositories;

public class RepositoryPortTests
{
    private static readonly DateOnly LendDay = new(2026, 5, 16);

    [Fact]
    public async Task BookCopy_repository_round_trips_lend_state()
    {
        var catalog = CatalogBook.AddToCatalog(
            Isbn.Create("9780132350884"),
            BookTitle.Create("Clean Code"));
        var catalogRepo = new InMemoryCatalogBookRepository();
        await catalogRepo.SaveAsync(catalog);

        var copy = BookCopy.AddCopy(catalog.Id);
        var member = Member.Register(MemberName.Create("Alice"));
        var copyRepo = new InMemoryBookCopyRepository();
        var memberRepo = new InMemoryMemberRepository();
        await memberRepo.SaveAsync(member);
        await copyRepo.SaveAsync(copy);

        var loaded = await copyRepo.GetByIdAsync(copy.Id);
        loaded!.Lend(member.Id, DueDate.FromIsoDate("2026-06-01"), LendDay);
        await copyRepo.SaveAsync(loaded);

        var reloaded = await copyRepo.GetByIdAsync(copy.Id);
        Assert.NotNull(reloaded);
        Assert.False(reloaded.IsAvailable);
        Assert.Equal(member.Id, reloaded.ActiveLoan!.MemberId);
    }

    [Fact]
    public async Task BookCopy_repository_persists_return()
    {
        var catalog = CatalogBook.AddToCatalog(
            Isbn.Create("9780132350884"),
            BookTitle.Create("Clean Code"));
        var copy = BookCopy.AddCopy(catalog.Id);
        var member = Member.Register(MemberName.Create("Alice"));
        var repo = new InMemoryBookCopyRepository();

        copy.Lend(member.Id, DueDate.FromIsoDate("2026-06-01"), LendDay);
        await repo.SaveAsync(copy);

        var loaded = await repo.GetByIdAsync(copy.Id);
        loaded!.Return(new DateOnly(2026, 5, 20));
        await repo.SaveAsync(loaded);

        var reloaded = await repo.GetByIdAsync(copy.Id);
        Assert.True(reloaded!.IsAvailable);
        Assert.Null(reloaded.ActiveLoan);
    }
}
