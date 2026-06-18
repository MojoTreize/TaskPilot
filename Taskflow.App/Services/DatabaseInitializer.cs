using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Taskflow.App.Data;

namespace Taskflow.App.Services;

/// <summary>
/// Creates the database and performs lightweight, idempotent schema upgrades for
/// existing databases (added columns and new tables) without losing any data.
/// This replaces the need for full EF Core migrations in this desktop app while
/// still letting older databases pick up new model fields.
/// </summary>
public class DatabaseInitializer
{
    /// <summary>Ensures the database exists and is upgraded to the current schema.</summary>
    public void Initialize()
    {
        using var db = new AppDbContext();
        db.Database.EnsureCreated();

        var connection = (SqliteConnection)db.Database.GetDbConnection();
        connection.Open();

        // New columns on existing tables (safe to run repeatedly).
        AddColumnIfMissing(connection, "Tasks", "Source", "INTEGER NOT NULL DEFAULT 1");
        AddColumnIfMissing(connection, "Tasks", "EstimatedMinutes", "INTEGER NULL");

        AddColumnIfMissing(connection, "Notes", "IsFavorite", "INTEGER NOT NULL DEFAULT 0");
        AddColumnIfMissing(connection, "Notes", "IsPinned", "INTEGER NOT NULL DEFAULT 0");

        AddColumnIfMissing(connection, "RevisionItems", "ConfidenceLevel", "INTEGER NOT NULL DEFAULT 3");
        AddColumnIfMissing(connection, "RevisionItems", "LastReviewedAt", "TEXT NULL");
        AddColumnIfMissing(connection, "RevisionItems", "NextReviewAt", "TEXT NULL");

        AddColumnIfMissing(connection, "TrainingProfiles", "StartDate", "TEXT NULL");
        AddColumnIfMissing(connection, "TrainingProfiles", "EndDate", "TEXT NULL");
        AddColumnIfMissing(connection, "TrainingProfiles", "ProbezeitEndDate", "TEXT NULL");
        AddColumnIfMissing(connection, "TrainingProfiles", "VacationDaysTotal", "INTEGER NOT NULL DEFAULT 0");
        AddColumnIfMissing(connection, "TrainingProfiles", "VacationDaysUsed", "INTEGER NOT NULL DEFAULT 0");
        AddColumnIfMissing(connection, "TrainingProfiles", "BerufsschuleDays", "TEXT NULL");
        AddColumnIfMissing(connection, "TrainingProfiles", "ImportantLinks", "TEXT NULL");

        // New tables for existing databases (EnsureCreated only creates them for brand-new files).
        Execute(connection,
            @"CREATE TABLE IF NOT EXISTS ""Flashcards"" (
                ""Id"" INTEGER NOT NULL CONSTRAINT ""PK_Flashcards"" PRIMARY KEY AUTOINCREMENT,
                ""Question"" TEXT NOT NULL,
                ""Answer"" TEXT NOT NULL,
                ""Subject"" TEXT NULL,
                ""Topic"" TEXT NULL,
                ""RevisionItemId"" INTEGER NULL,
                ""CreatedAt"" TEXT NOT NULL,
                ""UpdatedAt"" TEXT NOT NULL);");

        Execute(connection,
            @"CREATE TABLE IF NOT EXISTS ""SubjectTargets"" (
                ""Id"" INTEGER NOT NULL CONSTRAINT ""PK_SubjectTargets"" PRIMARY KEY AUTOINCREMENT,
                ""Subject"" TEXT NOT NULL,
                ""TargetGrade"" REAL NOT NULL,
                ""CreatedAt"" TEXT NOT NULL,
                ""UpdatedAt"" TEXT NOT NULL);");
    }

    private static void AddColumnIfMissing(SqliteConnection connection, string table, string column, string definition)
    {
        if (GetColumns(connection, table).Contains(column)) return;
        Execute(connection, $"ALTER TABLE \"{table}\" ADD COLUMN \"{column}\" {definition};");
    }

    private static HashSet<string> GetColumns(SqliteConnection connection, string table)
    {
        var columns = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        using var command = connection.CreateCommand();
        command.CommandText = $"PRAGMA table_info(\"{table}\");";
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            columns.Add(reader.GetString(1));
        }
        return columns;
    }

    private static void Execute(SqliteConnection connection, string sql)
    {
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        command.ExecuteNonQuery();
    }
}
