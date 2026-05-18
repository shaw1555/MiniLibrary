using MiniLibrary.Domain.Repositories;
using MiniLibrary.Domain.ValueObjects;

namespace MiniLibrary.Application.Lending;

public sealed record ReturnCopyCommand(string CopyId, DateOnly? ReturnDate = null);

public sealed class ReturnCopyHandler
{
    private readonly IBookCopyRepository _copies;

    public ReturnCopyHandler(IBookCopyRepository copies) => _copies = copies;

    public async Task HandleAsync(ReturnCopyCommand command, CancellationToken cancellationToken = default)
    {
        var copyId = CopyId.Create(command.CopyId);
        var returnDate = command.ReturnDate ?? DateOnly.FromDateTime(DateTime.UtcNow);

        var copy = await _copies.GetByIdAsync(copyId, cancellationToken)
            ?? throw new NotFoundException($"Copy '{copyId}' was not found");

        copy.Return(returnDate);
        await _copies.SaveAsync(copy, cancellationToken);
    }
}
