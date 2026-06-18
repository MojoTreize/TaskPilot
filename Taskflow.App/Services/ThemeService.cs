using System;
using System.Linq;
using System.Windows;
using System.Windows.Media;
using Microsoft.EntityFrameworkCore;
using Taskflow.App.Data;
using Taskflow.App.Models;

namespace Taskflow.App.Services;

/// <summary>Switches between the light and dark theme resource dictionaries and persists the choice.</summary>
public class ThemeService
{
    public const string ThemeSettingKey = "Theme";
    public const string AccentSettingKey = "AccentColor";
    public const string Light = "Light";
    public const string Dark = "Dark";

    /// <summary>The default accent (matches the light theme primary colour).</summary>
    public const string DefaultAccent = "#FF2563EB";

    public string CurrentTheme { get; private set; } = Light;
    public string CurrentAccent { get; private set; } = DefaultAccent;

    /// <summary>Loads the saved theme and accent colour from the database and applies them.</summary>
    public void Initialize()
    {
        using var db = new AppDbContext();
        var savedTheme = db.Settings.FirstOrDefault(s => s.Key == ThemeSettingKey)?.Value;
        ApplyTheme(string.IsNullOrWhiteSpace(savedTheme) ? Light : savedTheme, persist: false);

        var savedAccent = db.Settings.FirstOrDefault(s => s.Key == AccentSettingKey)?.Value;
        if (!string.IsNullOrWhiteSpace(savedAccent))
        {
            ApplyAccent(savedAccent, persist: false);
        }
    }

    public void ToggleTheme() => ApplyTheme(CurrentTheme == Light ? Dark : Light);

    /// <summary>Applies the given theme by swapping the merged theme dictionary.</summary>
    public void ApplyTheme(string theme, bool persist = true)
    {
        theme = theme == Dark ? Dark : Light;
        CurrentTheme = theme;

        var dictionaries = Application.Current.Resources.MergedDictionaries;
        var existing = dictionaries
            .FirstOrDefault(d => d.Source != null && d.Source.OriginalString.Contains("Theme.xaml"));
        if (existing != null)
        {
            dictionaries.Remove(existing);
        }

        var uri = new Uri($"/Taskflow.App;component/Resources/{theme}Theme.xaml", UriKind.Relative);
        dictionaries.Insert(0, new ResourceDictionary { Source = uri });

        if (persist)
        {
            SaveSetting(ThemeSettingKey, theme);
        }
    }

    /// <summary>Overrides the primary/accent brushes at the application level so the choice
    /// survives theme switches.</summary>
    public void ApplyAccent(string colorHex, bool persist = true)
    {
        if (string.IsNullOrWhiteSpace(colorHex)) return;

        Color color;
        try
        {
            color = (Color)ColorConverter.ConvertFromString(colorHex);
        }
        catch
        {
            return;
        }

        CurrentAccent = colorHex;
        var resources = Application.Current.Resources;
        resources["PrimaryBrush"] = new SolidColorBrush(color);
        resources["PrimaryHoverBrush"] = new SolidColorBrush(Darken(color, 0.85));

        if (persist)
        {
            SaveSetting(AccentSettingKey, colorHex);
        }
    }

    private static Color Darken(Color color, double factor) => Color.FromArgb(
        color.A,
        (byte)(color.R * factor),
        (byte)(color.G * factor),
        (byte)(color.B * factor));

    private static void SaveSetting(string key, string value)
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
}
