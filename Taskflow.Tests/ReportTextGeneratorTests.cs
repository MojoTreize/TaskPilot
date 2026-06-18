using System;
using Taskflow.App.Models;
using Taskflow.App.Services;
using Xunit;

namespace Taskflow.Tests;

public class ReportTextGeneratorTests
{
    [Fact]
    public void Generate_IncludesHeaderAndFilledFields()
    {
        var report = new ReportEntry
        {
            CalendarWeek = 25,
            Year = 2026,
            FromDate = new DateTime(2026, 6, 15),
            ToDate = new DateTime(2026, 6, 19),
            CompanyTopics = "Mitarbeit im Entwicklungsteam",
            Learned = "Umgang mit Git im Team"
        };

        var text = ReportTextGenerator.Generate(report);

        Assert.Contains("Kalenderwoche 25/2026", text);
        Assert.Contains("Mitarbeit im Entwicklungsteam", text);
        Assert.Contains("Umgang mit Git im Team", text);
    }

    [Fact]
    public void Generate_SkipsEmptySections()
    {
        var report = new ReportEntry
        {
            CalendarWeek = 1,
            Year = 2026,
            FromDate = new DateTime(2026, 1, 5),
            ToDate = new DateTime(2026, 1, 9),
            Problems = null
        };

        var text = ReportTextGenerator.Generate(report);

        Assert.DoesNotContain("Herausforderungen:", text);
    }
}
