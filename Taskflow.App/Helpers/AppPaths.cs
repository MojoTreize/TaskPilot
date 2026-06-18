using System;
using System.IO;

namespace Taskflow.App.Helpers;

/// <summary>Central place for all file-system paths used by the application.</summary>
public static class AppPaths
{
    /// <summary>%AppData%/Taskflow</summary>
    public static string AppDataFolder
    {
        get
        {
            var folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "Taskflow");
            Directory.CreateDirectory(folder);
            return folder;
        }
    }

    /// <summary>Full path to the SQLite database file.</summary>
    public static string DatabaseFile => Path.Combine(AppDataFolder, "taskflow.db");

    /// <summary>Documents/TaskflowBackups</summary>
    public static string BackupFolder
    {
        get
        {
            var folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                "TaskflowBackups");
            Directory.CreateDirectory(folder);
            return folder;
        }
    }
}
