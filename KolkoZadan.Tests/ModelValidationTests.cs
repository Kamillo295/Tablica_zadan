using KolkoZadan.Domain;
using KolkoZadan.Models;

namespace KolkoZadan.Tests;

public class ModelValidationTests
{
    // poprawne utworzenie u¿ytkownika
    [Fact]
    public void CreateUser_Valid()
    {
        // Arrange
        string name = "Kacper";
        UserRole role = UserRole.ClubMember;

        // Act
        var user = new User(name, role);

        // Assert
        Assert.Equal("Kacper", user.Name);
        Assert.Equal(UserRole.ClubMember, user.Role);
    }

    // same spacje w nazwie powinny rzuciæ b³¹d
    [Fact]
    public void CreateUser_EmptyName_Throws()
    {
        string invalidName = "   ";

        Action act = () => new User(invalidName, UserRole.ClubMember);

        Assert.Throws<ArgumentException>(act);
    }

    // cz³onek ko³a nie mo¿e tworzyæ zadañ
    [Fact]
    public void CreateTask_ByMember_Throws()
    {
        var member = new User("Jan", UserRole.ClubMember);

        Action act = () => new TaskItem(1, "Nowe zadanie", "Opis", "Jan", member);

        Assert.Throws<UnauthorizedAccessException>(act);
    }

    // zadanie bez tytu³u nie powinno siê utworzyæ
    [Fact]
    public void CreateTask_EmptyTitle_Throws()
    {
        var leader = new User("Anna", UserRole.ProjectLeader);

        Action act = () => new TaskItem(1, "", "Opis", "Jan", leader);

        Assert.Throws<ArgumentException>(act);
    }
}