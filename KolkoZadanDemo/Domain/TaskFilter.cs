using TaskStatus = KolkoZadan.Models.TaskStatus;

namespace KolkoZadan.Domain;

public static class TaskFilter
{
    public static List<TaskItem> ByStatus(IEnumerable<TaskItem> tasks, TaskStatus status) =>
        throw new NotImplementedException();

    public static List<TaskItem> ByAssignee(IEnumerable<TaskItem> tasks, string assignee) =>
        throw new NotImplementedException();
}
