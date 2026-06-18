using System;
using System.Collections.Generic;
using Taskflow.App.Helpers;
using Taskflow.App.Models;

namespace Taskflow.App.ViewModels.Editors;

/// <summary>Editor view model for creating or editing a revision topic.</summary>
public class RevisionEditorViewModel : BaseViewModel, IEditor
{
    private readonly RevisionItem _model;

    public RevisionEditorViewModel(RevisionItem model)
    {
        _model = model;
    }

    public string Subject
    {
        get => _model.Subject;
        set { _model.Subject = value; OnPropertyChanged(); }
    }

    public string Topic
    {
        get => _model.Topic;
        set { _model.Topic = value; OnPropertyChanged(); }
    }

    public string? Description
    {
        get => _model.Description;
        set { _model.Description = value; OnPropertyChanged(); }
    }

    public Difficulty Difficulty
    {
        get => _model.Difficulty;
        set { _model.Difficulty = value; OnPropertyChanged(); }
    }

    public RevisionStatus Status
    {
        get => _model.Status;
        set { _model.Status = value; OnPropertyChanged(); }
    }

    public DateTime? PlannedDate
    {
        get => _model.PlannedDate;
        set { _model.PlannedDate = value; OnPropertyChanged(); }
    }

    public DateTime? ExamDate
    {
        get => _model.ExamDate;
        set { _model.ExamDate = value; OnPropertyChanged(); }
    }

    public int ConfidenceLevel
    {
        get => _model.ConfidenceLevel;
        set { _model.ConfidenceLevel = value; OnPropertyChanged(); }
    }

    public IReadOnlyList<int> ConfidenceLevels { get; } = new[] { 1, 2, 3, 4, 5 };

    public IReadOnlyList<EnumOption<Difficulty>> Difficulties { get; } = EnumHelper.GetOptions<Difficulty>();
    public IReadOnlyList<EnumOption<RevisionStatus>> Statuses { get; } = EnumHelper.GetOptions<RevisionStatus>();

    public string? Validate()
    {
        if (string.IsNullOrWhiteSpace(Subject)) return "Bitte ein Fach eingeben.";
        if (string.IsNullOrWhiteSpace(Topic)) return "Bitte ein Thema eingeben.";
        return null;
    }
}
