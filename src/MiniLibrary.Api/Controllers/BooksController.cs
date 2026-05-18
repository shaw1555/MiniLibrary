using Microsoft.AspNetCore.Mvc;
using MiniLibrary.Api.Contracts;
using MiniLibrary.Application.Catalog;
using MiniLibrary.Application.Queries;
using MiniLibrary.Domain.Errors;

namespace MiniLibrary.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class BooksController : ControllerBase
{
    private readonly ILibraryQueries _queries;
    private readonly AddCatalogBookHandler _addBook;

    public BooksController(ILibraryQueries queries, AddCatalogBookHandler addBook)
    {
        _queries = queries;
        _addBook = addBook;
    }

    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken) =>
        Ok(await _queries.ListCatalogBooksAsync(cancellationToken));

    [HttpPost]
    public async Task<IActionResult> Add(AddCatalogBookRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var id = await _addBook.HandleAsync(
                new AddCatalogBookCommand(request.Isbn, request.Title),
                cancellationToken);
            return CreatedAtAction(nameof(List), new { id = id.Value }, new { id = id.Value });
        }
        catch (DomainException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
