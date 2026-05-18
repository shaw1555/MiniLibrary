using MiniLibrary.Domain.ValueObjects;

namespace MiniLibrary.Domain.Entities;

/// <summary>
/// A person registered with the library.
/// Entity: same <see cref="Id"/> even when <see cref="Name"/> changes.
/// </summary>
public sealed class Member
{
    public MemberId Id { get; }
    public MemberName Name { get; private set; }

    private Member(MemberId id, MemberName name)
    {
        Id = id;
        Name = name;
    }

    public static Member Register(MemberName name) =>
        new(MemberId.Generate(), name);

    /// <summary>Reconstitute from persistence (used by repositories later).</summary>
    public static Member Restore(MemberId id, MemberName name) =>
        new(id, name);

    public void Rename(MemberName newName) => Name = newName;
}
