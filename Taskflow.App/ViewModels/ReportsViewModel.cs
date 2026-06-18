using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using Microsoft.Win32;
using Taskflow.App.Helpers;
using Taskflow.App.Models;
using Taskflow.App.Services;
using Taskflow.App.ViewModels.Editors;
using Taskflow.App.Views.Editors;

namespace Taskflow.App.ViewModels;

/// <summary>View model for the Berichtshefte page including report text generation and export.</summary>
public class ReportsViewModel : BaseViewModel
{
    private readonly ServiceLocator _services;
    private List<ReportEntry> _all = new();
    private ReportEntry? _selected;
    private object? _statusFilter;
    private string _searchWeek = string.Empty;
    private string _generatedText = string.Empty;
    private ReportTemplate? _selectedTemplate;

    public ReportsViewModel(ServiceLocator services)
    {
        _services = services;
        Reports = new ObservableCollection<ReportEntry>();
        MissingWeeks = new ObservableCollection<MissingWeek>();
        Templates = ReportTemplates.All;
        StatusFilters = BuildFilter(EnumHelper.GetOptions<ReportStatus>().Select(o => (object)o));

        AddCommand = new AsyncRelayCommand(AddAsync);
        EditCommand = new AsyncRelayCommand(EditAsync, () => Selected is not null);
        DeleteCommand = new AsyncRelayCommand(DeleteAsync, () => Selected is not null);
        CopyTextCommand = new RelayCommand(CopyText, () => !string.IsNullOrWhiteSpace(GeneratedText));
        ExportTxtCommand = new RelayCommand(ExportTxt, () => Selected is not null);
        ShowMissingWeeksCommand = new AsyncRelayCommand(ShowMissingWeeksAsync);
        CreateFromMissingCommand = new AsyncRelayCommand(CreateFromMissingAsync);
        GenerateFromTasksCommand = new AsyncRelayCommand(GenerateFromTasksAsync);
        GenerateFromNotebookCommand = new AsyncRelayCommand(GenerateFromNotebookAsync);
        ApplyTemplateCommand = new AsyncRelayCommand(ApplyTemplateAsync, () => Selected is not null);

        _ = LoadAsync();
    }

    public ObservableCollection<ReportEntry> Reports { get; }
    public ObservableCollection<MissingWeek> MissingWeeks { get; }
    public IReadOnlyList<ReportTemplate> Templates { get; }
    public IReadOnlyList<object> StatusFilters { get; }

    public ICommand AddCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand CopyTextCommand { get; }
    public ICommand ExportTxtCommand { get; }
    public ICommand ShowMissingWeeksCommand { get; }
    public ICommand CreateFromMissingCommand { get; }
    public ICommand GenerateFromTasksCommand { get; }
    public ICommand GenerateFromNotebookCommand { get; }
    public ICommand ApplyTemplateCommand { get; }

    public ReportTemplate? SelectedTemplate
    {
        get => _selectedTemplate;
        set => SetProperty(ref _selectedTemplate, value);
    }

    public ReportEntry? Selected
    {
        get => _selected;
        set
        {
            if (SetProperty(ref _selected, value))
            {
                GeneratedText = value is null ? string.Empty : ReportTextGenerator.Generate(value);
            }
        }
    }

    public string GeneratedText
    {
        get => _generatedText;
        private set => SetProperty(ref _generatedText, value);
    }

    public object? StatusFilter
    {
        get => _statusFilter;
        set { if (SetProperty(ref _statusFilter, value)) ApplyFilter(); }
    }

    public string SearchWeek
    {
        get => _searchWeek;
        set { if (SetProperty(ref _searchWeek, value)) ApplyFilter(); }
    }

    private async Task LoadAsync()
    {
        _all = (await _services.Reports.GetAllAsync())
            .OrderByDescending(r => r.Year)
            .ThenByDescending(r => r.CalendarWeek)
            .ToList();
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        IEnumerable<ReportEntry> query = _all;

        if (StatusFilter is EnumOption<ReportStatus> s)
            query = ReportQueries.FilterByStatus(query, s.Value);
        if (int.TryParse(SearchWeek, out var week) && week > 0)
            query = query.Where(r => r.CalendarWeek == week);

        Reports.Clear();
        foreach (var report in query) Reports.Add(report);
    }

