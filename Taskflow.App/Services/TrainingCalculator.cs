using System;
using Taskflow.App.Models;

namespace Taskflow.App.Services;

/// <summary>Pure, WPF-free calculations about the apprenticeship timeline.</summary>
public static class TrainingCalculator
{
    /// <summary>
    /// Progress through the apprenticeship as a percentage (0–100) based on the elapsed
    /// time between <paramref name="start"/> and <paramref name="end"/>.
    /// </summary>
    public static int ProgressPercent(DateTime? start, DateTime? end, DateTime? today = null)
    {
        if (!start.HasValue || !end.HasValue) return 0;

        var from = start.Value.Date;
        var to = end.Value.Date;
        if (to <= from) return 0;

        var reference = (today ?? DateTime.Today).Date;
        var total = (to - from).TotalDays;
        var elapsed = (reference - from).TotalDays;
        var percent = elapsed / total * 100.0;

        if (percent < 0) return 0;
        if (percent > 100) return 100;
        return (int)Math.Round(percent);
    }

    /// <summary>Whole months remaining until the end of the apprenticeship (never negative).</summary>
    public static int MonthsRemaining(DateTime? end, DateTime? today = null)
    {
        if (!end.HasValue) return 0;
        var reference = (today ?? DateTime.Today).Date;
        var to = end.Value.Date;
        if (to <= reference) return 0;

        var months = ((to.Year - reference.Year) * 12) + to.Month - reference.Month;
        if (to.Day < reference.Day) months--;
        return Math.Max(0, months);
    }
}
