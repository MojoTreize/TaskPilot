using System.Windows;
using System.Windows.Controls;
using Taskflow.App.Services;
using Taskflow.App.ViewModels;

namespace Taskflow.App;

/// <summary>Interaction logic for MainWindow.xaml.</summary>
public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void OnSearchResultClick(object sender, RoutedEventArgs e)
    {
        if (sender is ListBoxItem { DataContext: SearchResult result }
            && DataContext is MainViewModel vm
            && vm.OpenSearchResultCommand.CanExecute(result))
        {
            vm.OpenSearchResultCommand.Execute(result);
        }
    }
}