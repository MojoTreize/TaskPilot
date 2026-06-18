using Taskflow.App.Models;

namespace Taskflow.App.ViewModels.Editors;

/// <summary>Editor view model for creating or editing a flashcard.</summary>
public class FlashcardEditorViewModel : BaseViewModel, IEditor
{
    private readonly Flashcard _model;

    public FlashcardEditorViewModel(Flashcard model)
    {
        _model = model;
    }

    public string Question
    {
        get => _model.Question;
        set { _model.Question = value; OnPropertyChanged(); }
    }

    public string Answer
    {
        get => _model.Answer;
        set { _model.Answer = value; OnPropertyChanged(); }
    }

    public string? Subject
    {
        get => _model.Subject;
        set { _model.Subject = value; OnPropertyChanged(); }
    }

    public string? Topic
    {
        get => _model.Topic;
        set { _model.Topic = value; OnPropertyChanged(); }
    }

    public string? Validate()
    {
        if (string.IsNullOrWhiteSpace(Question)) return "Bitte eine Frage eingeben.";
        if (string.IsNullOrWhiteSpace(Answer)) return "Bitte eine Antwort eingeben.";
        return null;
    }
}
