using System;

namespace Taskflow.App.Models;

/// <summary>A single grade for a subject. Uses the German grading system (1.0 best, 6.0 worst).</summary>
public class GradeEntry
{
    public int Id { get; set; }
    public string Subject { get; set; } = string.Empty;
    public double Grade { get; set; }
    public double Weight { get; set; } = 1.0;
    public string? Description { get; set; }
    public DateTime Date { get; set; } = DateTime.Today;
    public GradeType Type { get; set; } = GradeType.Test;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}
