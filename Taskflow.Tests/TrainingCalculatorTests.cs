using System;
using System.Collections.Generic;
using Taskflow.App.Services;
using Xunit;

namespace Taskflow.Tests;

public class TrainingCalculatorTests
{
    [Fact]
    public void ProgressPercent_HalfwayThrough_ReturnsAboutFifty()
    {
        var start = new DateTime(2024, 1, 1);
        var end = new DateTime(2026, 1, 1);
        var today = new DateTime(2025, 1, 1); // one year of two

        var percent = TrainingCalculator.ProgressPercent(start, end, today);

        Assert.InRange(percent, 49, 51);
    }

    [Fact]
    public void ProgressPercent_BeforeStart_IsZero()
        => Assert.Equal(0, TrainingCalculator.ProgressPercent(
            new DateTime(2025, 1, 1), new DateTime(2027, 1, 1), new DateTime(2024, 1, 1)));

    [Fact]
    public void ProgressPercent_AfterEnd_IsCappedAtHundred()
        => Assert.Equal(100, TrainingCalculator.ProgressPercent(
            new DateTime(2020, 1, 1), new DateTime(2022, 1, 1), new DateTime(2026, 1, 1)));

    [Fact]
    public void ProgressPercent_MissingDates_IsZero()
        => Assert.Equal(0, TrainingCalculator.ProgressPercent(null, null));

    [Fact]
    public void MonthsRemaining_NeverNegative()
        => Assert.Equal(0, TrainingCalculator.MonthsRemaining(
            new DateTime(2024, 1, 1), new DateTime(2026, 1, 1)));
}
