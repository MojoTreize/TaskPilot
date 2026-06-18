using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Input;
using Taskflow.App.Helpers;
using Taskflow.App.Models;
using Taskflow.App.Services;

namespace Taskflow.App.ViewModels.Editors;

/// <summary>Editor view model for creating or editing a weekly report (Berichtsheft).</summary>
public class ReportEditorViewModel : BaseViewModel, IEditor
{
    private readonly ReportEntry _model;
    private readonly IReadOnlyList<TaskItem> _completedTasks;

    public ReportEditorViewModel(ReportEntry model, IReadOnlyList<TaskItem>? completedTasks = null)
    {
        _model = model;
        _completedTasks = completedTasks ?? Array.Empty<TaskItem>();
        FillActivitiesCommand = new RelayCommand(FillActivities);
    }

    /// <summary>Fills the activities box with the done tasks of the report's week.</summary>
    public ICommand FillActivitiesCommand { get; }

    /// <summary>True when there is at least one task that could be suggested.</summary>
    public bool HasTaskSuggestions => _completedTasks.Count > 0;

    public int CalendarWeek
    {
        get => _model.CalendarWeek;
        set { _model.CalendarWeek = value; OnPropertyChanged(); }
    }

    public int Year
    {
        get => _model.Year;
        set { _model.Year = value; OnPropertyChanged(); }
    }

    public DateTime FromDate
    {
        get => _model.FromDate == default ? DateTime.Today : _model.FromDate;
        set { _model.FromDate = value; OnPropertyChanged(); }
    }

    public DateTime ToDate
    {
        get => _model.ToDate == default ? DateTime.Today.AddDays(4) : _model.ToDate;
        set { _model.ToDate = value; OnPropertyChanged(); }
    }

    public string? CompanyTopics
    {
        get => _model.CompanyTopics;
        set { _model.CompanyTopics = value; OnPropertyChanged(); }
    }

    public string? SchoolTopics
    {
        get => _model.SchoolTopics;
        set { _model.SchoolTopics = value; OnPropertyChanged(); }
    }

    public string? Activities
    {
        get => _model.Activities;
        set { _model.Activities = value; OnPropertyChanged(); }
    }

    public string? Learned
    {
        get => _model.Learned;
        set { _model.Learned = value; OnPropertyChanged(); }
    }

    public string? Problems
    {
        get => _model.Problems;
        set { _model.Problems = value; OnPropertyChanged(); }
    }

    public ReportStatus Status
    {
        get => _model.Status;
        set { _model.Status = value; OnPropertyChanged(); }
    }

    public IReadOnlyList<EnumOption<ReportStatus>> Statuses { get; } = EnumHelper.GetOptions<ReportStatus>();

    private void FillActivities()
    {
        var suggestion = ReportActivitySuggester.Build(_completedTasks, FromDate, ToDate);
        if (string.IsNullOrWhiteSpace(suggestion)) return;

        Activities = string.IsNullOrWhiteSpace(Activities)
            ? suggestion
            : $"{Activities}{Environment.NewLine}{suggestion}";
    }

    public string? Validate()
    {
        if (CalendarWeek is < 1 or > 53) return "Bitte eine gültige Kalenderwoche (1–53) eingeben.";
        if (Year < 2000 || Year > 2100) return "Bitte ein gültiges Jahr eingeben.";
        if (ToDate < FromDate) return "Das Enddatum darf nicht vor dem Startdatum liegen.";
        return null;
    }
}
