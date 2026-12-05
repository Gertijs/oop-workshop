using SonderborgLibrary.Domain.Interfaces;
using SonderborgLibrary.Domain.User;

namespace SonderborgLibrary.Domain.Media;

public abstract class Media : IRatable
{
    private readonly List<Borrower> _borrowedBy = new List<Borrower>();
    private readonly List<Rating> _ratings = new List<Rating>();

    public int Id { get; }
    public string Title { get; set; }

    protected Media(int id, string title)
    {
        Id = id;
        Title = title;
    }

    public void Borrow(Borrower borrower)
    {
        if (!_borrowedBy.Contains(borrower))
        {
            _borrowedBy.Add(borrower);
        }
    }

    public void Rate(Borrower borrower, int score)
    {
        if (!_borrowedBy.Contains(borrower))
        {
            throw new InvalidOperationException("Borrow before rating.");
        }
        _ratings.Add(new Rating(score, borrower));
    }

    public double GetAverageRating()
    {
        if (_ratings.Count == 0) return 0.0;

        double sum = 0;
        foreach (Rating r in _ratings)
        {
            sum += r.Score;
        }
        return sum / _ratings.Count;
    }
    public virtual string GetDetails()
    {
        return "ID: " + Id + " | Title: " + Title + " | Avg Rating: " + GetAverageRating().ToString("0.0") + " | Borrowed: " + _borrowedBy.Count;
    }
}