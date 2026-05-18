namespace MiniLibrary.Infrastructure.Sql.Persistence;

public sealed class LoanRecord
{
    public string Id { get; set; } = "";
    public string CopyId { get; set; } = "";
    public string MemberId { get; set; } = "";
    public DateOnly DueDate { get; set; }
    public DateOnly LentOn { get; set; }
    public DateOnly? ReturnedOn { get; set; }
    public BookCopyRecord Copy { get; set; } = null!;
    public MemberRecord Member { get; set; } = null!;
}
