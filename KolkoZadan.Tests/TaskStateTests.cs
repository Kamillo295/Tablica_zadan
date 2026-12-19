using KolkoZadan.Domain;
using KolkoZadan.Models;
using TaskStatus = KolkoZadan.Models.TaskStatus;

namespace KolkoZadan.Tests;

public class TaskStateTests
{
    private readonly User _leader = new("Anna", UserRole.ProjectLeader);
    private readonly User _member = new("Jan", UserRole.ClubMember);
    private readonly User _otherMember = new("Piotr", UserRole.ClubMember);

    // podjêcie zadania przez przypisan¹ osobê
    [Fact]
    public void StartTask_ChangesToInProgress()
    {
        // Arrange
        var task = new TaskItem(1, "Polutowaæ czujniki", "Opis", _member.Name, _leader);

        // Act
        task.Start(_member);

        // Assert
        Assert.Equal(TaskStatus.InProgress, task.Status);
    }

    // wielkoœæ liter w nazwie nie powinna przeszkadzaæ
    [Fact]
    public void StartTask_IgnoresCase()
    {
        var task = new TaskItem(1, "Polutowaæ czujniki", "Opis", "Jan", _leader);
        var memberLower = new User("jan", UserRole.ClubMember);

        task.Start(memberLower);

        Assert.Equal(TaskStatus.InProgress, task.Status);
    }

    // ktoœ inny próbuje podj¹æ nie swoje zadanie
    [Fact]
    public void StartTask_WrongMember_Throws()
    {
        var task = new TaskItem(1, "Polutowaæ czujniki", "Opis", _member.Name, _leader);

        Action act = () => task.Start(_otherMember);

        Assert.Throws<UnauthorizedAccessException>(act);
    }

    // same spacje jako powód blokady nie powinny przejœæ
    [Fact]
    public void ReportBlock_EmptyReason_Throws()
    {
        var task = new TaskItem(1, "Polutowaæ czujniki", "Opis", _member.Name, _leader);
        task.Start(_member);

        Action act = () => task.ReportBlock(_member, "   ");

        Assert.Throws<ArgumentException>(act);
    }

    // lider odblokowuje zadanie i czyœci powód blokady
    [Fact]
    public void UnblockTask_ClearsReason()
    {
        var task = new TaskItem(1, "Polutowaæ czujniki", "Opis", _member.Name, _leader);
        task.Start(_member);
        task.ReportBlock(_member, "Brak rezystorów");

        task.Unblock(_leader);

        Assert.Equal(TaskStatus.InProgress, task.Status);
        Assert.Null(task.BlockReason);
    }

    // zwyk³y cz³onek nie mo¿e sam sobie odblokowaæ zadania
    [Fact]
    public void UnblockTask_ByMember_Throws()
    {
        var task = new TaskItem(1, "Polutowaæ czujniki", "Opis", _member.Name, _leader);
        task.Start(_member);
        task.ReportBlock(_member, "Brak czêœci");

        Action act = () => task.Unblock(_member);

        Assert.Throws<UnauthorizedAccessException>(act);
    }

    // cofniêcie do poprawy bez podania komentarza
    [Fact]
    public void RejectTask_NullComment()
    {
        var task = new TaskItem(1, "Polutowaæ czujniki", "Opis", _member.Name, _leader);
        task.Start(_member);
        task.SubmitForReview(_member);

        task.Reject(_leader);

        Assert.Equal(TaskStatus.InProgress, task.Status);
        Assert.Null(task.ReviewComment);
    }

    // zatwierdzenie zadania z Review na Done
    [Fact]
    public void ApproveTask_ChangesToDone()
    {
        var task = new TaskItem(1, "Polutowaæ czujniki", "Opis", _member.Name, _leader);
        task.Start(_member);
        task.SubmitForReview(_member);

        task.Approve(_leader);

        Assert.Equal(TaskStatus.Done, task.Status);
    }

    // zakoñczonego zadania nie da siê ju¿ cofn¹æ
    [Fact]
    public void RejectTask_AlreadyDone_Throws()
    {
        var task = new TaskItem(1, "Polutowaæ czujniki", "Opis", _member.Name, _leader);
        task.Start(_member);
        task.SubmitForReview(_member);
        task.Approve(_leader);

        Action act = () => task.Reject(_leader, "Jednak do poprawy");

        Assert.Throws<InvalidOperationException>(act);
    }

    // nie mo¿na przeskoczyæ od razu z ToDo do Done
    [Fact]
    public void ApproveTask_FromToDo_Throws()
    {
        var task = new TaskItem(1, "Polutowaæ czujniki", "Opis", _member.Name, _leader);

        Action act = () => task.Approve(_leader);

        Assert.Throws<InvalidOperationException>(act);
    }
}