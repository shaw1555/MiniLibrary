namespace MiniLibrary.Api.Contracts;

public sealed record RegisterMemberRequest(string Name);

public sealed record AddCatalogBookRequest(string Isbn, string Title);

public sealed record AddBookCopyRequest(string CatalogBookId);

public sealed record LendCopyRequest(string MemberId, string DueDate);

public sealed record ReturnCopyRequest;
