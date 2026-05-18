namespace MiniLibrary.Application.Queries;

/// <summary>Read-side queries for UI and API (CQRS-style).</summary>
public interface ILibraryQueries
{
    Task<IReadOnlyList<MemberDto>> ListMembersAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<CatalogBookDto>> ListCatalogBooksAsync(CancellationToken cancellationToken = default);

    Task<IReadOnlyList<BookCopyDto>> ListCopiesAsync(CancellationToken cancellationToken = default);

    Task<BookCopyDto?> GetCopyAsync(string copyId, CancellationToken cancellationToken = default);
}
