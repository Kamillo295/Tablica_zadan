namespace KolkoZadan.Models;

public class User
{
    public string Name { get; }
    public UserRole Role { get; }

    public User(string name, UserRole role)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Nazwa użytkownika nie może być pusta.");

        Name = name;
        Role = role;
    }
}