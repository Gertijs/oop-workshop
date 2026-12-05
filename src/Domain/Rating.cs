using SonderborgLibrary.Domain.User;

namespace SonderborgLibrary.Domain;

public class Rating
{
    public int Score { get; }
    public Borrower Author { get; }

    public Rating(int score, Borrower author)
    {
        if (score < 1 || score > 5) throw new ArgumentException("Score must be 1 to 5.");
        Score = score;
        Author = author;
    }
}
