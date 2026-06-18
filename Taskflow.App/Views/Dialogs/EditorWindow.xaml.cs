using System.Windows;
using Taskflow.App.ViewModels.Editors;

namespace Taskflow.App.Views.Dialogs;

/// <summary>Generic modal editor window that hosts a content control and validates on save.</summary>
public partial class EditorWindow : Window
{
    private readonly IEditor _editor;

    public string WindowTitle { get; }

    public EditorWindow(string title, FrameworkElement content, IEditor editor)
    {
        WindowTitle = title;
        InitializeComponent();
        DataContext = this;
        EditorHost.Content = content;
        content.DataContext = editor;
        _editor = editor;
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        var error = _editor.Validate();
        if (error is not null)
        {
            MessageBox.Show(error, "Eingabe prüfen", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        DialogResult = true;
    }

    private void Cancel_Click(object sender, RoutedEventArgs e) => DialogResult = false;
}
