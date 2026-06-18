using System.Windows;
using Taskflow.App.ViewModels.Editors;
using Taskflow.App.Views.Dialogs;

namespace Taskflow.App.Services;

/// <summary>Wrapper around toasts/MessageBox so view models stay free of direct UI calls.</summary>
public class DialogService
{
    private readonly ToastService _toasts;

    public DialogService(ToastService toasts)
    {
        _toasts = toasts;
    }

    /// <summary>Shows a non-blocking success toast.</summary>
    public void ShowInfo(string message, string title = "Taskflow")
        => _toasts.Info(message);

    /// <summary>Shows a non-blocking error toast.</summary>
    public void ShowError(string message, string title = "Fehler")
        => _toasts.Error(message);

    /// <summary>Shows a yes/no confirmation. Returns true when the user confirms.</summary>
    public bool Confirm(string message, string title = "Bestätigung")
        => MessageBox.Show(message, title, MessageBoxButton.YesNo, MessageBoxImage.Question)
           == MessageBoxResult.Yes;

    /// <summary>Shows a modal editor window. Returns true when the user saved valid input.</summary>
    public bool ShowEditor(string title, FrameworkElement content, IEditor editor)
    {
        var window = new EditorWindow(title, content, editor)
        {
            Owner = Application.Current.MainWindow
        };
        return window.ShowDialog() == true;
    }
}
