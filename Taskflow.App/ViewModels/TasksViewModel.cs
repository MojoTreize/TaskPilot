using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Taskflow.App.Helpers;
using Taskflow.App.Models;
using Taskflow.App.Services;
using Taskflow.App.ViewModels.Editors;
using Taskflow.App.Views.Editors;

namespace Taskflow.App.ViewModels;

/// <summary>View model for the Aufgaben (tasks) page with full CRUD and filtering.</summary>
public class TasksViewModel : BaseViewModel
{
    private readonly ServiceLocator _services;
    private List<TaskItem> _all = new();
    private TaskItem? _selectedTask;
    private object? _statusFilter;
    private object? _priorityFilter;
    private bool _onlyOverdue;
    private bool _onlyDueSoon;
    private bool _onlyToday;
    private string _quickTaskTitle = string.Empty;

    public TasksViewModel(ServiceLocator services)
    {
        _services = services;

        Tasks = new ObservableCollection<TaskItem>();

        StatusFilters = BuildFilter(EnumHelper.GetOptions<TaskItemStatus>().Select(o => (object)o));
        PriorityFilters = BuildFilter(EnumHelper.GetOptions<Priority>().Select(o => (object)o));
        Templates = TaskTemplates.All;

        AddCommand = new AsyncRelayCommand(AddAsync);
        EditCommand = new AsyncRelayCommand(EditAsync, () => SelectedTask is not null);
        DeleteCommand = new AsyncRelayCommand(DeleteAsync, () => SelectedTask is not null);
        CompleteCommand = new AsyncRelayCommand(CompleteAsync, () => SelectedTask is not null);
        ClearFiltersCommand = new RelayCommand(ClearFilters);
        QuickAddCommand = new AsyncRelayCommand(QuickAddAsync);
        AddFromTemplateCommand = new AsyncRelayCommand(AddFromTemplateAsync);

        _ = LoadAsync();
    }

    public ObservableCollection<TaskItem> Tasks { get; }

    public IReadOnlyList<object> StatusFilters { get; }
    public IReadOnlyList<object> PriorityFilters { get; }
    public IReadOnlyList<TaskTemplate> Templates { get; }

    public ICommand AddCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand CompleteCommand { get; }
    public ICommand ClearFiltersCommand { get; }
    public ICommand QuickAddCommand { get; }
    public ICommand AddFromTemplateCommand { get; }

    public TaskItem? SelectedTask
    {
        get => _selectedTask;
        set => SetProperty(ref _selectedTask, value);
    }

    public string QuickTaskTitle
    {
        get => _quickTaskTitle;
        set => SetProperty(ref _quickTaskTitle, value);
    }

    public object? StatusFilter
    {
        get => _statusFilter;
        set { if (SetProperty(ref _statusFilter, value)) ApplyFilter(); }
    }

    public object? PriorityFilter
    {
        get => _priorityFilter;
        set { if (SetProperty(ref _priorityFilter, value)) ApplyFilter(); }
    }

    public bool OnlyOverdue
    {
        get => _onlyOverdue;
        set { if (SetProperty(ref _onlyOverdue, value)) ApplyFilter(); }
    }

    public bool OnlyDueSoon
    {
        get => _onlyDueSoon;
        set { if (SetProperty(ref _onlyDueSoon, value)) ApplyFilter(); }
    }

    public bool OnlyToday
    {
        get => _onlyToday;
        set { if (SetProperty(ref _onlyToday, value)) ApplyFilter(); }
    }

    private async Task LoadAsync()
    {
        _all = (await _services.Tasks.GetAllAsync())
            .OrderBy(t => t.Status == TaskItemStatus.Done)
            .ThenBy(t => t.DueDate ?? DateTime.MaxValue)
            .ToList();
        ApplyFilter();
    }

    private void ApplyFilter()
    {
        IEnumerable<TaskItem> query = _all;

        if (StatusFilter is EnumOption<TaskItemStatus> s)
            query = query.Where(t => t.Status == s.Value);
        if (PriorityFilter is EnumOption<Priority> p)
            query = query.Where(t => t.Priority == p.Value);
        if (OnlyOverdue)
            query = query.Where(t => t.IsOverdue);
        if (OnlyDueSoon)
        {
            var due = TaskQueries.GetDueWithinDays(_all).Select(t => t.Id).ToHashSet();
            query = query.Where(t => due.Contains(t.Id));
        }
        if (OnlyToday)
        {
            var today = TaskQueries.GetDueToday(_all).Select(t => t.Id).ToHashSet();
            query = query.Where(t => today.Contains(t.Id));
        }

        Tasks.Clear();
        foreach (var task in query) Tasks.Add(task);
    }

