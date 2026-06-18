using System;
using System.Collections.Generic;
using Taskflow.App.Models;
using Taskflow.App.Services;
using Xunit;

namespace Taskflow.Tests;

public class TaskQueriesTests
{
    private static readonly DateTime Today = new(2026, 6, 18);

    [Fact]
    public void GetOverdue_ReturnsOnlyUnfinishedPastDueTasks()
    {
        var tasks = new List<TaskItem>
        {
            new() { Title = "Überfällig", Status = TaskItemStatus.Open, DueDate = Today.AddDays(-2) },
            new() { Title = "Erledigt vergangen", Status = TaskItemStatus.Done, DueDate = Today.AddDays(-2) },
            new() { Title = "Zukunft", Status = TaskItemStatus.Open, DueDate = Today.AddDays(3) },
            new() { Title = "Ohne Datum", Status = TaskItemStatus.Open, DueDate = null }
        };

        var overdue = TaskQueries.GetOverdue(tasks, Today);

        Assert.Single(overdue);
        Assert.Equal("Überfällig", overdue[0].Title);
    }

    [Fact]
    public void GetDueWithinDays_IncludesTasksInRange()
    {
        var tasks = new List<TaskItem>
        {
            new() { Title = "In 3 Tagen", Status = TaskItemStatus.Open, DueDate = Today.AddDays(3) },
            new() { Title = "In 10 Tagen", Status = TaskItemStatus.Open, DueDate = Today.AddDays(10) },
            new() { Title = "Heute erledigt", Status = TaskItemStatus.Done, DueDate = Today }
        };

        var soon = TaskQueries.GetDueWithinDays(tasks, 7, Today);

        Assert.Single(soon);
        Assert.Equal("In 3 Tagen", soon[0].Title);
    }
}
