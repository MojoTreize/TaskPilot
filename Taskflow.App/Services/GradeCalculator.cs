using System.Collections.Generic;
using System.Linq;
using Taskflow.App.Models;

namespace Taskflow.App.Services;

/// <summary>Result of computing the average grade for a single subject.</summary>
public record SubjectAverage(string Subject, double Average, int Count);

/// <summary>
/// Pure, WPF-free grade calculations using the German grading system
/// (1.0 = very good, 6.0 = insufficient). Weighted average = sum(Grade*Weight)/sum(Weight).
/// </summary>
public static class GradeCalculator
{
    /// <summary>Threshold below which (i.e. numerically above) a subject is considered failing.</summary>
    public const double FailingThreshold = 4.0;

    /// <summary>Computes the weighted average of the given grades, or null when there are none.</summary>
    public static double? WeightedAverage(IEnumerable<GradeEntry> grades)
    {
        var list = grades?.ToList() ?? new List<GradeEntry>();
        if (list.Count == 0) return null;

        var totalWeight = list.Sum(g => g.Weight);
        if (totalWeight <= 0) return null;

        var weightedSum = list.Sum(g => g.Grade * g.Weight);
        return weightedSum / totalWeight;
    }

    /// <summary>Computes the weighted average per subject, ordered by subject name.</summary>
    public static IReadOnlyList<SubjectAverage> AveragesBySubject(IEnumerable<GradeEntry> grades)
    {
        return (grades ?? Enumerable.Empty<GradeEntry>())
            .GroupBy(g => g.Subject)
            .Select(group => new SubjectAverage(
                group.Key,
                WeightedAverage(group) ?? 0,
                group.Count()))
            .OrderBy(s => s.Subject)
            .ToList();
    }

    /// <summary>Subjects whose weighted average is worse than (numerically above) the failing threshold.</summary>
    public static IReadOnlyList<SubjectAverage> WeakSubjects(IEnumerable<GradeEntry> grades)
        => AveragesBySubject(grades).Where(s => s.Average > FailingThreshold).ToList();

    /// <summary>The best subjects (lowest numeric average) up to the given count.</summary>
    public static IReadOnlyList<SubjectAverage> BestSubjects(IEnumerable<GradeEntry> grades, int count = 3)
        => AveragesBySubject(grades).OrderBy(s => s.Average).Take(count).ToList();

    /// <summary>The single best subject (lowest numeric average), or null when there are no grades.</summary>
    public static SubjectAverage? BestSubject(IEnumerable<GradeEntry> grades)
        => AveragesBySubject(grades).OrderBy(s => s.Average).FirstOrDefault();

    /// <summary>The single weakest subject (highest numeric average), or null when there are no grades.</summary>
    public static SubjectAverage? WeakestSubject(IEnumerable<GradeEntry> grades)
        => AveragesBySubject(grades).OrderByDescending(s => s.Average).FirstOrDefault();

    /// <summary>
    /// Computes the grade needed on the next assessment (with weight <paramref name="nextWeight"/>)
    /// so that the weighted subject average reaches <paramref name="targetAverage"/>.
    /// Returns the raw required grade, which may fall outside the 1.0–6.0 range when the
    /// target is no longer reachable or already exceeded.
    /// </summary>
    public static double RequiredNextGrade(
        IEnumerable<GradeEntry> subjectGrades,
        double targetAverage,
        double nextWeight = 1.0)
    {
        if (nextWeight <= 0) nextWeight = 1.0;

        var list = subjectGrades?.ToList() ?? new List<GradeEntry>();
        var currentWeight = list.Sum(g => g.Weight);
        var currentSum = list.Sum(g => g.Grade * g.Weight);

        var required = (targetAverage * (currentWeight + nextWeight) - currentSum) / nextWeight;
        return required;
    }
}
