using System.Collections.Generic;

namespace Taskflow.App.Services;

/// <summary>A predefined text template for a weekly report (Berichtsheft).</summary>
public record ReportTemplate(
    string Name,
    string CompanyTopics,
    string SchoolTopics,
    string Activities,
    string Learned,
    string Problems)
{
    public override string ToString() => Name;
}

/// <summary>Predefined Berichtsheft templates for common types of weeks.</summary>
public static class ReportTemplates
{
    public static IReadOnlyList<ReportTemplate> All { get; } = new List<ReportTemplate>
    {
        new("Arbeitswoche",
            "Mitarbeit im Entwicklungsteam, Bearbeitung von Tickets und Teilnahme an Daily-Stand-ups.",
            "Kein Berufsschulunterricht in dieser Woche.",
            "Umsetzung kleinerer Features, Code-Reviews und Tests im bestehenden C#-Projekt.",
            "Vertiefung im Umgang mit der bestehenden Codebasis und dem Ticketsystem.",
            "Keine besonderen Schwierigkeiten."),
        new("Berufsschulwoche",
            "Kein Betrieb in dieser Woche.",
            "Unterricht in den Lernfeldern, u. a. Datenbanken und Anwendungsentwicklung.",
            "Bearbeitung von Übungsaufgaben und Vorbereitung auf anstehende Leistungsnachweise.",
            "Festigung der theoretischen Grundlagen aus den Lernfeldern.",
            "Keine besonderen Schwierigkeiten."),
        new("Home-Office-Woche",
            "Arbeit aus dem Home-Office, Abstimmung mit dem Team über Videocalls.",
            "Kein Berufsschulunterricht in dieser Woche.",
            "Selbstständige Bearbeitung zugewiesener Aufgaben und Dokumentation der Ergebnisse.",
            "Eigenständiges Arbeiten und strukturierte Selbstorganisation.",
            "Keine besonderen Schwierigkeiten."),
        new("Krankheit/Urlaub",
            "In dieser Woche war ich abwesend (Urlaub/Krankheit).",
            "Kein Berufsschulunterricht bzw. abwesend.",
            "Keine Tätigkeiten aufgrund der Abwesenheit.",
            "—",
            "—"),
        new("Projektarbeit",
            "Mitarbeit an einem Projekt: Analyse, Umsetzung und Test einzelner Komponenten.",
            "Begleitender Unterricht zu Projektmanagement und Anwendungsentwicklung.",
            "Konzeption und Implementierung von Teilfunktionen sowie Dokumentation.",
            "Strukturiertes Vorgehen in einem Projekt und Zusammenarbeit im Team.",
            "Abstimmung von Anforderungen, gelöst durch Rücksprache im Team."),
        new("Schulung/Meeting",
            "Teilnahme an internen Schulungen und Meetings sowie Wissensaustausch im Team.",
            "Kein Berufsschulunterricht in dieser Woche.",
            "Mitschrift und Nachbereitung der Schulungsinhalte.",
            "Neue fachliche Inhalte aus der Schulung und Einblick in interne Abläufe.",
            "Keine besonderen Schwierigkeiten."),
    };
}
