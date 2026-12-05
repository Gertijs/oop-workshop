namespace SonderborgLibrary.Domain.User;

public class Borrower : User
{
    public Borrower(string name, int age, string socialSecurityNumber)
        : base(name, age, socialSecurityNumber)
    {
    }

    public override string RoleName { get { return "Borrower"; } }
}
