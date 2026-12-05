namespace SonderborgLibrary.Domain.User;

public abstract class User
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string SocialSecurityNumber { get; }

    protected User(string name, int age, string socialSecurityNumber)
    {
        Name = name;
        Age = age;
        SocialSecurityNumber = socialSecurityNumber;
    }

    public abstract string RoleName { get; }

    public virtual string GetSummary()
    {
        return "[" + RoleName + "] " + Name + " (" + Age + ", " + SocialSecurityNumber + ")";
    }
}
