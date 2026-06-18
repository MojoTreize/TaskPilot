using System;
using System.Collections.Generic;
using Taskflow.App.Models;
using Taskflow.App.Services;

namespace Taskflow.Tests;

public class ReportActivitySuggesterTests
{
    private static TaskItem Done(string title, DateTime due) => new()
    {
        Title = title,
        Status = TaskItemStatus.Done,
        DueDate = due
    };

    [Fact]
    public void Build_IncludesOnlyDoneTasksWithinRange()
    {
        var from = new DateTime(2026, 6, 15);
        var to = new DateTime(2026, 6, 19);
        var tasks = new List<TaskItem>
        {
            Done("Datenbankmodell erstellt", new DateTime(2026, 6, 16)),
            Done("Unit-Tests geschrieben", new DateTime(2026, 6, 18)),
            Done("Außerhalb der Woche", new DateTime(2026, 6, 22)),
            new() { Title = "Noch offen", Status = TaskItemStatus.Open, DueDate = new DateTime(2026, 6, 17) },
        };

        var result = ReportActivitySuggester.Build(tasks, from, to);

        Assert.Contains("- Datenbankmodell erstellt", result);
        Assert.Contains("- Unit-Tests geschrieben", result);
        Assert.DoesNotContain("Außerhalb der Woche", result);
        Assert.DoesNotContain("Noch offen", result);
    }

    [Fact]
    public void Build_ReturnsEmptyString_WhenNothingMatches()
    {
        var tasks = new List<TaskItem>
        {
            new() { Title = "Offen", Status = TaskItemStatus.Open, DueDate = new DateTime(2026, 6, 17) }
        };

        var result = ReportActivitySuggester.Build(tasks, new DateTime(2026, 6, 15), new DateTime(2026, 6, 19));

        Assert.Equal(string.Empty, result);
    }

    [Fact]
    public void Build_OrdersTasksByDueDate()
    {
        var tasks = new List<TaskItem>
        {
            Done("Zweite", new DateTime(2026, 6, 18)),
            Done("Erste", new DateTime(2026, 6, 16)),
        };

        var result = ReportActivitySuggester.Build(tasks, new DateTime(2026, 6, 15), new DateTime(2026, 6, 19));

        Assert.True(result.IndexOf("Erste", StringComparison.Ordinal)
                    < result.IndexOf("Zweite", StringComparison.Ordinal));
    }
}
