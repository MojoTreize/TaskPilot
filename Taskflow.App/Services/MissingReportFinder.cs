using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Taskflow.App.Models;

namespace Taskflow.App.Services;

/// <summary>A calendar week (week number + year) with its Monday–Friday range.</summary>
public record MissingWeek(int CalendarWeek, int Year, DateTime FromDate, DateTime ToDate)
{
    public string Label => $"KW {CalendarWeek}/{Year}";
}

/// <summary>
/// Pure, WPF-free detection of weekly reports (Berichtshefte) that are missing
/// between the start of the apprenticeship and a reference date.
/// </summary>
public static class MissingReportFinder
{
    /// <summary>
    /// Returns every Monday-based working week between <paramref name="start"/> and
    /// <paramref name="until"/> for which no report exists, oldest first.
    /// </summary>
    public static IReadOnlyList<MissingWeek> FindMissing(
        DateTime start,
        DateTime until,
        IEnumerable<ReportEntry> existingReports)
    {
        var existing = (existingReports ?? Enumerable.Empty<ReportEntry>())
            .Select(r => (r.Year, r.CalendarWeek))
            .ToHashSet();

        var missing = new List<MissingWeek>();
        var monday = StartOfWeek(start.Date);
        var lastMonday = StartOfWeek(until.Date);

        while (monday <= lastMonday)
        {
            var week = ISOWeek.GetWeekOfYear(monday);
            var year = ISOWeek.GetYear(monday);
            if (!existing.Contains((year, week)))
            {
                missing.Add(new MissingWeek(week, year, monday, monday.AddDays(4)));
            }
            monday = monday.AddDays(7);
        }

        return missing;
    }

    private static DateTime StartOfWeek(DateTime date)
    {
        int diff = (7 + (date.DayOfWeek - DayOfWeek.Monday)) % 7;
        return date.AddDays(-diff).Date;
    }
}
