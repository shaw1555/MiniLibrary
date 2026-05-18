using MiniLibrary.Domain.Entities;
using MiniLibrary.Domain.ValueObjects;

namespace MiniLibrary.Domain.Tests.Entities;

public class EntityTests
{
    [Fact]
    public void Member_keeps_same_id_when_renamed()
    {
        var member = Member.Register(MemberName.Create("Alice"));
        var originalId = member.Id;

        member.Rename(MemberName.Create("Alice Smith"));

        Assert.Equal(originalId, member.Id);
        Assert.Equal("Alice Smith", member.Name.ToString());
    }

    [Fact]
    public void CatalogBook_has_stable_identity_and_catalog_data()
    {
        var isbn = Isbn.Create("9780132350884");
        var title = BookTitle.Create("Clean Code");
        var book = CatalogBook.AddToCatalog(isbn, title);

        Assert.NotEqual(default, book.Id);
        Assert.Equal(isbn, book.Isbn);
        Assert.Equal(title, book.Title);
    }

    [Fact]
    public void BookCopy_links_to_catalog_book()
    {
        var catalog = CatalogBook.AddToCatalog(
            Isbn.Create("9780132350884"),
            BookTitle.Create("Clean Code"));

        var copy = BookCopy.AddCopy(catalog.Id);

        Assert.NotEqual(default, copy.Id);
        Assert.Equal(catalog.Id, copy.CatalogBookId);
    }

    [Fact]
    public void Two_members_with_different_ids_are_not_equal_by_identity()
    {
        var a = Member.Register(MemberName.Create("Alice"));
        var b = Member.Register(MemberName.Create("Bob"));
        Assert.NotEqual(a.Id, b.Id);
    }
}
