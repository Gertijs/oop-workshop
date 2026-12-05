namespace SonderborgLibrary.Domain.User;

public class Employee : User
{
    public Employee(string name, int age, string socialSecurityNumber)
        : base(name, age, socialSecurityNumber)
    {
    }

    public override string RoleName { get { return "Employee"; } }
}
