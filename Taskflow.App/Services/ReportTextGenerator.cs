using System;
using System.Globalization;
using System.Text;
using Taskflow.App.Models;

namespace Taskflow.App.Services;

/// <summary>
/// Generates a natural, professional German report text (Berichtsheft) for a
/// "Fachinformatiker Anwendungsentwicklung" trainee from the filled-in fields.
/// </summary>
public static class ReportTextGenerator
{
    public static string Generate(ReportEntry report)
    {
        ArgumentNullException.ThrowIfNull(report);

        var sb = new StringBuilder();
        var culture = new CultureInfo("de-DE");

        sb.AppendLine($"Wochenbericht – Kalenderwoche {report.CalendarWeek}/{report.Year}");
        sb.AppendLine($"Zeitraum: {report.FromDate.ToString("dd.MM.yyyy", culture)} bis {report.ToDate.ToString("dd.MM.yyyy", culture)}");
        sb.AppendLine();

        sb.AppendLine("In dieser Woche habe ich mich mit verschiedenen Aufgaben im Bereich " +
                      "Softwareentwicklung und Qualitätssicherung beschäftigt. Dabei lag der " +
                      "Schwerpunkt auf der Analyse von Anforderungen, der Bearbeitung technischer " +
                      "Aufgaben sowie der Dokumentation meiner Arbeitsergebnisse.");
        sb.AppendLine();

        AppendSection(sb, "Tätigkeiten im Betrieb",
            report.CompanyTopics,
            "Im Betrieb habe ich an folgenden Themen gearbeitet: {0} Dabei konnte ich meine " +
            "praktischen Kenntnisse vertiefen und einen Einblick in die betrieblichen Abläufe gewinnen.");

        AppendSection(sb, "Inhalte der Berufsschule",
            report.SchoolTopics,
            "In der Berufsschule wurden folgende Themen behandelt: {0} Die behandelten Inhalte " +
            "ergänzten meine praktische Arbeit im Betrieb sinnvoll.");

        AppendSection(sb, "Konkrete Aufgaben",
            report.Activities,
            "Im Einzelnen habe ich folgende Aufgaben bearbeitet: {0}");

        AppendSection(sb, "Gelerntes",
            report.Learned,
            "Besonders gelernt habe ich in dieser Woche: {0} Diese Erkenntnisse helfen mir, " +
            "meine fachlichen Fähigkeiten weiterzuentwickeln.");

        AppendSection(sb, "Herausforderungen",
            report.Problems,
            "Im Verlauf der Woche traten folgende Herausforderungen auf: {0} Diese konnte ich " +
            "mit Unterstützung meiner Kollegen sowie durch eigenständige Recherche lösen.");

        sb.AppendLine();
        sb.AppendLine("Insgesamt war es eine lehrreiche Woche, in der ich sowohl meine fachlichen " +
                      "als auch meine methodischen Kompetenzen weiter ausbauen konnte.");

        return sb.ToString().TrimEnd();
    }

    private static void AppendSection(StringBuilder sb, string heading, string? value, string template)
    {
        if (string.IsNullOrWhiteSpace(value)) return;

        var cleaned = value.Trim();
        if (!cleaned.EndsWith('.') && !cleaned.EndsWith('!') && !cleaned.EndsWith('?'))
        {
            cleaned += ".";
        }

        sb.AppendLine(heading + ":");
        sb.AppendLine(string.Format(template, cleaned));
        sb.AppendLine();
    }
}
