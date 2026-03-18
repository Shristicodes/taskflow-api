namespace TaskFlow.Domain.Entities;

public class TaskItem
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "Todo";      // Todo / InProgress / Done
    public string Priority { get; set; } = "Medium";  // Low / Medium / High
    public DateTime? DueDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Guid? AssigneeId { get; set; }
    public User? Assignee { get; set; }
    public Guid ProjectId { get; set; }
    public Project? Project { get; set; }
}