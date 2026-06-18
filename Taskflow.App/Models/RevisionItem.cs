using System;

namespace Taskflow.App.Models;

/// <summary>A topic the trainee wants to revise before an exam.</summary>
public class RevisionItem
{
    public int Id { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Topic { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Difficulty Difficulty { get; set; } = Difficulty.Medium;
    public RevisionStatus Status { get; set; } = RevisionStatus.Open;
    public DateTime? PlannedDate { get; set; }
    public DateTime? ExamDate { get; set; }

    /// <summary>Self-assessed confidence from 1 (unsure) to 5 (very confident).</summary>
    public int ConfidenceLevel { get; set; } = 3;

    /// <summary>When the topic was last reviewed.</summary>
    public DateTime? LastReviewedAt { get; set; }

    /// <summary>When the topic should be reviewed next (spaced repetition).</summary>
    public DateTime? NextReviewAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    /// <summary>True when the exam is within the next 14 days and the topic is not done.</summary>
    public bool IsExamSoon => Status != RevisionStatus.Done
        && ExamDate.HasValue
        && ExamDate.Value.Date >= DateTime.Today
        && ExamDate.Value.Date <= DateTime.Today.AddDays(14);

    /// <summary>True when a review is planned for today or earlier and the topic is not done.</summary>
    public bool IsReviewDue => Status != RevisionStatus.Done
        && NextReviewAt.HasValue
        && NextReviewAt.Value.Date <= DateTime.Today;
}
