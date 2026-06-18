using System;

namespace Taskflow.App.Models;

/// <summary>A weekly training report (Berichtsheft).</summary>
public class ReportEntry
{
    public int Id { get; set; }
    public int CalendarWeek { get; set; }
    public int Year { get; set; }
    public DateTime FromDate { get; set; }
    public DateTime ToDate { get; set; }
    public string? CompanyTopics { get; set; }
    public string? SchoolTopics { get; set; }
    public string? Activities { get; set; }
    public string? Learned { get; set; }
    public string? Problems { get; set; }
    public ReportStatus Status { get; set; } = ReportStatus.Draft;
    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    public string Label => $"KW {CalendarWeek}/{Year}";
}
