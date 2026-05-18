using Microsoft.AspNetCore.Mvc;
using MiniLibrary.Api.Contracts;
using MiniLibrary.Application;
using MiniLibrary.Application.Copies;
using MiniLibrary.Application.Lending;
using MiniLibrary.Application.Queries;
using MiniLibrary.Domain.Errors;

namespace MiniLibrary.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CopiesController : ControllerBase
{
    private readonly ILibraryQueries _queries;
    private readonly AddBookCopyHandler _addCopy;
    private readonly LendCopyHandler _lend;
    private readonly ReturnCopyHandler _return;

    public CopiesController(
        ILibraryQueries queries,
        AddBookCopyHandler addCopy,
        LendCopyHandler lend,
        ReturnCopyHandler @return)
    {
        _queries = queries;
        _addCopy = addCopy;
        _lend = lend;
        _return = @return;
    }

    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken) =>
        Ok(await _queries.ListCopiesAsync(cancellationToken));

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(string id, CancellationToken cancellationToken)
    {
        var copy = await _queries.GetCopyAsync(id, cancellationToken);
        return copy is null ? NotFound() : Ok(copy);
    }

    [HttpPost]
    public async Task<IActionResult> Add(AddBookCopyRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var id = await _addCopy.HandleAsync(
                new AddBookCopyCommand(request.CatalogBookId),
                cancellationToken);
            return CreatedAtAction(nameof(Get), new { id = id.Value }, new { id = id.Value });
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
    }

    [HttpPost("{id}/lend")]
    public async Task<IActionResult> Lend(string id, LendCopyRequest request, CancellationToken cancellationToken)
    {
        try
        {
            await _lend.HandleAsync(
                new LendCopyCommand(id, request.MemberId, request.DueDate),
                cancellationToken);
            return Ok(new { message = "Copy lent." });
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (DomainException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("{id}/return")]
    public async Task<IActionResult> Return(string id, CancellationToken cancellationToken)
    {
        try
        {
            await _return.HandleAsync(new ReturnCopyCommand(id), cancellationToken);
            return Ok(new { message = "Copy returned." });
        }
        catch (NotFoundException ex)
        {
            return NotFound(new { error = ex.Message });
        }
        catch (DomainException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
