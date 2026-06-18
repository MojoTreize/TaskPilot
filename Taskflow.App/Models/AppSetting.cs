namespace Taskflow.App.Models;

/// <summary>A simple key/value application setting persisted in the database.</summary>
public class AppSetting
{
    public int Id { get; set; }
    public string Key { get; set; } = string.Empty;
    public string? Value { get; set; }
}
