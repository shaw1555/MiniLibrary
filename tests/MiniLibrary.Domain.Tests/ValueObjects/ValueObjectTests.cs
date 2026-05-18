using MiniLibrary.Domain.Errors;
using MiniLibrary.Domain.ValueObjects;

namespace MiniLibrary.Domain.Tests.ValueObjects;

public class ValueObjectTests
{
    [Fact]
    public void MemberId_equals_by_value()
    {
        var a = MemberId.Create("member-1");
        var b = MemberId.Create("member-1");
        var c = MemberId.Create("member-2");
        Assert.Equal(a, b);
        Assert.NotEqual(a, c);
    }

    [Fact]
    public void MemberId_rejects_empty()
    {
        Assert.Throws<DomainException>(() => MemberId.Create("  "));
    }

    [Fact]
    public void Isbn_accepts_valid_isbn13()
    {
        const string valid = "9780132350884";
        var isbn = Isbn.Create(valid);
        Assert.Equal(valid, isbn.ToString());
        Assert.Equal("978-0-13-235088-4", isbn.Formatted());
    }

    [Fact]
    public void Isbn_accepts_hyphens()
    {
        var a = Isbn.Create("978-0-13-235088-4");
        var b = Isbn.Create("9780132350884");
        Assert.Equal(a, b);
    }

    [Fact]
    public void Isbn_rejects_invalid()
    {
        Assert.Throws<DomainException>(() => Isbn.Create("123"));
        Assert.Throws<DomainException>(() => Isbn.Create("9780132350885"));
    }

    [Fact]
    public void DueDate_parses_and_compares()
    {
        var earlier = DueDate.FromIsoDate("2026-05-01");
        var later = DueDate.FromIsoDate("2026-06-01");
        Assert.Equal("2026-05-01", earlier.ToString());
        Assert.True(earlier.IsBefore(later));
        Assert.True(later.IsAfter(earlier));
    }

    [Fact]
    public void DueDate_rejects_invalid_calendar_day()
    {
        Assert.Throws<DomainException>(() => DueDate.FromIsoDate("2026-02-30"));
    }

    [Fact]
    public void BookTitle_trims_and_rejects_empty()
    {
        Assert.Equal("Clean Code", BookTitle.Create("  Clean Code  ").ToString());
        Assert.Throws<DomainException>(() => BookTitle.Create(""));
    }

    [Fact]
    public void CopyId_generate_produces_unique_values()
    {
        Assert.NotEqual(CopyId.Generate(), CopyId.Generate());
    }
}
