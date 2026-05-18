using Microsoft.AspNetCore.Mvc;
using MiniLibrary.Api.Contracts;
using MiniLibrary.Application;
using MiniLibrary.Application.Members;
using MiniLibrary.Application.Queries;
using MiniLibrary.Domain.Errors;

namespace MiniLibrary.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class MembersController : ControllerBase
{
    private readonly ILibraryQueries _queries;
    private readonly RegisterMemberHandler _register;

    public MembersController(ILibraryQueries queries, RegisterMemberHandler register)
    {
        _queries = queries;
        _register = register;
    }

    [HttpGet]
    public async Task<IActionResult> List(CancellationToken cancellationToken) =>
        Ok(await _queries.ListMembersAsync(cancellationToken));

    [HttpPost]
    public async Task<IActionResult> Register(RegisterMemberRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var id = await _register.HandleAsync(new RegisterMemberCommand(request.Name), cancellationToken);
            return CreatedAtAction(nameof(List), new { id = id.Value }, new { id = id.Value });
        }
        catch (DomainException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }
}
