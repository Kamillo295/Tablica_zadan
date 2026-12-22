using TaskStatus = KolkoZadan.Models.TaskStatus;

namespace KolkoZadan.Domain;

/// <summary>
/// Udostępnia statyczne metody filtrowania kolekcji zadań według statusu oraz przypisanego wykonawcy.
/// </summary>
public static class TaskFilter
{
    /// <summary>
    /// Filtruje przekazaną kolekcję zadań, zwracając wyłącznie zadania o wskazanym statusie z zachowaniem pierwotnej kolejności.
    /// </summary>
    /// <param name="tasks">Kolekcja zadań do przefiltrowania.</param>
    /// <param name="status">Docelowy status, według którego filtrowane są zadania.</param>
    /// <returns>Lista zadań posiadających status równy <paramref name="status"/> (pusta lista w przypadku braku dopasowań).</returns>
    public static List<TaskItem> ByStatus(IEnumerable<TaskItem> tasks, TaskStatus status) =>
        tasks.Where(task => task.Status == status).ToList();

    /// <summary>
    /// Filtruje przekazaną kolekcję zadań, zwracając wyłącznie zadania przypisane do wskazanego wykonawcy (bez rozróżniania wielkości liter).
    /// </summary>
    /// <param name="tasks">Kolekcja zadań do przefiltrowania.</param>
    /// <param name="assignee">Niepusta nazwa przypisanego wykonawcy.</param>
    /// <returns>Lista zadań przypisanych do <paramref name="assignee"/> (pusta lista w przypadku braku dopasowań).</returns>
    /// <exception cref="ArgumentException">Rzucany, gdy <paramref name="assignee"/> jest pusty lub zawiera wyłącznie białe znaki.</exception>
    public static List<TaskItem> ByAssignee(IEnumerable<TaskItem> tasks, string assignee)
    {
        if (string.IsNullOrWhiteSpace(assignee))
            throw new ArgumentException("Nazwa wykonawcy nie może być pusta.");

        return tasks.Where(task => IsAssignedTo(task, assignee)).ToList();
    }

    private static bool IsAssignedTo(TaskItem task, string assignee) =>
        string.Equals(task.Assignee, assignee, StringComparison.OrdinalIgnoreCase);
}
