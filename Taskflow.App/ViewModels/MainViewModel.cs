using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Taskflow.App.Helpers;
using Taskflow.App.Services;

namespace Taskflow.App.ViewModels;

/// <summary>A single entry in the sidebar navigation.</summary>
public record NavItem(string Key, string Label, string Icon);

/// <summary>The shell view model: owns the sidebar, header, global search and the active page.</summary>
public class MainViewModel : BaseViewModel
{
    private static readonly CultureInfo De = new("de-DE");

    private readonly ServiceLocator _services;
    private NavItem? _selectedNav;
    private string _greeting = string.Empty;
    private string _todayText = string.Empty;
    private string _headerInfo = string.Empty;
    private string _userName = "Azubi";
    private string _userRole = "Auszubildende:r";
    private string _userCompany = "Aareon Deutschland GmbH";
    private bool _isSidebarExpanded = true;
    private string _searchQuery = string.Empty;
    private bool _isSearchOpen;

    public MainViewModel(ServiceLocator services)
    {
        _services = services;

        NavItems = new ObservableCollection<NavItem>
        {
            new("Dashboard", "Dashboard", "🏠"),
            new("Aufgaben", "Aufgaben", "✅"),
            new("Notebook", "Notebook", "📓"),
            new("Revision", "Revision", "📖"),
            new("Berichtshefte", "Berichtshefte", "📄"),
            new("Noten", "Noten", "🎓"),
            new("Ausbildung", "Ausbildung", "🏢"),
            new("Einstellungen", "Einstellungen", "⚙️"),
        };

        SearchResults = new ObservableCollection<SearchResult>();

        RegisterPages();

        ToggleThemeCommand = new RelayCommand(() =>
        {
            _services.Theme.ToggleTheme();
            OnPropertyChanged(nameof(ThemeButtonLabel));
        });

        ToggleSidebarCommand = new RelayCommand(() => IsSidebarExpanded = !IsSidebarExpanded);

        SearchCommand = new AsyncRelayCommand(RunSearchAsync);
        OpenSearchResultCommand = new RelayCommand(p =>
        {
            if (p is SearchResult result)
            {
                NavigateTo(result.NavKey);
                IsSearchOpen = false;
                SearchQuery = string.Empty;
                SearchResults.Clear();
            }
        });
        CloseSearchCommand = new RelayCommand(() => IsSearchOpen = false);

        UpdateGreeting();
        TodayText = DateTime.Now.ToString("dddd, d. MMMM yyyy", De);

        var lastKey = _services.Settings.Get(SettingsService.LastPageKey);
        SelectedNav = NavItems.FirstOrDefault(n => n.Key == lastKey) ?? NavItems[0];

        _ = LoadUserAndHeaderAsync();
    }

    public ObservableCollection<NavItem> NavItems { get; }
    public ObservableCollection<SearchResult> SearchResults { get; }

    public NavigationService Navigation => _services.Navigation;

    /// <summary>Exposes the toast queue so the shell can render notifications.</summary>
    public ToastService Toasts => _services.Toasts;

    public ICommand ToggleThemeCommand { get; }
    public ICommand ToggleSidebarCommand { get; }
    public ICommand SearchCommand { get; }
    public ICommand OpenSearchResultCommand { get; }
    public ICommand CloseSearchCommand { get; }

    public string ThemeButtonLabel => _services.Theme.CurrentTheme == ThemeService.Dark
        ? "☀️ Hell"
        : "🌙 Dunkel";

    public string Greeting
    {
        get => _greeting;
        private set => SetProperty(ref _greeting, value);
    }

    public string TodayText
    {
        get => _todayText;
        private set => SetProperty(ref _todayText, value);
    }

    public string HeaderInfo
    {
        get => _headerInfo;
        private set => SetProperty(ref _headerInfo, value);
    }

    public string UserName
    {
        get => _userName;
        private set { if (SetProperty(ref _userName, value)) OnPropertyChanged(nameof(UserInitial)); }
    }

    public string UserRole
    {
        get => _userRole;
        private set => SetProperty(ref _userRole, value);
    }

    public string UserCompany
    {
        get => _userCompany;
        private set => SetProperty(ref _userCompany, value);
    }

    /// <summary>First letter of the user name, shown in the sidebar avatar circle.</summary>
    public string UserInitial => string.IsNullOrWhiteSpace(UserName) ? "A" : UserName.Trim()[..1].ToUpperInvariant();

