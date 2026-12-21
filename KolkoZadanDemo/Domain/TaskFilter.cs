using TaskStatus = KolkoZadan.Models.TaskStatus;

namespace KolkoZadan.Domain;

public static class TaskFilter
{
    public static List<TaskItem> ByStatus(IEnumerable<TaskItem> tasks, TaskStatus status)
    {
        var result = new List<TaskItem>();

        foreach (var task in tasks)
        {
            if (task.Status == status)
                result.Add(task);
        }

        return result;
    }

    public static List<TaskItem> ByAssignee(IEnumerable<TaskItem> tasks, string assignee)
    {
        if (string.IsNullOrWhiteSpace(assignee))
            throw new ArgumentException("Nazwa wykonawcy nie może być pusta.");

        var result = new List<TaskItem>();

        foreach (var task in tasks)
        {
            if (string.Equals(task.Assignee, assignee, StringComparison.OrdinalIgnoreCase))
                result.Add(task);
        }

        return result;
    }
}
