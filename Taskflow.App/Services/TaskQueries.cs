using System;
using System.Collections.Generic;
using System.Linq;
using Taskflow.App.Models;

namespace Taskflow.App.Services;

/// <summary>Pure, WPF-free queries over task collections.</summary>
public static class TaskQueries
{
    /// <summary>Tasks that are not done and whose due date is before today.</summary>
    public static IReadOnlyList<TaskItem> GetOverdue(IEnumerable<TaskItem> tasks, DateTime? today = null)
    {
        var reference = (today ?? DateTime.Today).Date;
        return (tasks ?? Enumerable.Empty<TaskItem>())
            .Where(t => t.Status != TaskItemStatus.Done
                        && t.DueDate.HasValue
                        && t.DueDate.Value.Date < reference)
            .OrderBy(t => t.DueDate)
            .ToList();
    }

    /// <summary>Open/in-progress tasks due between today and the next <paramref name="days"/> days.</summary>
    public static IReadOnlyList<TaskItem> GetDueWithinDays(IEnumerable<TaskItem> tasks, int days = 7, DateTime? today = null)
    {
        var start = (today ?? DateTime.Today).Date;
        var end = start.AddDays(days);
        return (tasks ?? Enumerable.Empty<TaskItem>())
            .Where(t => t.Status != TaskItemStatus.Done
                        && t.DueDate.HasValue
                        && t.DueDate.Value.Date >= start
                        && t.DueDate.Value.Date <= end)
            .OrderBy(t => t.DueDate)
            .ToList();
    }

    /// <summary>Open/in-progress tasks whose due date is today.</summary>
    public static IReadOnlyList<TaskItem> GetDueToday(IEnumerable<TaskItem> tasks, DateTime? today = null)
    {
        var reference = (today ?? DateTime.Today).Date;
        return (tasks ?? Enumerable.Empty<TaskItem>())
            .Where(t => t.Status != TaskItemStatus.Done
                        && t.DueDate.HasValue
                        && t.DueDate.Value.Date == reference)
            .OrderBy(t => t.Priority)
            .ToList();
    }

    /// <summary>Open/in-progress tasks due within the current calendar week (Monday–Sunday).</summary>
    public static IReadOnlyList<TaskItem> GetDueThisWeek(IEnumerable<TaskItem> tasks, DateTime? today = null)
    {
        var reference = (today ?? DateTime.Today).Date;
        var diff = (7 + (reference.DayOfWeek - DayOfWeek.Monday)) % 7;
        var monday = reference.AddDays(-diff);
        var sunday = monday.AddDays(6);
        return (tasks ?? Enumerable.Empty<TaskItem>())
            .Where(t => t.Status != TaskItemStatus.Done
                        && t.DueDate.HasValue
                        && t.DueDate.Value.Date >= monday
                        && t.DueDate.Value.Date <= sunday)
            .OrderBy(t => t.DueDate)
            .ToList();
    }
}
