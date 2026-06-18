using System;
using System.Collections.Generic;
using System.Linq;
using Taskflow.App.Models;

namespace Taskflow.App.Services;

/// <summary>Severity/category of an Azubi Coach tip (drives the accent colour in the UI).</summary>
public enum CoachTipKind
{
    Positive,
    Info,
    Warning
}

/// <summary>A single piece of advice shown in the Azubi Coach card.</summary>
public record CoachTip(string Message, CoachTipKind Kind);

/// <summary>
/// Pure, WPF-free generator of short, data-driven tips for a trainee. Looks at overdue
/// tasks, missing/open reports, weak subjects and upcoming exams.
/// </summary>
public static class AzubiCoach
{
    /// <summary>Builds the list of tips, most important first. Never returns null.</summary>
    public static IReadOnlyList<CoachTip> Build(
        IEnumerable<TaskItem> tasks,
        IEnumerable<ReportEntry> reports,
        IEnumerable<GradeEntry> grades,
        IEnumerable<RevisionItem> revisions,
        DateTime? today = null)
    {
        var reference = (today ?? DateTime.Today).Date;
        var taskList = tasks?.ToList() ?? new List<TaskItem>();
        var reportList = reports?.ToList() ?? new List<ReportEntry>();
        var gradeList = grades?.ToList() ?? new List<GradeEntry>();
        var revisionList = revisions?.ToList() ?? new List<RevisionItem>();

        var tips = new List<CoachTip>();

        // 1. Overdue tasks.
        var overdue = TaskQueries.GetOverdue(taskList, reference).Count;
        if (overdue > 0)
        {
            var word = overdue == 1 ? "überfällige Aufgabe" : "überfällige Aufgaben";
            tips.Add(new CoachTip(
                $"Du hast {overdue} {word}. Erledige sie am besten heute.",
                CoachTipKind.Warning));
        }

        // 2. Open or unsubmitted reports.
        var openReports = reportList.Count(r => r.Status is ReportStatus.Draft or ReportStatus.Rejected);
        if (openReports > 0)
        {
            var word = openReports == 1 ? "ein offenes Berichtsheft" : $"{openReports} offene Berichtshefte";
            tips.Add(new CoachTip(
                $"Du hast {word}. Plane 20 Minuten ein und schließe es ab.",
                CoachTipKind.Info));
        }

        // 3. Weakest subject below the failing threshold.
        var weakest = GradeCalculator.WeakestSubject(gradeList);
        if (weakest is not null && weakest.Average > 3.5)
        {
            tips.Add(new CoachTip(
                $"{weakest.Subject} ist aktuell dein schwächstes Fach ({weakest.Average:0.0}). Wiederhole das Thema diese Woche.",
                CoachTipKind.Warning));
        }

        // 4. Revision topics with an exam coming up soon.
        var examSoon = revisionList
            .Where(r => r.IsExamSoon)
            .OrderBy(r => r.ExamDate)
            .FirstOrDefault();
        if (examSoon is not null)
        {
            tips.Add(new CoachTip(
                $"Bald ist eine Prüfung in {examSoon.Subject}. Wiederhole das Thema {examSoon.Topic} rechtzeitig.",
                CoachTipKind.Info));
        }

        // 5. Everything looks good.
        if (tips.Count == 0)
        {
            tips.Add(new CoachTip(
                "Alles im grünen Bereich! Keine überfälligen Aufgaben und keine offenen Berichtshefte.",
                CoachTipKind.Positive));
        }

        return tips;
    }
}
