using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Taskflow.App.Data;
using Taskflow.App.Models;

namespace Taskflow.App.Services;

/// <summary>A full snapshot of every user-owned entity, used for JSON export/import.</summary>
public class TaskflowBackup
{
    public List<TaskItem> Tasks { get; set; } = new();
    public List<Note> Notes { get; set; } = new();
    public List<RevisionItem> RevisionItems { get; set; } = new();
    public List<ReportEntry> Reports { get; set; } = new();
    public List<GradeEntry> Grades { get; set; } = new();
    public List<TrainingProfile> TrainingProfiles { get; set; } = new();
    public List<AppSetting> Settings { get; set; } = new();
}

/// <summary>Exports and imports the complete application data as a single JSON file.</summary>
public class DataTransferService
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    /// <summary>Writes the whole database to a JSON file and returns the path.</summary>
    public string ExportJson(string path)
    {
        using var db = new AppDbContext();
        var backup = new TaskflowBackup
        {
            Tasks = db.Tasks.AsNoTracking().ToList(),
            Notes = db.Notes.AsNoTracking().ToList(),
            RevisionItems = db.RevisionItems.AsNoTracking().ToList(),
            Reports = db.Reports.AsNoTracking().ToList(),
            Grades = db.Grades.AsNoTracking().ToList(),
            TrainingProfiles = db.TrainingProfiles.AsNoTracking().ToList(),
            Settings = db.Settings.AsNoTracking().ToList()
        };

        File.WriteAllText(path, JsonSerializer.Serialize(backup, Options));
        return path;
    }

    /// <summary>Replaces all current data with the contents of the given JSON file.</summary>
    public void ImportJson(string path)
    {
        var json = File.ReadAllText(path);
        var backup = JsonSerializer.Deserialize<TaskflowBackup>(json, Options)
            ?? throw new InvalidOperationException("Die Datei konnte nicht gelesen werden.");

        using var db = new AppDbContext();

        db.Tasks.RemoveRange(db.Tasks);
        db.Notes.RemoveRange(db.Notes);
        db.RevisionItems.RemoveRange(db.RevisionItems);
        db.Reports.RemoveRange(db.Reports);
        db.Grades.RemoveRange(db.Grades);
        db.TrainingProfiles.RemoveRange(db.TrainingProfiles);
        db.Settings.RemoveRange(db.Settings);
        db.SaveChanges();

        ResetIds(backup.Tasks, t => t.Id = 0);
        ResetIds(backup.Notes, n => n.Id = 0);
        ResetIds(backup.RevisionItems, r => r.Id = 0);
        ResetIds(backup.Reports, r => r.Id = 0);
        ResetIds(backup.Grades, g => g.Id = 0);
        ResetIds(backup.TrainingProfiles, p => p.Id = 0);
        ResetIds(backup.Settings, s => s.Id = 0);

        db.Tasks.AddRange(backup.Tasks);
        db.Notes.AddRange(backup.Notes);
        db.RevisionItems.AddRange(backup.RevisionItems);
        db.Reports.AddRange(backup.Reports);
        db.Grades.AddRange(backup.Grades);
        db.TrainingProfiles.AddRange(backup.TrainingProfiles);
        db.Settings.AddRange(backup.Settings);
        db.SaveChanges();
    }

    private static void ResetIds<T>(IEnumerable<T> items, Action<T> reset)
    {
        foreach (var item in items) reset(item);
    }
}