    public bool IsSidebarExpanded
    {
        get => _isSidebarExpanded;
        set
        {
            if (SetProperty(ref _isSidebarExpanded, value))
            {
                OnPropertyChanged(nameof(SidebarColumnWidth));
                OnPropertyChanged(nameof(SidebarToggleIcon));
            }
        }
    }

    public GridLength SidebarColumnWidth => new(IsSidebarExpanded ? 240 : 70);

    public string SidebarToggleIcon => IsSidebarExpanded ? "⟨" : "☰";

    public string SearchQuery
    {
        get => _searchQuery;
        set => SetProperty(ref _searchQuery, value);
    }

    public bool IsSearchOpen
    {
        get => _isSearchOpen;
        set => SetProperty(ref _isSearchOpen, value);
    }

    public NavItem? SelectedNav
    {
        get => _selectedNav;
        set
        {
            if (SetProperty(ref _selectedNav, value) && value is not null)
            {
                _services.Navigation.NavigateTo(value.Key);
                _services.Settings.Set(SettingsService.LastPageKey, value.Key);
            }
        }
    }

    /// <summary>Allows pages (e.g. the dashboard shortcuts) to switch the active page.</summary>
    public void NavigateTo(string key)
    {
        foreach (var item in NavItems)
        {
            if (item.Key == key)
            {
                SelectedNav = item;
                return;
            }
        }
    }

    public void UpdateGreeting()
    {
        var name = _services.Settings.GetDisplayName();
        var hour = DateTime.Now.Hour;
        var part = hour < 11 ? "Guten Morgen" : hour < 18 ? "Hallo" : "Guten Abend";
        Greeting = $"{part}, {name}!";
        UserName = name;
        _ = LoadUserAndHeaderAsync();
    }

    private async Task LoadUserAndHeaderAsync()
    {
        var profiles = await _services.TrainingProfiles.GetAllAsync();
        var profile = profiles.FirstOrDefault();
        if (profile is not null)
        {
            if (!string.IsNullOrWhiteSpace(profile.CompanyName)) UserCompany = profile.CompanyName!;
            UserRole = string.IsNullOrWhiteSpace(profile.ClassName)
                ? "Auszubildende:r"
                : $"Azubi · {profile.ClassName}";
        }

        var tasks = await _services.Tasks.GetAllAsync();
        var dueToday = TaskQueries.GetDueToday(tasks).Count;
        var overdue = TaskQueries.GetOverdue(tasks).Count;

        if (overdue > 0)
            HeaderInfo = overdue == 1 ? "1 überfällige Aufgabe" : $"{overdue} überfällige Aufgaben";
        else if (dueToday > 0)
            HeaderInfo = dueToday == 1 ? "1 Aufgabe heute fällig" : $"{dueToday} Aufgaben heute fällig";
        else
            HeaderInfo = "Keine fälligen Aufgaben heute 🎉";
    }

    private async Task RunSearchAsync()
    {
        SearchResults.Clear();
        if (string.IsNullOrWhiteSpace(SearchQuery))
        {
            IsSearchOpen = false;
            return;
        }

        var tasks = await _services.Tasks.GetAllAsync();
        var notes = await _services.Notes.GetAllAsync();
        var revisions = await _services.RevisionItems.GetAllAsync();
        var reports = await _services.Reports.GetAllAsync();
        var grades = await _services.Grades.GetAllAsync();

        var results = SearchEngine.Search(SearchQuery, tasks, notes, revisions, reports, grades);
        foreach (var result in results.Take(30))
        {
            SearchResults.Add(result);
        }

        IsSearchOpen = true;
    }

    private void RegisterPages()
    {
        var nav = _services.Navigation;
        nav.Register("Dashboard", () => new DashboardViewModel(_services, NavigateTo));
        nav.Register("Aufgaben", () => new TasksViewModel(_services));
        nav.Register("Notebook", () => new NotebookViewModel(_services));
        nav.Register("Revision", () => new RevisionViewModel(_services));
        nav.Register("Berichtshefte", () => new ReportsViewModel(_services));
        nav.Register("Noten", () => new GradesViewModel(_services));
        nav.Register("Ausbildung", () => new TrainingViewModel(_services));
        nav.Register("Einstellungen", () => new SettingsViewModel(_services, UpdateGreeting));
    }
}
