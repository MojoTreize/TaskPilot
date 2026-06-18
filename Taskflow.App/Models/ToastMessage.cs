using System.Windows.Media;

namespace Taskflow.App.Models;

/// <summary>A transient on-screen notification shown in the bottom-right corner.</summary>
public class ToastMessage
{
    public string Message { get; set; } = string.Empty;

    /// <summary>Accent colour for the toast's left bar (success/error).</summary>
    public Brush Accent { get; set; } = Brushes.Gray;
}
