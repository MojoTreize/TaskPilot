using System;
using System.Collections.Generic;
using System.Linq;
using Taskflow.App.Models;
using Taskflow.App.Services;
using Xunit;

namespace Taskflow.Tests;

public class AzubiCoachTests
{
    private static readonly DateTime Today = new(2026, 6, 18);

    [Fact]
    public void Build_OverdueTask_ProducesWarning()
    {
        var tasks = new List<TaskItem>
        {
            new() { Title = "Alt", Status = TaskItemStatus.Open, DueDate = Today.AddDays(-3) }
        };

        var tips = AzubiCoach.Build(tasks, null, null, null, Today);

        Assert.Contains(tips, t => t.Kind == CoachTipKind.Warning && t.Message.Contains("überfällig"));
    }

    [Fact]
    public void Build_OpenReport_ProducesInfoTip()
    {
        var reports = new List<ReportEntry>
        {
            new() { CalendarWeek = 1, Year = 2026, Status = ReportStatus.Draft }
        };

        var tips = AzubiCoach.Build(null, reports, null, null, Today);

        Assert.Contains(tips, t => t.Message.Contains("Berichtsheft"));
    }

    [Fact]
    public void Build_WeakSubject_ProducesWarning()
    {
        var grades = new List<GradeEntry>
        {
            new() { Subject = "Politik", Grade = 4.5, Weight = 1.0 }
        };

        var tips = AzubiCoach.Build(null, null, grades, null, Today);

        Assert.Contains(tips, t => t.Message.Contains("Politik"));
    }

    [Fact]
    public void Build_NoIssues_ProducesPositiveTip()
    {
        var tips = AzubiCoach.Build(null, null, null, null, Today);

        Assert.Single(tips);
        Assert.Equal(CoachTipKind.Positive, tips[0].Kind);
    }
}
