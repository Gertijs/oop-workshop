using SonderborgLibrary.Domain.User;

namespace SonderborgLibrary.Domain.Interfaces;

public interface IRatable
{
    void Rate(Borrower borrower, int score);
}
