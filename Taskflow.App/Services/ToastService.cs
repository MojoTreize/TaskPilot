using System;
using System.Collections.ObjectModel;
using System.Windows.Media;
using System.Windows.Threading;
using Taskflow.App.Models;

namespace Taskflow.App.Services;

/// <summary>
/// Shows lightweight, non-blocking toast notifications. The UI binds to <see cref="Messages"/>;
/// each toast auto-dismisses after a few seconds.
/// </summary>
public class ToastService
{
    private static readonly Color SuccessColor = (Color)ColorConverter.ConvertFromString("#16A34A");
    private static readonly Color ErrorColor = (Color)ColorConverter.ConvertFromString("#DC2626");

    public ObservableCollection<ToastMessage> Messages { get; } = new();

    public void Info(string message) => Show(message, SuccessColor);

    public void Error(string message) => Show(message, ErrorColor);

    private void Show(string message, Color color)
    {
        var toast = new ToastMessage
        {
            Message = message,
            Accent = new SolidColorBrush(color)
        };
        Messages.Add(toast);

        var timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(4.5) };
        timer.Tick += (_, _) =>
        {
            timer.Stop();
            Messages.Remove(toast);
        };
        timer.Start();
    }
}
