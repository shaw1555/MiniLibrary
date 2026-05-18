using MiniLibrary.Application.Catalog;
using MiniLibrary.Application.Copies;
using MiniLibrary.Application.Lending;
using MiniLibrary.Application.Members;
using MiniLibrary.Domain.Errors;
using MiniLibrary.Infrastructure.InMemory;

namespace MiniLibrary.Application.Tests;

public class LendingUseCaseTests
{
    private static readonly DateOnly LendDay = new(2026, 5, 16);

    [Fact]
    public async Task Full_lend_and_return_flow_via_handlers()
    {
        var members = new InMemoryMemberRepository();
        var books = new InMemoryCatalogBookRepository();
        var copies = new InMemoryBookCopyRepository();

        var memberId = await new RegisterMemberHandler(members)
            .HandleAsync(new RegisterMemberCommand("Alice"));

        var catalogId = await new AddCatalogBookHandler(books)
            .HandleAsync(new AddCatalogBookCommand("9780132350884", "Clean Code"));

        var copyId = await new AddBookCopyHandler(books, copies)
            .HandleAsync(new AddBookCopyCommand(catalogId.Value));

        await new LendCopyHandler(copies, members).HandleAsync(
            new LendCopyCommand(copyId.Value, memberId.Value, "2026-06-01", LendDay));

        var loaded = await copies.GetByIdAsync(copyId);
        Assert.False(loaded!.IsAvailable);

        await new ReturnCopyHandler(copies).HandleAsync(
            new ReturnCopyCommand(copyId.Value, new DateOnly(2026, 5, 20)));

        var returned = await copies.GetByIdAsync(copyId);
        Assert.True(returned!.IsAvailable);
    }

    [Fact]
    public async Task Lend_throws_when_copy_already_out()
    {
        var members = new InMemoryMemberRepository();
        var books = new InMemoryCatalogBookRepository();
        var copies = new InMemoryBookCopyRepository();

        var alice = await new RegisterMemberHandler(members).HandleAsync(new RegisterMemberCommand("Alice"));
        var bob = await new RegisterMemberHandler(members).HandleAsync(new RegisterMemberCommand("Bob"));
        var catalogId = await new AddCatalogBookHandler(books)
            .HandleAsync(new AddCatalogBookCommand("9780132350884", "Clean Code"));
        var copyId = await new AddBookCopyHandler(books, copies)
            .HandleAsync(new AddBookCopyCommand(catalogId.Value));

        await new LendCopyHandler(copies, members).HandleAsync(
            new LendCopyCommand(copyId.Value, alice.Value, "2026-06-01", LendDay));

        await Assert.ThrowsAsync<DomainException>(() =>
            new LendCopyHandler(copies, members).HandleAsync(
                new LendCopyCommand(copyId.Value, bob.Value, "2026-07-01", LendDay)));
    }
}
