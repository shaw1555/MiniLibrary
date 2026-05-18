using MiniLibrary.Domain.Entities;
using MiniLibrary.Domain.ValueObjects;

namespace MiniLibrary.Domain.Repositories;

/// <summary>
/// Port: load and persist <see cref="Member"/> aggregates.
/// Implementation lives in infrastructure (database, in-memory, etc.).
/// </summary>
public interface IMemberRepository
{
    Task<Member?> GetByIdAsync(MemberId id, CancellationToken cancellationToken = default);

    Task SaveAsync(Member member, CancellationToken cancellationToken = default);
}
