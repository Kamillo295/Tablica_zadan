using TaskStatus = KolkoZadan.Models.TaskStatus;
using KolkoZadan.Models;

namespace KolkoZadan.Domain.States;

public abstract class TaskState
{
    public abstract TaskStatus Status { get; }

    public virtual void Start(TaskItem task, User user) =>
        throw new InvalidOperationException($"Nie można podjąć zadania w statusie {Status}.");

    public virtual void ReportBlock(TaskItem task, User user, string reason) =>
        throw new InvalidOperationException($"Nie można zgłosić blokady w statusie {Status}.");

    public virtual void Unblock(TaskItem task, User user) =>
        throw new InvalidOperationException($"Nie można odblokować zadania w statusie {Status}.");

    public virtual void SubmitForReview(TaskItem task, User user) =>
        throw new InvalidOperationException($"Nie można zgłosić do weryfikacji w statusie {Status}.");

    public virtual void Approve(TaskItem task, User user) =>
        throw new InvalidOperationException($"Nie można zatwierdzić zadania w statusie {Status}.");

    public virtual void Reject(TaskItem task, User user, string? comment) =>
        throw new InvalidOperationException($"Nie można cofnąć do poprawy w statusie {Status}.");

    protected static void EnsureLeader(User user)
    {
        if (user.Role != UserRole.ProjectLeader)
            throw new UnauthorizedAccessException("Ta operacja wymaga roli Lidera Projektu.");
    }

    protected static void EnsureAssignedMember(TaskItem task, User user)
    {
        if (user.Role != UserRole.ClubMember)
            throw new UnauthorizedAccessException("Ta operacja wymaga roli Członka Koła.");

        if (!string.Equals(task.Assignee, user.Name, StringComparison.OrdinalIgnoreCase))
            throw new UnauthorizedAccessException("Możesz modyfikować tylko zadania przypisane do siebie.");
    }
}