    private async Task AddAsync()
    {
        var today = DateTime.Today;
        var model = new ReportEntry
        {
            Year = today.Year,
            CalendarWeek = System.Globalization.ISOWeek.GetWeekOfYear(today),
            FromDate = today,
            ToDate = today.AddDays(4)
        };
        var tasks = await _services.Tasks.GetAllAsync();
        if (ShowEditor("Neues Berichtsheft", model, tasks))
        {
            model.CreatedAt = DateTime.Now;
            model.UpdatedAt = DateTime.Now;
            await _services.Reports.AddAsync(model);
            await LoadAsync();
        }
    }

    private async Task EditAsync()
    {
        if (Selected is null) return;
        var copy = Clone(Selected);
        var tasks = await _services.Tasks.GetAllAsync();
        if (ShowEditor("Berichtsheft bearbeiten", copy, tasks))
        {
            copy.UpdatedAt = DateTime.Now;
            await _services.Reports.UpdateAsync(copy);
            await LoadAsync();
        }
    }

    private async Task DeleteAsync()
    {
        if (Selected is null) return;
        if (!_services.Dialogs.Confirm($"Berichtsheft \"{Selected.Label}\" wirklich löschen?")) return;
        await _services.Reports.DeleteAsync(Selected);
        await LoadAsync();
    }

    private void CopyText()
    {
        if (string.IsNullOrWhiteSpace(GeneratedText)) return;
        try
        {
            Clipboard.SetText(GeneratedText);
            _services.Dialogs.ShowInfo("Der Text wurde in die Zwischenablage kopiert.");
        }
        catch (Exception ex)
        {
            _services.Dialogs.ShowError($"Kopieren fehlgeschlagen: {ex.Message}");
        }
    }

    private void ExportTxt()
    {
        if (Selected is null) return;
        var dialog = new SaveFileDialog
        {
            Filter = "Textdatei (*.txt)|*.txt",
            FileName = $"Berichtsheft_KW{Selected.CalendarWeek}_{Selected.Year}.txt"
        };
        if (dialog.ShowDialog() == true)
        {
            try
            {
                _services.Export.ExportText(dialog.FileName, GeneratedText);
                _services.Dialogs.ShowInfo("Das Berichtsheft wurde als TXT-Datei exportiert.");
            }
            catch (Exception ex)
            {
                _services.Dialogs.ShowError($"Export fehlgeschlagen: {ex.Message}");
            }
        }
    }

    private bool ShowEditor(string title, ReportEntry model, IReadOnlyList<TaskItem> tasks)
        => _services.Dialogs.ShowEditor(title, new ReportEditorView(), new ReportEditorViewModel(model, tasks));

    private async Task ShowMissingWeeksAsync()
    {
        var profile = (await _services.TrainingProfiles.GetAllAsync()).FirstOrDefault();
        var start = profile?.StartDate;
        if (start is null)
        {
            _services.Dialogs.ShowError("Bitte zuerst ein Ausbildungs-Startdatum unter Ausbildung hinterlegen.");
            return;
        }

        var missing = MissingReportFinder.FindMissing(start.Value, DateTime.Today, _all);
        MissingWeeks.Clear();
        foreach (var week in missing) MissingWeeks.Add(week);

        if (MissingWeeks.Count == 0)
            _services.Dialogs.ShowInfo("Es fehlen keine Berichtshefte. Sehr gut!");
        else
            _services.Dialogs.ShowInfo($"{MissingWeeks.Count} fehlende Woche(n) gefunden.");
    }

    private async Task CreateFromMissingAsync(object? parameter)
    {
        if (parameter is not MissingWeek week) return;
        var model = new ReportEntry
        {
            Year = week.Year,
            CalendarWeek = week.CalendarWeek,
            FromDate = week.FromDate,
            ToDate = week.ToDate
        };
        var tasks = await _services.Tasks.GetAllAsync();
        if (ShowEditor($"Berichtsheft {week.Label}", model, tasks))
        {
            model.CreatedAt = DateTime.Now;
            model.UpdatedAt = DateTime.Now;
            await _services.Reports.AddAsync(model);
            await LoadAsync();
            await ShowMissingWeeksAsync();
        }
    }

