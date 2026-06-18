using System;
using System.Collections.Generic;
using System.Linq;
using Taskflow.App.Models;

namespace Taskflow.App.Services;

/// <summary>
/// Pure, WPF-free helper that turns the tasks completed in a given week into a
/// ready-to-use activity list for a weekly report (Berichtsheft).
/// </summary>
public static class ReportActivitySuggester
{
    /// <summary>
    /// Returns a bullet list of the titles of all done tasks whose due date
    /// (or last update, when there is no due date) falls within [from, to].
    /// Returns an empty string when there is nothing to suggest.
    /// </summary>
    public static string Build(IEnumerable<TaskItem> tasks, DateTime from, DateTime to)
    {
        var start = from.Date;
        var end = to.Date;

        var titles = (tasks ?? Enumerable.Empty<TaskItem>())
            .Where(t => t.Status == TaskItemStatus.Done && InRange(t, start, end))
            .OrderBy(t => t.DueDate ?? t.UpdatedAt)
            .Select(t => $"- {t.Title}");

        return string.Join(Environment.NewLine, titles);
    }

    private static bool InRange(TaskItem task, DateTime start, DateTime end)
    {
        var date = (task.DueDate ?? task.UpdatedAt).Date;
        return date >= start && date <= end;
    }
}
