using KolkoZadan.Domain;
using KolkoZadan.Models;
using TaskStatus = KolkoZadan.Models.TaskStatus;

namespace KolkoZadan.Tests;

public class TaskVerificationFunctionalTests
{
    [Fact]
    public void UC7_LeaderVerifiesTask_RejectsWithCommentThenApproves()
    {
        var leader = new User("Anna", UserRole.ProjectLeader);
        var member = new User("Jan", UserRole.ClubMember);
        var task = new TaskItem(
            1,
            "Polutować czujniki linii",
            "Płytka pod mini-sumo",
            member.Name,
            leader);

        task.Start(member);
        task.SubmitForReview(member);
        Assert.Equal(TaskStatus.Review, task.Status);

        task.Reject(leader, "Zimny lut na czujniku nr 3");

        Assert.Equal(TaskStatus.InProgress, task.Status);
        Assert.Equal("Zimny lut na czujniku nr 3", task.ReviewComment);

        task.SubmitForReview(member);
        Assert.Equal(TaskStatus.Review, task.Status);

        task.Approve(leader);

        Assert.Equal(TaskStatus.Done, task.Status);
    }
}