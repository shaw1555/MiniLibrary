namespace MiniLibrary.Infrastructure.Sql.Persistence;

public sealed class CatalogBookRecord
{
    public string Id { get; set; } = "";
    public string Isbn { get; set; } = "";
    public string Title { get; set; } = "";
    public ICollection<BookCopyRecord> Copies { get; set; } = new List<BookCopyRecord>();
}
