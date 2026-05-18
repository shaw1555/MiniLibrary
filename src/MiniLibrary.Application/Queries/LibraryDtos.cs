namespace MiniLibrary.Application.Queries;

public sealed record MemberDto(string Id, string Name);

public sealed record CatalogBookDto(string Id, string Isbn, string Title);

public sealed record BookCopyDto(
    string Id,
    string CatalogBookId,
    string CatalogTitle,
    bool IsAvailable,
    string? MemberId,
    string? MemberName,
    string? DueDate,
    DateOnly? LentOn);
