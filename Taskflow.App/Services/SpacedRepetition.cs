using System;
using Taskflow.App.Models;

namespace Taskflow.App.Services;

/// <summary>
/// Pure, WPF-free spaced-repetition scheduling. Higher confidence pushes the next
/// review further into the future; low confidence schedules it again very soon.
/// </summary>
public static class SpacedRepetition
{
    /// <summary>
    /// Returns the next review date based on a confidence level from 1 (unsure) to 5
    /// (very confident), counted from <paramref name="from"/> (defaults to today).
    /// </summary>
    public static DateTime NextReviewDate(int confidenceLevel, DateTime? from = null)
    {
        var start = (from ?? DateTime.Today).Date;
        var days = confidenceLevel switch
        {
            <= 1 => 1,
            2 => 3,
            3 => 7,
            4 => 14,
            _ => 30
        };
        return start.AddDays(days);
    }

    /// <summary>Applies a review to a revision item: records the date and schedules the next one.</summary>
    public static void ApplyReview(RevisionItem item, DateTime? when = null)
    {
        ArgumentNullException.ThrowIfNull(item);
        var date = (when ?? DateTime.Today).Date;
        item.LastReviewedAt = date;
        item.NextReviewAt = NextReviewDate(item.ConfidenceLevel, date);
        item.UpdatedAt = DateTime.Now;
    }
}
