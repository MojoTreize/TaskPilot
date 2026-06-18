using System;
using Taskflow.App.Models;

namespace Taskflow.App.ViewModels.Editors;

/// <summary>Editor view model for creating or editing a note.</summary>
public class NoteEditorViewModel : BaseViewModel, IEditor
{
    private readonly Note _model;

    public NoteEditorViewModel(Note model)
    {
        _model = model;
    }

    public string Title
    {
        get => _model.Title;
        set { _model.Title = value; OnPropertyChanged(); }
    }

    public string? Content
    {
        get => _model.Content;
        set { _model.Content = value; OnPropertyChanged(); }
    }

    public string? Category
    {
        get => _model.Category;
        set { _model.Category = value; OnPropertyChanged(); }
    }

    public string? Tags
    {
        get => _model.Tags;
        set { _model.Tags = value; OnPropertyChanged(); }
    }

    public bool IsFavorite
    {
        get => _model.IsFavorite;
        set { _model.IsFavorite = value; OnPropertyChanged(); }
    }

    public bool IsPinned
    {
        get => _model.IsPinned;
        set { _model.IsPinned = value; OnPropertyChanged(); }
    }

    public string? Validate()
        => string.IsNullOrWhiteSpace(Title) ? "Bitte einen Titel eingeben." : null;
}
