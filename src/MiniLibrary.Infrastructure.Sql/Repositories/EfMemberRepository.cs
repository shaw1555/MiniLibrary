using Microsoft.EntityFrameworkCore;
using MiniLibrary.Domain.Entities;
using MiniLibrary.Domain.Repositories;
using MiniLibrary.Domain.ValueObjects;
using MiniLibrary.Infrastructure.Sql.Persistence;

namespace MiniLibrary.Infrastructure.Sql.Repositories;

public sealed class EfMemberRepository : IMemberRepository
{
    private readonly MiniLibraryDbContext _db;

    public EfMemberRepository(MiniLibraryDbContext db) => _db = db;

    public async Task<Member?> GetByIdAsync(MemberId id, CancellationToken cancellationToken = default)
    {
        var row = await _db.Members.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id.Value, cancellationToken);
        return row is null ? null : Member.Restore(MemberId.Create(row.Id), MemberName.Create(row.Name));
    }

    public async Task SaveAsync(Member member, CancellationToken cancellationToken = default)
    {
        var existing = await _db.Members.FindAsync([member.Id.Value], cancellationToken);
        if (existing is null)
        {
            _db.Members.Add(new MemberRecord { Id = member.Id.Value, Name = member.Name.ToString() });
        }
        else
        {
            existing.Name = member.Name.ToString();
        }

        await _db.SaveChangesAsync(cancellationToken);
    }
}
