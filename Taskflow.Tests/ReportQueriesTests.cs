using System.Collections.Generic;
using Taskflow.App.Models;
using Taskflow.App.Services;
using Xunit;

namespace Taskflow.Tests;

public class ReportQueriesTests
{
    [Fact]
    public void FilterByStatus_ReturnsOnlyMatchingReports()
    {
        var reports = new List<ReportEntry>
        {
            new() { CalendarWeek = 10, Year = 2026, Status = ReportStatus.Submitted },
            new() { CalendarWeek = 11, Year = 2026, Status = ReportStatus.Draft },
            new() { CalendarWeek = 12, Year = 2026, Status = ReportStatus.Submitted }
        };

        var submitted = ReportQueries.FilterByStatus(reports, ReportStatus.Submitted);

        Assert.Equal(2, submitted.Count);
        Assert.All(submitted, r => Assert.Equal(ReportStatus.Submitted, r.Status));
        // Ordered by newest calendar week first.
        Assert.Equal(12, submitted[0].CalendarWeek);
    }
}
