using Microsoft.EntityFrameworkCore;
using MiniLibrary.Infrastructure.Sql.Persistence;

namespace MiniLibrary.Infrastructure.Sql;

public sealed class MiniLibraryDbContext : DbContext
{
    public MiniLibraryDbContext(DbContextOptions<MiniLibraryDbContext> options) : base(options) { }

    public DbSet<MemberRecord> Members => Set<MemberRecord>();
    public DbSet<CatalogBookRecord> CatalogBooks => Set<CatalogBookRecord>();
    public DbSet<BookCopyRecord> BookCopies => Set<BookCopyRecord>();
    public DbSet<LoanRecord> Loans => Set<LoanRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<MemberRecord>(e =>
        {
            e.ToTable("members");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasMaxLength(36);
            e.Property(x => x.Name).HasMaxLength(200).IsRequired();
        });

        modelBuilder.Entity<CatalogBookRecord>(e =>
        {
            e.ToTable("catalog_books");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasMaxLength(36);
            e.Property(x => x.Isbn).HasMaxLength(13).IsRequired();
            e.Property(x => x.Title).HasMaxLength(500).IsRequired();
            e.HasIndex(x => x.Isbn).IsUnique();
        });

        modelBuilder.Entity<BookCopyRecord>(e =>
        {
            e.ToTable("book_copies");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasMaxLength(36);
            e.HasOne(x => x.CatalogBook)
                .WithMany(x => x.Copies)
                .HasForeignKey(x => x.CatalogBookId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<LoanRecord>(e =>
        {
            e.ToTable("loans");
            e.HasKey(x => x.Id);
            e.Property(x => x.Id).HasMaxLength(36);
            e.HasOne(x => x.Copy)
                .WithMany(x => x.Loans)
                .HasForeignKey(x => x.CopyId)
                .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.Member)
                .WithMany()
                .HasForeignKey(x => x.MemberId)
                .OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.CopyId, x.ReturnedOn });
        });
    }
}
