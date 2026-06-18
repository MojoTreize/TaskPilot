using System;

namespace Taskflow.App.Models;

/// <summary>A simple question/answer flashcard used for revision and self-testing.</summary>
public class Flashcard
{
    public int Id { get; set; }
    public string Question { get; set; } = string.Empty;
    public string Answer { get; set; } = string.Empty;
    public string? Subject { get; set; }
    public string? Topic { get; set; }

    /// <summary>Optional link to the revision topic this flashcard belongs to.</summary>
    public int? RevisionItemId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}
