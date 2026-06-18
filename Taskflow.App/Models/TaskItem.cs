using System;

namespace Taskflow.App.Models;

/// <summary>A single task the trainee has to complete.</summary>
public class TaskItem
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Category { get; set; }
    public Priority Priority { get; set; } = Priority.Medium;
    public TaskItemStatus Status { get; set; } = TaskItemStatus.Open;
    public DateTime? DueDate { get; set; }

    /// <summary>Where the task comes from (school, work, private).</summary>
    public TaskSource Source { get; set; } = TaskSource.Arbeit;

    /// <summary>Optional estimate of how long the task takes, in minutes.</summary>
    public int? EstimatedMinutes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    /// <summary>True when the task is not done and its due date is in the past.</summary>
    public bool IsOverdue => Status != TaskItemStatus.Done
        && DueDate.HasValue
        && DueDate.Value.Date < DateTime.Today;
}
