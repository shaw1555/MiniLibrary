namespace MiniLibrary.Infrastructure.Sql.Persistence;

public sealed class BookCopyRecord
{
    public string Id { get; set; } = "";
    public string CatalogBookId { get; set; } = "";
    public CatalogBookRecord CatalogBook { get; set; } = null!;
    public ICollection<LoanRecord> Loans { get; set; } = new List<LoanRecord>();
}
