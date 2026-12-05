using SonderborgLibrary.Domain;
using SonderborgLibrary.Domain.Media;
using SonderborgLibrary.Domain.User;
using Xunit;

namespace SonderborgLibrary.Tests;

public class DomainTests
{
    private class TestMedia : Media
    {
        public TestMedia(int id, string title) : base(id, title) { }
    }

    [Fact]
    public void Rating_ValidScore_Works()
    {
        var user = new Borrower("Janis", 20, "1234-5678");
        var rating = new Rating(5, user);

        Assert.Equal(5, rating.Score);
        Assert.Equal(user, rating.Author);
    }

    [Fact]
    public void Rating_InvalidScore_Throws()
    {
        var user = new Borrower("Janis", 20, "1234-5678");

        Assert.Throws<ArgumentException>(() => new Rating(0, user));
        Assert.Throws<ArgumentException>(() => new Rating(6, user));
    }

    [Fact]
    public void Media_RateBeforeBorrow_Throws()
    {
        var media = new TestMedia(1, "Book");
        var user = new Borrower("Janis", 20, "1234-5678");

        Assert.Throws<InvalidOperationException>(() => media.Rate(user, 4));
    }

    [Fact]
    public void Media_BorrowAndRate_CalculatesAverage()
    {
        var media = new TestMedia(1, "Book");
        var u1 = new Borrower("A", 20, "1111");
        var u2 = new Borrower("B", 21, "2222");

        media.Borrow(u1);
        media.Borrow(u2);
        media.Rate(u1, 4);
        media.Rate(u2, 5);

        Assert.Equal(4.5, media.GetAverageRating());
    }

    [Fact]
    public void Media_NoRatings_ReturnsZero()
    {
        var media = new TestMedia(1, "Book");

        Assert.Equal(0.0, media.GetAverageRating());
    }

    [Fact]
    public void Library_AddGetAndRemoveMedia_Works()
    {
        var library = new Library();
        var media = new TestMedia(1, "Game");

        library.AddMedia(media);
        Assert.Equal(media, library.GetMediaById(1));

        library.RemoveMedia(1);
        Assert.Empty(library.GetAllMedia());
    }

    [Fact]
    public void Library_RemoveMissingUser_Throws()
    {
        var library = new Library();

        Assert.Throws<KeyNotFoundException>(() => library.RemoveUser("9999"));
    }
}
