using MiniLibrary.Domain.ValueObjects;

namespace MiniLibrary.Domain.Entities;

/// <summary>
/// A title in the catalog (ISBN + title). Not a physical object.
/// Entity: identified by <see cref="Id"/>; catalog entry is stable after creation.
/// </summary>
public sealed class CatalogBook
{
    public CatalogBookId Id { get; }
    public Isbn Isbn { get; }
    public BookTitle Title { get; }

    private CatalogBook(CatalogBookId id, Isbn isbn, BookTitle title)
    {
        Id = id;
        Isbn = isbn;
        Title = title;
    }

    public static CatalogBook AddToCatalog(Isbn isbn, BookTitle title) =>
        new(CatalogBookId.Generate(), isbn, title);

    public static CatalogBook Restore(CatalogBookId id, Isbn isbn, BookTitle title) =>
        new(id, isbn, title);
}
