using System.Windows;
using Taskflow.App.Services;
using Taskflow.App.ViewModels;

namespace Taskflow.App;

/// <summary>Interaction logic for App.xaml. Acts as the application's startup composition root.</summary>
public partial class App : Application
{
    public static ServiceLocator Services { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        Services = new ServiceLocator();

        // Create the database (if needed) and seed example data on first launch.
        Services.Seed.EnsureSeeded();

        // Apply the saved theme (defaults to light).
        Services.Theme.Initialize();

        var mainViewModel = new MainViewModel(Services);
        var window = new MainWindow { DataContext = mainViewModel };
        window.Show();
    }
}

