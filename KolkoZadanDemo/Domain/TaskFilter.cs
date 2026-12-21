using TaskStatus = KolkoZadan.Models.TaskStatus;

namespace KolkoZadan.Domain;

public static class TaskFilter
{
    public static List<TaskItem> ByStatus(IEnumerable<TaskItem> tasks, TaskStatus status) =>
        tasks.Where(task => task.Status == status).ToList();

    public static List<TaskItem> ByAssignee(IEnumerable<TaskItem> tasks, string assignee)
    {
        if (string.IsNullOrWhiteSpace(assignee))
            throw new ArgumentException("Nazwa wykonawcy nie może być pusta.");

        return tasks.Where(task => IsAssignedTo(task, assignee)).ToList();
    }

    private static bool IsAssignedTo(TaskItem task, string assignee) =>
        string.Equals(task.Assignee, assignee, StringComparison.OrdinalIgnoreCase);
}
