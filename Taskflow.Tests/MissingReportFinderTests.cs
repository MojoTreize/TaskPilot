using System;
using System.Collections.Generic;
using System.Linq;
using Taskflow.App.Models;
using Taskflow.App.Services;
using Xunit;

namespace Taskflow.Tests;

public class MissingReportFinderTests
{
    [Fact]
    public void FindMissing_ReturnsWeeksWithoutReports()
    {
        // Three full weeks; a report exists only for the first one.
        var start = new DateTime(2026, 1, 5);  // Monday, KW 2
        var until = new DateTime(2026, 1, 23); // within KW 4

        var existing = new List<ReportEntry>
        {
            new() { CalendarWeek = System.Globalization.ISOWeek.GetWeekOfYear(start), Year = 2026 }
        };

        var missing = MissingReportFinder.FindMissing(start, until, existing);

        Assert.Equal(2, missing.Count);
        Assert.DoesNotContain(missing, m => m.CalendarWeek == System.Globalization.ISOWeek.GetWeekOfYear(start));
    }

    [Fact]
    public void FindMissing_NothingMissing_WhenAllWeeksCovered()
    {
        var start = new DateTime(2026, 1, 5);
        var until = new DateTime(2026, 1, 9);

        var existing = new List<ReportEntry>
        {
            new() { CalendarWeek = System.Globalization.ISOWeek.GetWeekOfYear(start), Year = 2026 }
        };

        var missing = MissingReportFinder.FindMissing(start, until, existing);

        Assert.Empty(missing);
    }
}
