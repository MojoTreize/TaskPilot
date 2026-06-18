using System;
using System.Collections.Generic;
using Taskflow.App.Helpers;
using Taskflow.App.Models;

namespace Taskflow.App.ViewModels.Editors;

/// <summary>Editor view model for creating or editing a grade.</summary>
public class GradeEditorViewModel : BaseViewModel, IEditor
{
    private readonly GradeEntry _model;

    public GradeEditorViewModel(GradeEntry model)
    {
        _model = model;
    }

    public string Subject
    {
        get => _model.Subject;
        set { _model.Subject = value; OnPropertyChanged(); }
    }

    public double Grade
    {
        get => _model.Grade;
        set { _model.Grade = value; OnPropertyChanged(); }
    }

    public double Weight
    {
        get => _model.Weight;
        set { _model.Weight = value; OnPropertyChanged(); }
    }

    public string? Description
    {
        get => _model.Description;
        set { _model.Description = value; OnPropertyChanged(); }
    }

    public DateTime Date
    {
        get => _model.Date == default ? DateTime.Today : _model.Date;
        set { _model.Date = value; OnPropertyChanged(); }
    }

    public GradeType Type
    {
        get => _model.Type;
        set { _model.Type = value; OnPropertyChanged(); }
    }

    public IReadOnlyList<EnumOption<GradeType>> Types { get; } = EnumHelper.GetOptions<GradeType>();

    public string? Validate()
    {
        if (string.IsNullOrWhiteSpace(Subject)) return "Bitte ein Fach eingeben.";
        if (Grade is < 1.0 or > 6.0) return "Die Note muss zwischen 1,0 und 6,0 liegen.";
        if (Weight <= 0) return "Die Gewichtung muss größer als 0 sein.";
        return null;
    }
}
