using System.Linq;
using Taskflow.App.Data;
using Taskflow.App.Models;

namespace Taskflow.App.Services;

/// <summary>Reads and writes simple key/value application settings.</summary>
public class SettingsService
{
    public const string DisplayNameKey = "DisplayName";
    public const string LastPageKey = "LastPage";

    public string? Get(string key)
    {
        using var db = new AppDbContext();
        return db.Settings.FirstOrDefault(s => s.Key == key)?.Value;
    }

    public void Set(string key, string? value)
    {
        using var db = new AppDbContext();
        var setting = db.Settings.FirstOrDefault(s => s.Key == key);
        if (setting is null)
        {
            db.Settings.Add(new AppSetting { Key = key, Value = value });
        }
        else
        {
            setting.Value = value;
        }
        db.SaveChanges();
    }

    public string GetDisplayName() => Get(DisplayNameKey) is { Length: > 0 } name ? name : "Azubi";
}
