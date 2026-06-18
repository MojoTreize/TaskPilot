using System;

namespace Taskflow.App.Models;

/// <summary>A target grade the trainee wants to reach for a specific subject.</summary>
public class SubjectTarget
{
    public int Id { get; set; }
    public string Subject { get; set; } = string.Empty;

    /// <summary>The desired average grade for the subject (German system, 1.0 best).</summary>
    public double TargetGrade { get; set; } = 2.0;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}
