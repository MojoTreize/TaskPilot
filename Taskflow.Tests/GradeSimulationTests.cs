using System.Collections.Generic;
using Taskflow.App.Models;
using Taskflow.App.Services;
using Xunit;

namespace Taskflow.Tests;

public class GradeSimulationTests
{
    [Fact]
    public void RequiredNextGrade_ReachesTarget()
    {
        // One existing 3.0 (weight 1). To reach a 2.0 average with another weight-1 grade,
        // the next grade must be a 1.0: (3 + 1) / 2 = 2.0.
        var grades = new List<GradeEntry>
        {
            new() { Subject = "Mathe", Grade = 3.0, Weight = 1.0 }
        };

        var required = GradeCalculator.RequiredNextGrade(grades, targetAverage: 2.0, nextWeight: 1.0);

        Assert.Equal(1.0, required, 3);
    }

    [Fact]
    public void RequiredNextGrade_NoExistingGrades_EqualsTarget()
    {
        var required = GradeCalculator.RequiredNextGrade(new List<GradeEntry>(), 2.5);
        Assert.Equal(2.5, required, 3);
    }

    [Fact]
    public void BestAndWeakestSubject_AreIdentified()
    {
        var grades = new List<GradeEntry>
        {
            new() { Subject = "C#", Grade = 1.3, Weight = 1.0 },
            new() { Subject = "Politik", Grade = 4.3, Weight = 1.0 }
        };

        Assert.Equal("C#", GradeCalculator.BestSubject(grades)!.Subject);
        Assert.Equal("Politik", GradeCalculator.WeakestSubject(grades)!.Subject);
    }
}
