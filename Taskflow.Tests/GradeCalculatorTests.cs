using System;
using System.Collections.Generic;
using Taskflow.App.Models;
using Taskflow.App.Services;
using Xunit;

namespace Taskflow.Tests;

public class GradeCalculatorTests
{
    [Fact]
    public void WeightedAverage_UsesWeights()
    {
        var grades = new List<GradeEntry>
        {
            new() { Subject = "C#", Grade = 1.0, Weight = 2.0 },
            new() { Subject = "C#", Grade = 4.0, Weight = 1.0 }
        };

        // (1.0*2 + 4.0*1) / (2 + 1) = 6 / 3 = 2.0
        var result = GradeCalculator.WeightedAverage(grades);

        Assert.NotNull(result);
        Assert.Equal(2.0, result!.Value, 3);
    }

    [Fact]
    public void WeightedAverage_ReturnsNull_WhenNoGrades()
    {
        var result = GradeCalculator.WeightedAverage(new List<GradeEntry>());
        Assert.Null(result);
    }

    [Fact]
    public void WeakSubjects_DetectsSubjectsWorseThanFour()
    {
        var grades = new List<GradeEntry>
        {
            new() { Subject = "Politik", Grade = 5.0, Weight = 1.0 },
            new() { Subject = "C#", Grade = 1.5, Weight = 1.0 }
        };

        var weak = GradeCalculator.WeakSubjects(grades);

        Assert.Single(weak);
        Assert.Equal("Politik", weak[0].Subject);
    }

    [Fact]
    public void BestSubjects_AreOrderedByLowestNumericAverage()
    {
        var grades = new List<GradeEntry>
        {
            new() { Subject = "C#", Grade = 1.0, Weight = 1.0 },
            new() { Subject = "Englisch", Grade = 3.0, Weight = 1.0 },
            new() { Subject = "Datenbanken", Grade = 2.0, Weight = 1.0 }
        };

        var best = GradeCalculator.BestSubjects(grades, 2);

        Assert.Equal(2, best.Count);
        Assert.Equal("C#", best[0].Subject);
        Assert.Equal("Datenbanken", best[1].Subject);
    }
}
