using System;
using System.Collections.Generic;
using Taskflow.App.Helpers;
using Taskflow.App.Models;

namespace Taskflow.App.ViewModels.Editors;

/// <summary>Editor view model for creating or editing a task.</summary>
public class TaskEditorViewModel : BaseViewModel, IEditor
{
    private readonly TaskItem _model;

    public TaskEditorViewModel(TaskItem model)
    {
        _model = model;
    }

    public string Title
    {
        get => _model.Title;
        set { _model.Title = value; OnPropertyChanged(); }
    }

    public string? Description
    {
        get => _model.Description;
        set { _model.Description = value; OnPropertyChanged(); }
    }

    public string? Category
    {
        get => _model.Category;
        set { _model.Category = value; OnPropertyChanged(); }
    }

    public Priority Priority
    {
        get => _model.Priority;
        set { _model.Priority = value; OnPropertyChanged(); }
    }

    public TaskItemStatus Status
    {
        get => _model.Status;
        set { _model.Status = value; OnPropertyChanged(); }
    }

    public DateTime? DueDate
    {
        get => _model.DueDate;
        set { _model.DueDate = value; OnPropertyChanged(); }
    }

    public TaskSource Source
    {
        get => _model.Source;
        set { _model.Source = value; OnPropertyChanged(); }
    }

    public int? EstimatedMinutes
    {
        get => _model.EstimatedMinutes;
        set { _model.EstimatedMinutes = value; OnPropertyChanged(); }
    }

    public IReadOnlyList<EnumOption<Priority>> Priorities { get; } = EnumHelper.GetOptions<Priority>();
    public IReadOnlyList<EnumOption<TaskItemStatus>> Statuses { get; } = EnumHelper.GetOptions<TaskItemStatus>();
    public IReadOnlyList<EnumOption<TaskSource>> Sources { get; } = EnumHelper.GetOptions<TaskSource>();

    public string? Validate()
        => string.IsNullOrWhiteSpace(Title) ? "Bitte einen Titel eingeben." : null;
}
