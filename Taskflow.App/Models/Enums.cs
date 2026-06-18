using System.ComponentModel;

namespace Taskflow.App.Models;

/// <summary>Priority level of a task. UI labels are German via the Description attribute.</summary>
public enum Priority
{
    [Description("Niedrig")] Low,
    [Description("Mittel")] Medium,
    [Description("Hoch")] High,
    [Description("Dringend")] Urgent
}

/// <summary>Lifecycle status of a task. Named TaskItemStatus to avoid clashing with System.Threading.Tasks.TaskStatus.</summary>
public enum TaskItemStatus
{
    [Description("Offen")] Open,
    [Description("In Bearbeitung")] InProgress,
    [Description("Erledigt")] Done
}

/// <summary>Difficulty of a revision topic.</summary>
public enum Difficulty
{
    [Description("Einfach")] Easy,
    [Description("Mittel")] Medium,
    [Description("Schwer")] Hard
}

/// <summary>Status of a revision topic.</summary>
public enum RevisionStatus
{
    [Description("Offen")] Open,
    [Description("In Bearbeitung")] InProgress,
    [Description("Wiederholen")] Repeat,
    [Description("Erledigt")] Done
}

/// <summary>Status of a weekly report (Berichtsheft).</summary>
public enum ReportStatus
{
    [Description("Entwurf")] Draft,
    [Description("Fertig")] Ready,
    [Description("Eingereicht")] Submitted,
    [Description("Abgelehnt")] Rejected
}

/// <summary>Type of a grade entry.</summary>
public enum GradeType
{
    [Description("Klausur")] Exam,
    [Description("Test")] Test,
    [Description("Präsentation")] Presentation,
    [Description("Mitarbeit")] Participation,
    [Description("Projekt")] Project,
    [Description("Sonstiges")] Other
}

/// <summary>Where a task originates from. UI labels are German via the Description attribute.</summary>
public enum TaskSource
{
    [Description("Schule")] Schule,
    [Description("Arbeit")] Arbeit,
    [Description("Privat")] Privat
}