    private async Task QuickAddAsync()
    {
        var title = QuickTaskTitle?.Trim();
        if (string.IsNullOrWhiteSpace(title))
        {
            _services.Dialogs.ShowError("Bitte einen Titel für die Schnellaufgabe eingeben.");
            return;
        }

        var model = new TaskItem
        {
            Title = title,
            Category = "Schnellaufgabe",
            Source = TaskSource.Arbeit,
            Priority = Priority.Medium,
            Status = TaskItemStatus.Open,
            DueDate = DateTime.Today
        };
        await _services.Tasks.AddAsync(model);
        QuickTaskTitle = string.Empty;
        _services.Dialogs.ShowInfo("Schnellaufgabe hinzugefügt.");
        await LoadAsync();
    }

    private async Task AddFromTemplateAsync(object? parameter)
    {
        if (parameter is not TaskTemplate template) return;

        var model = template.CreateTask();
        if (ShowEditor($"Vorlage: {template.Name}", model))
        {
            model.CreatedAt = DateTime.Now;
            model.UpdatedAt = DateTime.Now;
            await _services.Tasks.AddAsync(model);
            _services.Dialogs.ShowInfo("Aufgabe aus Vorlage erstellt.");
            await LoadAsync();
        }
    }

    private async Task AddAsync()
    {
        var model = new TaskItem { DueDate = DateTime.Today.AddDays(7) };
        if (ShowEditor("Neue Aufgabe", model))
        {
            model.CreatedAt = DateTime.Now;
            model.UpdatedAt = DateTime.Now;
            await _services.Tasks.AddAsync(model);
            await LoadAsync();
        }
    }

    private async Task EditAsync()
    {
        if (SelectedTask is null) return;
        var copy = Clone(SelectedTask);
        if (ShowEditor("Aufgabe bearbeiten", copy))
        {
            copy.UpdatedAt = DateTime.Now;
            await _services.Tasks.UpdateAsync(copy);
            await LoadAsync();
        }
    }

    private async Task DeleteAsync()
    {
        if (SelectedTask is null) return;
        if (!_services.Dialogs.Confirm($"Aufgabe \"{SelectedTask.Title}\" wirklich löschen?")) return;
        await _services.Tasks.DeleteAsync(SelectedTask);
        await LoadAsync();
    }

    private async Task CompleteAsync()
    {
        if (SelectedTask is null) return;
        SelectedTask.Status = TaskItemStatus.Done;
        SelectedTask.UpdatedAt = DateTime.Now;
        await _services.Tasks.UpdateAsync(SelectedTask);
        await LoadAsync();
    }

    private bool ShowEditor(string title, TaskItem model)
        => _services.Dialogs.ShowEditor(title, new TaskEditorView(), new TaskEditorViewModel(model));

    private void ClearFilters()
    {
        _statusFilter = null;
        _priorityFilter = null;
        _onlyOverdue = false;
        _onlyDueSoon = false;
        _onlyToday = false;
        OnPropertyChanged(nameof(StatusFilter));
        OnPropertyChanged(nameof(PriorityFilter));
        OnPropertyChanged(nameof(OnlyOverdue));
        OnPropertyChanged(nameof(OnlyDueSoon));
        OnPropertyChanged(nameof(OnlyToday));
        ApplyFilter();
    }

    private static IReadOnlyList<object> BuildFilter(IEnumerable<object> options)
    {
        var list = new List<object> { "Alle" };
        list.AddRange(options);
        return list;
    }

    private static TaskItem Clone(TaskItem t) => new()
    {
        Id = t.Id,
        Title = t.Title,
        Description = t.Description,
        Category = t.Category,
        Priority = t.Priority,
        Status = t.Status,
        DueDate = t.DueDate,
        Source = t.Source,
        EstimatedMinutes = t.EstimatedMinutes,
        CreatedAt = t.CreatedAt,
        UpdatedAt = t.UpdatedAt
    };
}
