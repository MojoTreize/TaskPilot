using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows.Input;
using Microsoft.Win32;
using Taskflow.App.Data;
using Taskflow.App.Helpers;
using Taskflow.App.Services;

namespace Taskflow.App.ViewModels;

/// <summary>A selectable accent colour shown as a swatch in the settings page.</summary>
public record AccentOption(string Name, string Hex);

/// <summary>View model for the Einstellungen page.</summary>
public class SettingsViewModel : BaseViewModel
{
    private readonly ServiceLocator _services;
    private readonly Action _onProfileChanged;
    private string _displayName;
    private string _selectedTheme;
    private AccentOption _selectedAccent;

    public SettingsViewModel(ServiceLocator services, Action onProfileChanged)
    {
        _services = services;
        _onProfileChanged = onProfileChanged;
        _displayName = services.Settings.GetDisplayName();
        _selectedTheme = services.Theme.CurrentTheme == ThemeService.Dark ? "Dunkel" : "Hell";
        _selectedAccent = Accents.FirstOrDefault(a =>
            string.Equals(a.Hex, services.Theme.CurrentAccent, StringComparison.OrdinalIgnoreCase))
            ?? Accents[0];

        SaveNameCommand = new RelayCommand(SaveName);
        BackupCommand = new RelayCommand(CreateBackup);
        ResetCommand = new RelayCommand(ResetData);
        ExportJsonCommand = new RelayCommand(ExportJson);
        ImportJsonCommand = new RelayCommand(ImportJson);
        OpenDatabaseFolderCommand = new RelayCommand(OpenDatabaseFolder);
    }

    public IReadOnlyList<string> Themes { get; } = new[] { "Hell", "Dunkel" };

    public IReadOnlyList<AccentOption> Accents { get; } = new[]
    {
        new AccentOption("Blau", "#FF2563EB"),
        new AccentOption("Indigo", "#FF4F46E5"),
        new AccentOption("Violett", "#FF7C3AED"),
        new AccentOption("Türkis", "#FF0D9488"),
        new AccentOption("Grün", "#FF16A34A"),
        new AccentOption("Orange", "#FFEA580C"),
        new AccentOption("Rosa", "#FFDB2777"),
    };

    public ICommand SaveNameCommand { get; }
    public ICommand BackupCommand { get; }
    public ICommand ResetCommand { get; }
    public ICommand ExportJsonCommand { get; }
    public ICommand ImportJsonCommand { get; }
    public ICommand OpenDatabaseFolderCommand { get; }

    public string DatabasePath => AppPaths.DatabaseFile;

    public string AppVersion => Assembly.GetExecutingAssembly().GetName().Version?.ToString() ?? "1.0.0";

    public string DisplayName
    {
        get => _displayName;
        set => SetProperty(ref _displayName, value);
    }

    public string SelectedTheme
    {
        get => _selectedTheme;
        set
        {
            if (SetProperty(ref _selectedTheme, value))
            {
                _services.Theme.ApplyTheme(value == "Dunkel" ? ThemeService.Dark : ThemeService.Light);
            }
        }
    }

    public AccentOption SelectedAccent
    {
        get => _selectedAccent;
        set
        {
            if (SetProperty(ref _selectedAccent, value) && value is not null)
            {
                _services.Theme.ApplyAccent(value.Hex);
            }
        }
    }

    private void SaveName()
    {
        _services.Settings.Set(SettingsService.DisplayNameKey, DisplayName);
        _onProfileChanged();
        _services.Dialogs.ShowInfo("Der Anzeigename wurde gespeichert.");
    }

    private void CreateBackup()
    {
        try
        {
            var path = _services.Backup.CreateBackup();
            _services.Dialogs.ShowInfo($"Sicherung erstellt:\n{path}");
        }
        catch (Exception ex)
        {
            _services.Dialogs.ShowError($"Sicherung fehlgeschlagen: {ex.Message}");
        }
    }

    private void ExportJson()
    {
        var dialog = new SaveFileDialog
        {
            Filter = "JSON-Datei (*.json)|*.json",
            FileName = $"taskflow_export_{DateTime.Now:yyyyMMdd_HHmmss}.json"
        };
        if (dialog.ShowDialog() != true) return;

        try
        {
            _services.DataTransfer.ExportJson(dialog.FileName);
            _services.Dialogs.ShowInfo("Alle Daten wurden als JSON-Datei exportiert.");
        }
        catch (Exception ex)
        {
            _services.Dialogs.ShowError($"Export fehlgeschlagen: {ex.Message}");
        }
    }

    private void ImportJson()
    {
        if (!_services.Dialogs.Confirm(
                "Beim Import werden ALLE aktuellen Daten ersetzt. Es wird empfohlen, vorher eine Sicherung zu erstellen. Fortfahren?",
                "Daten importieren"))
        {
            return;
        }

        var dialog = new OpenFileDialog
        {
            Filter = "JSON-Datei (*.json)|*.json"
        };
        if (dialog.ShowDialog() != true) return;

        try
        {
            _services.DataTransfer.ImportJson(dialog.FileName);
            DisplayName = _services.Settings.GetDisplayName();
            _onProfileChanged();
            _services.Dialogs.ShowInfo("Die Daten wurden importiert. Bitte wechsle die Seite, um sie zu sehen.");
        }
        catch (Exception ex)
        {
            _services.Dialogs.ShowError($"Import fehlgeschlagen: {ex.Message}");
        }
    }

    private void OpenDatabaseFolder()
    {
        try
        {
            var folder = AppPaths.AppDataFolder;
            System.IO.Directory.CreateDirectory(folder);
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = folder,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            _services.Dialogs.ShowError($"Ordner konnte nicht geöffnet werden: {ex.Message}");
        }
    }

    private void ResetData()
    {
        if (!_services.Dialogs.Confirm(
                "Möchtest du wirklich ALLE Daten zurücksetzen? Es wird empfohlen, vorher eine Sicherung zu erstellen. Dieser Vorgang kann nicht rückgängig gemacht werden.",
                "Daten zurücksetzen"))
        {
            return;
        }

        if (!_services.Dialogs.Confirm(
                "Letzte Bestätigung: Alle Aufgaben, Notizen, Berichtshefte, Noten und Profildaten werden unwiderruflich gelöscht und durch Beispieldaten ersetzt. Wirklich fortfahren?",
                "Wirklich zurücksetzen?"))
        {
            return;
        }

        try
        {
            using (var db = new AppDbContext())
            {
                db.Tasks.RemoveRange(db.Tasks);
                db.Notes.RemoveRange(db.Notes);
                db.RevisionItems.RemoveRange(db.RevisionItems);
                db.Reports.RemoveRange(db.Reports);
                db.Grades.RemoveRange(db.Grades);
                db.TrainingProfiles.RemoveRange(db.TrainingProfiles);
                db.Flashcards.RemoveRange(db.Flashcards);
                db.SubjectTargets.RemoveRange(db.SubjectTargets);
                db.Settings.RemoveRange(db.Settings.Where(s => s.Key == SettingsService.DisplayNameKey));
                db.SaveChanges();
            }

            _services.Seed.EnsureSeeded();
            DisplayName = _services.Settings.GetDisplayName();
            _onProfileChanged();
            _services.Dialogs.ShowInfo("Die Daten wurden zurückgesetzt. Bitte wechsle die Seite, um die neuen Beispieldaten zu sehen.");
        }
        catch (Exception ex)
        {
            _services.Dialogs.ShowError($"Zurücksetzen fehlgeschlagen: {ex.Message}");
        }
    }
}
