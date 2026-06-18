using System.Collections.Generic;
using Taskflow.App.Models;

namespace Taskflow.App.Services;

/// <summary>A reusable task template for the "Schnellaufgabe" / template buttons.</summary>
public record TaskTemplate(
    string Name,
    string Title,
    string Category,
    TaskSource Source,
    Priority Priority,
    int EstimatedMinutes,
    int DueInDays)
{
    /// <summary>Creates a new task pre-filled from this template.</summary>
    public TaskItem CreateTask()
        => new()
        {
            Title = Title,
            Category = Category,
            Source = Source,
            Priority = Priority,
            EstimatedMinutes = EstimatedMinutes,
            Status = TaskItemStatus.Open,
            DueDate = System.DateTime.Today.AddDays(DueInDays)
        };

    public override string ToString() => Name;
}

/// <summary>Predefined task templates tailored to a Fachinformatiker apprenticeship.</summary>
public static class TaskTemplates
{
    public static IReadOnlyList<TaskTemplate> All { get; } = new List<TaskTemplate>
    {
        new("Berichtsheft schreiben", "Berichtsheft schreiben", "Ausbildung", TaskSource.Arbeit, Priority.High, 30, 5),
        new("Prüfung vorbereiten", "Prüfung vorbereiten", "Lernen", TaskSource.Schule, Priority.High, 90, 7),
        new("Ticket dokumentieren", "Ticket dokumentieren", "Arbeit", TaskSource.Arbeit, Priority.Medium, 30, 1),
        new("Hausaufgabe erledigen", "Hausaufgabe erledigen", "Berufsschule", TaskSource.Schule, Priority.Medium, 45, 3),
        new("Wochenplanung machen", "Wochenplanung machen", "Organisation", TaskSource.Privat, Priority.Low, 20, 0),
    };
}
