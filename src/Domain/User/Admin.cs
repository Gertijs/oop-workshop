namespace SonderborgLibrary.Domain.User;

public class Admin : Employee
{
    public Admin(string name, int age, string socialSecurityNumber)
        : base(name, age, socialSecurityNumber)
    {
    }

    public override string RoleName { get { return "Admin"; } }
}
