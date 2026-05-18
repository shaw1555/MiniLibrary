using MiniLibrary.Domain.Entities;
using MiniLibrary.Domain.Repositories;
using MiniLibrary.Domain.ValueObjects;

namespace MiniLibrary.Application.Members;

public sealed record RegisterMemberCommand(string Name);

public sealed class RegisterMemberHandler
{
    private readonly IMemberRepository _members;

    public RegisterMemberHandler(IMemberRepository members) => _members = members;

    public async Task<MemberId> HandleAsync(RegisterMemberCommand command, CancellationToken cancellationToken = default)
    {
        var member = Member.Register(MemberName.Create(command.Name));
        await _members.SaveAsync(member, cancellationToken);
        return member.Id;
    }
}