    private async Task GenerateFromTasksAsync()
    {
        var (from, to) = CurrentWeekRange();
        var tasks = (await _services.Tasks.GetAllAsync())
            .Where(t => t.Status == TaskItemStatus.Done
                && t.DueDate.HasValue
                && t.DueDate.Value.Date >= from && t.DueDate.Value.Date <= to)
            .ToList();

        var activities = tasks.Count > 0
            ? string.Join("\n", tasks.Select(t => $"- {t.Title}"))
            : "Keine abgeschlossenen Aufgaben in dieser Woche erfasst.";

        var model = NewWeekReport(from, to);
        model.Activities = activities;
        model.CompanyTopics = "Bearbeitung der erledigten Aufgaben im Betrieb.";
        var allTasks = await _services.Tasks.GetAllAsync();
        if (ShowEditor("Berichtsheft aus Aufgaben", model, allTasks))
        {
            model.CreatedAt = DateTime.Now;
            model.UpdatedAt = DateTime.Now;
            await _services.Reports.AddAsync(model);
            await LoadAsync();
        }
    }

    private async Task GenerateFromNotebookAsync()
    {
        var (from, to) = CurrentWeekRange();
        var notes = (await _services.Notes.GetAllAsync())
            .Where(n => n.UpdatedAt.Date >= from && n.UpdatedAt.Date <= to)
            .ToList();

        var learned = notes.Count > 0
            ? string.Join("\n", notes.Select(n => $"- {n.Title}"))
            : "Keine Notizen in dieser Woche erfasst.";

        var model = NewWeekReport(from, to);
        model.Learned = learned;
        model.CompanyTopics = "Dokumentation der Inhalte aus dem Notebook.";
        var allTasks = await _services.Tasks.GetAllAsync();
        if (ShowEditor("Berichtsheft aus Notebook", model, allTasks))
        {
            model.CreatedAt = DateTime.Now;
            model.UpdatedAt = DateTime.Now;
            await _services.Reports.AddAsync(model);
            await LoadAsync();
        }
    }

    private async Task ApplyTemplateAsync()
    {
        if (Selected is null || SelectedTemplate is null) return;
        var copy = Clone(Selected);
        copy.CompanyTopics = SelectedTemplate.CompanyTopics;
        copy.SchoolTopics = SelectedTemplate.SchoolTopics;
        copy.Activities = SelectedTemplate.Activities;
        copy.Learned = SelectedTemplate.Learned;
        copy.Problems = SelectedTemplate.Problems;
        copy.UpdatedAt = DateTime.Now;
        await _services.Reports.UpdateAsync(copy);
        await LoadAsync();
        _services.Dialogs.ShowInfo($"Vorlage \"{SelectedTemplate.Name}\" angewendet.");
    }

    private static (DateTime From, DateTime To) CurrentWeekRange()
    {
        var today = DateTime.Today;
        var monday = today.AddDays(-(((int)today.DayOfWeek + 6) % 7));
        return (monday, monday.AddDays(4));
    }

    private static ReportEntry NewWeekReport(DateTime from, DateTime to) => new()
    {
        Year = System.Globalization.ISOWeek.GetYear(from),
        CalendarWeek = System.Globalization.ISOWeek.GetWeekOfYear(from),
        FromDate = from,
        ToDate = to
    };

    private static IReadOnlyList<object> BuildFilter(IEnumerable<object> options)
    {
        var list = new List<object> { "Alle" };
        list.AddRange(options);
        return list;
    }

    private static ReportEntry Clone(ReportEntry r) => new()
    {
        Id = r.Id,
        CalendarWeek = r.CalendarWeek,
        Year = r.Year,
        FromDate = r.FromDate,
        ToDate = r.ToDate,
        CompanyTopics = r.CompanyTopics,
        SchoolTopics = r.SchoolTopics,
        Activities = r.Activities,
        Learned = r.Learned,
        Problems = r.Problems,
        Status = r.Status,
        CreatedAt = r.CreatedAt,
        UpdatedAt = r.UpdatedAt
    };
}
