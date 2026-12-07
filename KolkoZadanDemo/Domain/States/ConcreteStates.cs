using TaskStatus = KolkoZadan.Models.TaskStatus;
using KolkoZadan.Models;

namespace KolkoZadan.Domain.States;

public class ToDoState : TaskState
{
    public override TaskStatus Status => TaskStatus.ToDo;

    public override void Start(TaskItem task, User user)
    {
        EnsureAssignedMember(task, user);
        task.SetState(new InProgressState());
    }
}

public class InProgressState : TaskState
{
    public override TaskStatus Status => TaskStatus.InProgress;

    public override void ReportBlock(TaskItem task, User user, string reason)
    {
        EnsureAssignedMember(task, user);

        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Opis blokady nie może być pusty.");

        task.BlockReason = reason;
        task.SetState(new BlockedState());
    }

    public override void SubmitForReview(TaskItem task, User user)
    {
        EnsureAssignedMember(task, user);
        task.SetState(new ReviewState());
    }
}

public class BlockedState : TaskState
{
    public override TaskStatus Status => TaskStatus.Blocked;

    public override void Unblock(TaskItem task, User user)
    {
        EnsureLeader(user);
        task.BlockReason = null;
        task.SetState(new InProgressState());
    }
}

public class ReviewState : TaskState
{
    public override TaskStatus Status => TaskStatus.Review;

    public override void Approve(TaskItem task, User user)
    {
        EnsureLeader(user);
        task.SetState(new DoneState());
    }

    public override void Reject(TaskItem task, User user, string? comment)
    {
        EnsureLeader(user);
        task.ReviewComment = comment;
        task.SetState(new InProgressState());
    }
}

public class DoneState : TaskState
{
    public override TaskStatus Status => TaskStatus.Done;
    // Brak nadpisań — stan końcowy trwale blokuje dalsze zmiany
}