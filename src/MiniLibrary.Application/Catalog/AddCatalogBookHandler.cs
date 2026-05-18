using MiniLibrary.Domain.Entities;
using MiniLibrary.Domain.Repositories;
using MiniLibrary.Domain.ValueObjects;

namespace MiniLibrary.Application.Catalog;

public sealed record AddCatalogBookCommand(string Isbn, string Title);

public sealed class AddCatalogBookHandler
{
    private readonly ICatalogBookRepository _books;

    public AddCatalogBookHandler(ICatalogBookRepository books) => _books = books;

    public async Task<CatalogBookId> HandleAsync(AddCatalogBookCommand command, CancellationToken cancellationToken = default)
    {
        var book = CatalogBook.AddToCatalog(
            Isbn.Create(command.Isbn),
            BookTitle.Create(command.Title));
        await _books.SaveAsync(book, cancellationToken);
        return book.Id;
    }
}
