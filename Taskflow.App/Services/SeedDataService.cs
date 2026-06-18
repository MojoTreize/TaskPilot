using System;
using System.Linq;
using Taskflow.App.Data;
using Taskflow.App.Models;

namespace Taskflow.App.Services;

/// <summary>
/// Ensures the database exists and inserts example data on first launch so the app
/// is immediately usable. Sample data targets a "Fachinformatiker Anwendungsentwicklung"
/// trainee at Aareon.
/// </summary>
public class SeedDataService
{
    /// <summary>Creates the database (if missing) and seeds example data when it is empty.</summary>
    public void EnsureSeeded()
    {
        new DatabaseInitializer().Initialize();

        using var db = new AppDbContext();

        var alreadySeeded = db.Tasks.Any() || db.Notes.Any() || db.Grades.Any()
                            || db.Reports.Any() || db.TrainingProfiles.Any();
        if (alreadySeeded) return;

        var today = DateTime.Today;

        db.Tasks.AddRange(
            new TaskItem
            {
                Title = "LF8 Datenbank-Aufgabe abschließen",
                Description = "Normalisierung der Beispieldatenbank bis zur 3. Normalform durchführen.",
                Category = "Berufsschule",
                Priority = Priority.High,
                Status = TaskItemStatus.InProgress,
                Source = TaskSource.Schule,
                EstimatedMinutes = 90,
                DueDate = today.AddDays(2)
            },
            new TaskItem
            {
                Title = "Bugfix im Kundenportal testen",
                Description = "Korrektur der Validierung im Anmeldeformular im Testsystem prüfen.",
                Category = "Arbeit",
                Priority = Priority.Urgent,
                Status = TaskItemStatus.Open,
                Source = TaskSource.Arbeit,
                EstimatedMinutes = 45,
                DueDate = today.AddDays(-1)
            },
            new TaskItem
            {
                Title = "Daily-Stand-up vorbereiten",
                Description = "Kurzen Status zu den aktuellen Tickets notieren.",
                Category = "Arbeit",
                Priority = Priority.Medium,
                Status = TaskItemStatus.Open,
                Source = TaskSource.Arbeit,
                EstimatedMinutes = 15,
                DueDate = today
            },
            new TaskItem
            {
                Title = "C#-Übung: LINQ wiederholen",
                Description = "Übungen zu Where, Select und GroupBy noch einmal durchgehen.",
                Category = "C#",
                Priority = Priority.Medium,
                Status = TaskItemStatus.Open,
                Source = TaskSource.Privat,
                EstimatedMinutes = 60,
                DueDate = today.AddDays(5)
            });

        db.Notes.AddRange(
            new Note
            {
                Title = "Git-Befehle Spickzettel",
                Content = "git status, git add ., git commit -m \"...\", git push, git pull, git checkout -b feature/...",
                Category = "C#",
                Tags = "git, versionierung, tools",
                IsPinned = true,
                IsFavorite = true
            },
            new Note
            {
                Title = "SQL JOIN-Arten",
                Content = "INNER JOIN, LEFT JOIN, RIGHT JOIN, FULL OUTER JOIN – Unterschiede und Beispiele notiert.",
                Category = "Datenbanken",
                Tags = "sql, joins, datenbanken",
                IsFavorite = true
            });

        db.RevisionItems.AddRange(
            new RevisionItem
            {
                Subject = "Datenbanken",
                Topic = "Normalisierung (1.–3. NF)",
                Description = "Funktionale Abhängigkeiten und Normalformen sicher beherrschen.",
                Difficulty = Difficulty.Medium,
                Status = RevisionStatus.InProgress,
                ConfidenceLevel = 3,
                PlannedDate = today.AddDays(3),
                NextReviewAt = today.AddDays(2),
                ExamDate = today.AddDays(10)
            },
            new RevisionItem
            {
                Subject = "GIT",
                Topic = "Objektorientierung in C#",
                Description = "Vererbung, Interfaces und Polymorphie wiederholen.",
                Difficulty = Difficulty.Hard,
                Status = RevisionStatus.Open,
                ConfidenceLevel = 2,
                PlannedDate = today.AddDays(6),
                NextReviewAt = today.AddDays(1),
                ExamDate = today.AddDays(12)
            });

        var monday = StartOfWeek(today.AddDays(-7));
        db.Reports.Add(new ReportEntry
        {
            CalendarWeek = System.Globalization.ISOWeek.GetWeekOfYear(monday),
            Year = monday.Year,
            FromDate = monday,
            ToDate = monday.AddDays(4),
            CompanyTopics = "Mitarbeit im Entwicklungsteam, Einarbeitung in das bestehende C#-Projekt",
            SchoolTopics = "Datenbankmodellierung und SQL-Abfragen im Fach Datenbanken",
            Activities = "Behebung eines Fehlers im Anmeldeformular, Code-Review mit dem Ausbilder",
            Learned = "Umgang mit Git im Team und das Schreiben sauberer SQL-Abfragen",
            Problems = "Verständnis komplexer JOINs, gelöst durch Recherche und Rücksprache",
            Status = ReportStatus.Ready
        });

        db.Grades.AddRange(
            new GradeEntry { Subject = "Datenbanken", Grade = 2.0, Weight = 2.0, Description = "Klausur Normalisierung", Type = GradeType.Exam, Date = today.AddDays(-20) },
            new GradeEntry { Subject = "Datenbanken", Grade = 1.7, Weight = 1.0, Description = "SQL-Test", Type = GradeType.Test, Date = today.AddDays(-8) },
            new GradeEntry { Subject = "C#", Grade = 1.3, Weight = 2.0, Description = "Projektarbeit Konsolen-App", Type = GradeType.Project, Date = today.AddDays(-15) },
            new GradeEntry { Subject = "Englisch", Grade = 3.0, Weight = 1.0, Description = "Vokabeltest", Type = GradeType.Test, Date = today.AddDays(-12) },
            new GradeEntry { Subject = "Deutsch", Grade = 2.3, Weight = 1.0, Description = "Präsentation", Type = GradeType.Presentation, Date = today.AddDays(-5) },
            new GradeEntry { Subject = "Politik", Grade = 4.3, Weight = 1.0, Description = "Mitarbeit", Type = GradeType.Participation, Date = today.AddDays(-3) });

        db.TrainingProfiles.Add(new TrainingProfile
        {
            DisplayName = "Azubi",
            CompanyName = "Aareon Deutschland GmbH",
            SchoolName = "Robert-Bosch-Berufskolleg Dortmund",
            ClassName = "ITU6",
            InstructorName = "Herr Mustermann",
            HrContact = "ausbildung@aareon.com",
            WorkDays = "Mittwoch, Donnerstag, Freitag",
            SchoolDays = "Montag, Dienstag",
            BerufsschuleDays = "Montag, Dienstag",
            MainSubjects = "STD, GIT, EVP, Englisch, Deutsch, Politik",
            PersonalGoals = "Ausbildung mit gutem Ergebnis abschließen und sichere C#-Kenntnisse aufbauen.",
            StartDate = new DateTime(today.Year - 1, 8, 1),
            EndDate = new DateTime(today.Year + 2, 7, 31),
            ProbezeitEndDate = new DateTime(today.Year - 1, 11, 1),
            VacationDaysTotal = 30,
            VacationDaysUsed = 8,
            ImportantLinks = "Aareon Lernplattform: https://lernen.aareon.com\nMoodle Berufskolleg: https://moodle.rbb-dortmund.de\nIHK Dortmund: https://www.dortmund.ihk24.de"
        });

        db.SubjectTargets.AddRange(
            new SubjectTarget { Subject = "Datenbanken", TargetGrade = 1.5 },
            new SubjectTarget { Subject = "C#", TargetGrade = 1.5 },
            new SubjectTarget { Subject = "Politik", TargetGrade = 3.0 });

        db.Flashcards.AddRange(
            new Flashcard
            {
                Question = "Was beschreibt die 1. Normalform?",
                Answer = "Alle Attribute sind atomar (unteilbar); es gibt keine mehrwertigen Attribute.",
                Subject = "Datenbanken",
                Topic = "Normalisierung"
            },
            new Flashcard
            {
                Question = "Wofür steht der SQL-Befehl JOIN?",
                Answer = "Zum Verknüpfen von Datensätzen aus zwei oder mehr Tabellen anhand einer Bedingung.",
                Subject = "Datenbanken",
                Topic = "SQL"
            },
            new Flashcard
            {
                Question = "Was ist Polymorphie in der OOP?",
                Answer = "Die Fähigkeit, dass dieselbe Methode je nach konkretem Objekttyp unterschiedlich ausgeführt wird.",
                Subject = "C#",
                Topic = "Objektorientierung"
            });

        db.Settings.Add(new AppSetting { Key = "DisplayName", Value = "Azubi" });

        db.SaveChanges();
    }

    private static DateTime StartOfWeek(DateTime date)
    {
        int diff = (7 + (date.DayOfWeek - DayOfWeek.Monday)) % 7;
        return date.AddDays(-diff).Date;
    }
}
