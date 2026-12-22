namespace KolkoZadan.Models;

/// <summary>
/// Reprezentuje użytkownika systemu wraz z przypisaną mu rolą.
/// </summary>
public class User
{
    /// <summary>
    /// Pobiera nazwę (identyfikator) użytkownika.
    /// </summary>
    public string Name { get; }

    /// <summary>
    /// Pobiera rolę użytkownika określającą jego uprawnienia w systemie.
    /// </summary>
    public UserRole Role { get; }

    /// <summary>
    /// Inicjalizuje nową instancję klasy <see cref="User"/>.
    /// </summary>
    /// <param name="name">Niepusta nazwa użytkownika.</param>
    /// <param name="role">Rola użytkownika w projekcie.</param>
    /// <exception cref="ArgumentException">Rzucany, gdy <paramref name="name"/> jest pusty lub zawiera wyłącznie białe znaki.</exception>
    public User(string name, UserRole role)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Nazwa użytkownika nie może być pusta.");

        Name = name;
        Role = role;
    }
}