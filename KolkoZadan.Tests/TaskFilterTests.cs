using KolkoZadan.Domain;
using KolkoZadan.Models;
using TaskStatus = KolkoZadan.Models.TaskStatus;

namespace KolkoZadan.Tests;

// US-10: filtrowanie zadań po statusie i wykonawcy
public class TaskFilterTests
{
    private readonly User _leader = new("Anna", UserRole.ProjectLeader);
    private readonly User _jan = new("Jan", UserRole.ClubMember);
    private readonly User _piotr = new("Piotr", UserRole.ClubMember);

    // zadania 1 i 3 są w ToDo, zadanie 2 jest w InProgress
    private List<TaskItem> CreateTasks()
    {
        var first = new TaskItem(1, "Polutować czujniki", "Opis", _jan.Name, _leader);
        var second = new TaskItem(2, "Zaprojektować płytkę", "Opis", _piotr.Name, _leader);
        var third = new TaskItem(3, "Napisać sterownik", "Opis", _jan.Name, _leader);
        second.Start(_piotr);

        return new List<TaskItem> { first, second, third };
    }

    // zwracane są tylko zadania o wybranym statusie, w niezmienionej kolejności
    [Fact]
    public void ByStatus_ReturnsOnlyMatchingTasks()
    {
        // Arrange
        var tasks = CreateTasks();

        // Act
        var result = TaskFilter.ByStatus(tasks, TaskStatus.ToDo);

        // Assert
        Assert.Equal(new[] { 1, 3 }, result.Select(t => t.Id));
    }

    // brak pasujących zadań to pusta lista, a nie błąd
    [Fact]
    public void ByStatus_NoMatches_ReturnsEmpty()
    {
        // Arrange
        var tasks = CreateTasks();

        // Act
        var result = TaskFilter.ByStatus(tasks, TaskStatus.Done);

        // Assert
        Assert.Empty(result);
    }

    // filtrowanie pustej tablicy zadań
    [Fact]
    public void ByStatus_EmptyList_ReturnsEmpty()
    {
        // Arrange
        var tasks = new List<TaskItem>();

        // Act
        var result = TaskFilter.ByStatus(tasks, TaskStatus.ToDo);

        // Assert
        Assert.Empty(result);
    }

    // zwracane są tylko zadania wybranego wykonawcy
    [Fact]
    public void ByAssignee_ReturnsOnlyMatchingTasks()
    {
        // Arrange
        var tasks = CreateTasks();

        // Act
        var result = TaskFilter.ByAssignee(tasks, "Jan");

        // Assert
        Assert.Equal(new[] { 1, 3 }, result.Select(t => t.Id));
    }

    // wielkość liter w nazwie wykonawcy nie ma znaczenia
    [Fact]
    public void ByAssignee_IgnoresCase()
    {
        // Arrange
        var tasks = CreateTasks();

        // Act
        var result = TaskFilter.ByAssignee(tasks, "pIOTR");

        // Assert
        var task = Assert.Single(result);
        Assert.Equal(2, task.Id);
    }

    // nieznany wykonawca to pusta lista, a nie błąd
    [Fact]
    public void ByAssignee_UnknownName_ReturnsEmpty()
    {
        // Arrange
        var tasks = CreateTasks();

        // Act
        var result = TaskFilter.ByAssignee(tasks, "Kacper");

        // Assert
        Assert.Empty(result);
    }

    // pusta nazwa wykonawcy powinna rzucić błąd
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void ByAssignee_EmptyName_Throws(string assignee)
    {
        // Arrange
        var tasks = CreateTasks();

        // Act
        Action act = () => TaskFilter.ByAssignee(tasks, assignee);

        // Assert
        Assert.Throws<ArgumentException>(act);
    }

    // oba filtry można połączyć
    [Fact]
    public void ByStatusAndByAssignee_CanBeCombined()
    {
        // Arrange
        var tasks = CreateTasks();
        tasks[0].Start(_jan);

        // Act
        var inProgress = TaskFilter.ByStatus(tasks, TaskStatus.InProgress);
        var result = TaskFilter.ByAssignee(inProgress, "Jan");

        // Assert
        var task = Assert.Single(result);
        Assert.Equal(1, task.Id);
    }
}
