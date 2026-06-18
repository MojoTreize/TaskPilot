using System;
using System.IO;
using Taskflow.App.Helpers;

namespace Taskflow.App.Services;

/// <summary>Creates local backup copies of the SQLite database file.</summary>
public class BackupService
{
    /// <summary>
    /// Copies the current database to Documents/TaskflowBackups using a timestamped name.
    /// Returns the full path of the created backup file.
    /// </summary>
    public string CreateBackup()
    {
        var source = AppPaths.DatabaseFile;
        if (!File.Exists(source))
        {
            throw new FileNotFoundException("Die Datenbankdatei wurde nicht gefunden.", source);
        }

        var fileName = $"taskflow_backup_{DateTime.Now:yyyyMMdd_HHmmss}.db";
        var target = Path.Combine(AppPaths.BackupFolder, fileName);
        File.Copy(source, target, overwrite: false);
        return target;
    }
}
