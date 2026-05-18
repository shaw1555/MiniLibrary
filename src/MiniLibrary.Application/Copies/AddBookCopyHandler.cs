using MiniLibrary.Domain.Entities;
using MiniLibrary.Domain.Repositories;
using MiniLibrary.Domain.ValueObjects;

namespace MiniLibrary.Application.Copies;

public sealed record AddBookCopyCommand(string CatalogBookId);

public sealed class AddBookCopyHandler
{
    private readonly ICatalogBookRepository _books;
    private readonly IBookCopyRepository _copies;

    public AddBookCopyHandler(ICatalogBookRepository books, IBookCopyRepository copies)
    {
        _books = books;
        _copies = copies;
    }

    public async Task<CopyId> HandleAsync(AddBookCopyCommand command, CancellationToken cancellationToken = default)
    {
        var catalogBookId = CatalogBookId.Create(command.CatalogBookId);
        var catalog = await _books.GetByIdAsync(catalogBookId, cancellationToken)
            ?? throw new NotFoundException($"Catalog book '{catalogBookId}' was not found");

        var copy = BookCopy.AddCopy(catalog.Id);
        await _copies.SaveAsync(copy, cancellationToken);
        return copy.Id;
    }
}
