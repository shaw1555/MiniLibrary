using MiniLibrary.Domain.Repositories;
using MiniLibrary.Domain.ValueObjects;

namespace MiniLibrary.Application.Lending;

public sealed record LendCopyCommand(
    string CopyId,
    string MemberId,
    string DueDateIso,
    DateOnly? LendDate = null);

public sealed class LendCopyHandler
{
    private readonly IBookCopyRepository _copies;
    private readonly IMemberRepository _members;

    public LendCopyHandler(IBookCopyRepository copies, IMemberRepository members)
    {
        _copies = copies;
        _members = members;
    }

    public async Task HandleAsync(LendCopyCommand command, CancellationToken cancellationToken = default)
    {
        var copyId = CopyId.Create(command.CopyId);
        var memberId = MemberId.Create(command.MemberId);
        var dueDate = DueDate.FromIsoDate(command.DueDateIso);
        var lendDate = command.LendDate ?? DateOnly.FromDateTime(DateTime.UtcNow);

        _ = await _members.GetByIdAsync(memberId, cancellationToken)
            ?? throw new NotFoundException($"Member '{memberId}' was not found");

        var copy = await _copies.GetByIdAsync(copyId, cancellationToken)
            ?? throw new NotFoundException($"Copy '{copyId}' was not found");

        copy.Lend(memberId, dueDate, lendDate);
        await _copies.SaveAsync(copy, cancellationToken);
    }
}
