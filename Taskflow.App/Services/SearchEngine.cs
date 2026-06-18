using System;
using System.Collections.Generic;
using System.Linq;
using Taskflow.App.Models;

namespace Taskflow.App.Services;

/// <summary>The type of entity a search result points to.</summary>
public enum SearchResultType
{
    Task,
    Note,
    Revision,
    Report,
    Grade
}

/// <summary>A single search hit with a navigation key for the owning page.</summary>
public record SearchResult(SearchResultType Type, string TypeLabel, string Primary, string Secondary, string NavKey);

/// <summary>
/// Pure, WPF-free global search across the main entity collections. Matching is
/// case-insensitive and looks at the most relevant text fields of each entity.
/// </summary>
public static class SearchEngine
{
    public static IReadOnlyList<SearchResult> Search(
        string? query,
        IEnumerable<TaskItem> tasks,
        IEnumerable<Note> notes,
        IEnumerable<RevisionItem> revisions,
        IEnumerable<ReportEntry> reports,
        IEnumerable<GradeEntry> grades)
    {
        var results = new List<SearchResult>();
        if (string.IsNullOrWhiteSpace(query)) return results;

        var q = query.Trim();

        foreach (var t in (tasks ?? Enumerable.Empty<TaskItem>())
                     .Where(t => Contains(t.Title, q) || Contains(t.Description, q) || Contains(t.Category, q)))
        {
            results.Add(new SearchResult(SearchResultType.Task, "Aufgabe", t.Title,
                t.DueDate.HasValue ? $"Fällig: {t.DueDate.Value:dd.MM.yyyy}" : "Ohne Termin", "Aufgaben"));
        }

        foreach (var n in (notes ?? Enumerable.Empty<Note>())
                     .Where(n => Contains(n.Title, q) || Contains(n.Content, q) || Contains(n.Tags, q)))
        {
            results.Add(new SearchResult(SearchResultType.Note, "Notiz", n.Title,
                string.IsNullOrWhiteSpace(n.Category) ? "Notebook" : n.Category!, "Notebook"));
        }

        foreach (var r in (revisions ?? Enumerable.Empty<RevisionItem>())
                     .Where(r => Contains(r.Subject, q) || Contains(r.Topic, q) || Contains(r.Description, q)))
        {
            results.Add(new SearchResult(SearchResultType.Revision, "Revision", $"{r.Subject} – {r.Topic}",
                r.ExamDate.HasValue ? $"Prüfung: {r.ExamDate.Value:dd.MM.yyyy}" : "Wiederholung", "Revision"));
        }

        foreach (var r in (reports ?? Enumerable.Empty<ReportEntry>())
                     .Where(r => Contains(r.Label, q) || Contains(r.CompanyTopics, q)
                                 || Contains(r.SchoolTopics, q) || Contains(r.Activities, q)
                                 || Contains(r.Learned, q) || Contains(r.Problems, q)))
        {
            results.Add(new SearchResult(SearchResultType.Report, "Berichtsheft", r.Label,
                r.CompanyTopics ?? "Wochenbericht", "Berichtshefte"));
        }

        foreach (var g in (grades ?? Enumerable.Empty<GradeEntry>())
                     .Where(g => Contains(g.Subject, q) || Contains(g.Description, q)))
        {
            results.Add(new SearchResult(SearchResultType.Grade, "Note", $"{g.Subject}: {g.Grade:0.0}",
                g.Description ?? g.Date.ToString("dd.MM.yyyy"), "Noten"));
        }

        return results;
    }

    private static bool Contains(string? source, string query)
        => !string.IsNullOrEmpty(source)
           && source.Contains(query, StringComparison.OrdinalIgnoreCase);
}
