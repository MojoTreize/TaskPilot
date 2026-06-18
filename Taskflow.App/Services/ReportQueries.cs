using System.Collections.Generic;
using System.Linq;
using Taskflow.App.Models;

namespace Taskflow.App.Services;

/// <summary>Pure, WPF-free queries over weekly report collections.</summary>
public static class ReportQueries
{
    /// <summary>Filters reports by status, newest calendar week first.</summary>
    public static IReadOnlyList<ReportEntry> FilterByStatus(IEnumerable<ReportEntry> reports, ReportStatus status)
        => (reports ?? Enumerable.Empty<ReportEntry>())
            .Where(r => r.Status == status)
            .OrderByDescending(r => r.Year)
            .ThenByDescending(r => r.CalendarWeek)
            .ToList();

    /// <summary>Filters reports whose calendar week matches the given week number.</summary>
    public static IReadOnlyList<ReportEntry> FilterByCalendarWeek(IEnumerable<ReportEntry> reports, int calendarWeek)
        => (reports ?? Enumerable.Empty<ReportEntry>())
            .Where(r => r.CalendarWeek == calendarWeek)
            .OrderByDescending(r => r.Year)
            .ToList();
}
