using TaskStatus = KolkoZadan.Models.TaskStatus;
using KolkoZadan.Domain.States;
using KolkoZadan.Models;

namespace KolkoZadan.Domain;

public class TaskItem
{
    public int Id { get; }
    public string Title { get; }
    public string Description { get; }
    public string Assignee { get; }
    public string? BlockReason { get; internal set; }
    public string? ReviewComment { get; internal set; }

    private TaskState _state;
    public TaskStatus Status => _state.Status;

    public TaskItem(int id, string title, string description, string assignee, User createdBy)
    {
        if (createdBy.Role != UserRole.ProjectLeader)
            throw new UnauthorizedAccessException("Tylko Lider Projektu może tworzyć zadania.");

        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Tytuł zadania nie może być pusty.");

        if (string.IsNullOrWhiteSpace(assignee))
            throw new ArgumentException("Wykonawca musi zostać przypisany.");

        Id = id;
        Title = title;
        Description = description;
        Assignee = assignee;
        _state = new ToDoState();
    }

    internal void SetState(TaskState newState)
    {
        _state = newState;
    }

    // Delegacja operacji do aktualnego stanu
    public void Start(User user) => _state.Start(this, user);
    public void ReportBlock(User user, string reason) => _state.ReportBlock(this, user, reason);
    public void Unblock(User user) => _state.Unblock(this, user);
    public void SubmitForReview(User user) => _state.SubmitForReview(this, user);
    public void Approve(User user) => _state.Approve(this, user);
    public void Reject(User user, string? comment = null) => _state.Reject(this, user, comment);
}