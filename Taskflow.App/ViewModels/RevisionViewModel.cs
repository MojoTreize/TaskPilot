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

/// <summary>View model for the Revision page with CRUD and filtering.</summary>
public class RevisionViewModel : BaseViewModel
{
    private readonly ServiceLocator _services;
    private List<RevisionItem> _all = new();
    private RevisionItem? _selected;
    private string? _subjectFilter;
    private object? _statusFilter;
    private bool _onlyExamSoon;
    private bool _onlyReviewDue;
    private Flashcard? _selectedCard;
    private bool _isAnswerRevealed;

    public RevisionViewModel(ServiceLocator services)
    {
        _services = services;
        Items = new ObservableCollection<RevisionItem>();
        Subjects = new ObservableCollection<string>();
        Flashcards = new ObservableCollection<Flashcard>();
        StatusFilters = BuildFilter(EnumHelper.GetOptions<RevisionStatus>().Select(o => (object)o));

        AddCommand = new AsyncRelayCommand(AddAsync);
        EditCommand = new AsyncRelayCommand(EditAsync, () => Selected is not null);
        DeleteCommand = new AsyncRelayCommand(DeleteAsync, () => Selected is not null);
        CompleteCommand = new AsyncRelayCommand(CompleteAsync, () => Selected is not null);
        PlanReviewCommand = new AsyncRelayCommand(PlanReviewAsync, () => Selected is not null);
        AddCardCommand = new AsyncRelayCommand(AddCardAsync);
        EditCardCommand = new AsyncRelayCommand(EditCardAsync, () => SelectedCard is not null);
        DeleteCardCommand = new AsyncRelayCommand(DeleteCardAsync, () => SelectedCard is not null);
        RevealAnswerCommand = new RelayCommand(() => IsAnswerRevealed = true);

        _ = LoadAsync();
    }

    public ObservableCollection<RevisionItem> Items { get; }
    public ObservableCollection<string> Subjects { get; }
    public ObservableCollection<Flashcard> Flashcards { get; }
    public IReadOnlyList<object> StatusFilters { get; }

    public ICommand AddCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand CompleteCommand { get; }
    public ICommand PlanReviewCommand { get; }
    public ICommand AddCardCommand { get; }
    public ICommand EditCardCommand { get; }
    public ICommand DeleteCardCommand { get; }
    public ICommand RevealAnswerCommand { get; }

    public RevisionItem? Selected
    {
        get => _selected;
        set => SetProperty(ref _selected, value);
    }

    public Flashcard? SelectedCard
    {
        get => _selectedCard;
        set { if (SetProperty(ref _selectedCard, value)) IsAnswerRevealed = false; }
    }

    public bool IsAnswerRevealed
    {
        get => _isAnswerRevealed;
        set => SetProperty(ref _isAnswerRevealed, value);
    }

    public string? SubjectFilter
    {
        get => _subjectFilter;
        set { if (SetProperty(ref _subjectFilter, value)) ApplyFilter(); }
    }

    public object? StatusFilter
    {
        get => _statusFilter;
        set { if (SetProperty(ref _statusFilter, value)) ApplyFilter(); }
    }

    public bool OnlyExamSoon
    {
        get => _onlyExamSoon;
        set { if (SetProperty(ref _onlyExamSoon, value)) ApplyFilter(); }
    }

    public bool OnlyReviewDue
    {
        get => _onlyReviewDue;
        set { if (SetProperty(ref _onlyReviewDue, value)) ApplyFilter(); }
    }

    private async Task LoadAsync()
    {
        _all = (await _services.RevisionItems.GetAllAsync())
            .OrderBy(r => r.ExamDate ?? DateTime.MaxValue)
            .ToList();

        Subjects.Clear();
        Subjects.Add("Alle");
        foreach (var subject in _all.Select(r => r.Subject).Distinct().OrderBy(s => s))
        {
            Subjects.Add(subject);
        }

        Flashcards.Clear();
        foreach (var card in (await _services.Flashcards.GetAllAsync()).OrderBy(c => c.Subject).ThenBy(c => c.Topic))
        {
            Flashcards.Add(card);
        }

        ApplyFilter();
    }

    private void ApplyFilter()
    {
        IEnumerable<RevisionItem> query = _all;

        if (!string.IsNullOrWhiteSpace(SubjectFilter) && SubjectFilter != "Alle")
            query = query.Where(r => r.Subject == SubjectFilter);
        if (StatusFilter is EnumOption<RevisionStatus> s)
            query = query.Where(r => r.Status == s.Value);
        if (OnlyExamSoon)
            query = query.Where(r => r.IsExamSoon);
        if (OnlyReviewDue)
            query = query.Where(r => r.IsReviewDue);

        Items.Clear();
        foreach (var item in query) Items.Add(item);
    }

    private async Task AddAsync()
    {
        var model = new RevisionItem { PlannedDate = DateTime.Today.AddDays(3) };
        if (ShowEditor("Neues Revisionsthema", model))
        {
            model.CreatedAt = DateTime.Now;
            model.UpdatedAt = DateTime.Now;
            await _services.RevisionItems.AddAsync(model);
            await LoadAsync();
        }
    }

    private async Task EditAsync()
    {
        if (Selected is null) return;
        var copy = Clone(Selected);
        if (ShowEditor("Revisionsthema bearbeiten", copy))
        {
            copy.UpdatedAt = DateTime.Now;
            await _services.RevisionItems.UpdateAsync(copy);
            await LoadAsync();
        }
    }

    private async Task DeleteAsync()
    {
        if (Selected is null) return;
        if (!_services.Dialogs.Confirm($"Thema \"{Selected.Topic}\" wirklich löschen?")) return;
        await _services.RevisionItems.DeleteAsync(Selected);
        await LoadAsync();
    }

    private async Task CompleteAsync()
    {
        if (Selected is null) return;
        Selected.Status = RevisionStatus.Done;
        Selected.UpdatedAt = DateTime.Now;
        await _services.RevisionItems.UpdateAsync(Selected);
        await LoadAsync();
    }

    private async Task PlanReviewAsync()
    {
        if (Selected is null) return;
        var copy = Clone(Selected);
        SpacedRepetition.ApplyReview(copy);
        await _services.RevisionItems.UpdateAsync(copy);
        _services.Dialogs.ShowInfo(
            $"Nächste Wiederholung geplant für {copy.NextReviewAt:dd.MM.yyyy}.");
        await LoadAsync();
    }

    private async Task AddCardAsync()
    {
        var model = new Flashcard();
        if (ShowCardEditor("Neue Karteikarte", model))
        {
            model.CreatedAt = DateTime.Now;
            model.UpdatedAt = DateTime.Now;
            await _services.Flashcards.AddAsync(model);
            await LoadAsync();
        }
    }

    private async Task EditCardAsync()
    {
        if (SelectedCard is null) return;
        var copy = CloneCard(SelectedCard);
        if (ShowCardEditor("Karteikarte bearbeiten", copy))
        {
            copy.UpdatedAt = DateTime.Now;
            await _services.Flashcards.UpdateAsync(copy);
            await LoadAsync();
        }
    }

    private async Task DeleteCardAsync()
    {
        if (SelectedCard is null) return;
        if (!_services.Dialogs.Confirm("Karteikarte wirklich löschen?")) return;
        await _services.Flashcards.DeleteAsync(SelectedCard);
        await LoadAsync();
    }

    private bool ShowCardEditor(string title, Flashcard model)
        => _services.Dialogs.ShowEditor(title, new FlashcardEditorView(), new FlashcardEditorViewModel(model));

    private static Flashcard CloneCard(Flashcard c) => new()
    {
        Id = c.Id,
        Question = c.Question,
        Answer = c.Answer,
        Subject = c.Subject,
        Topic = c.Topic,
        RevisionItemId = c.RevisionItemId,
        CreatedAt = c.CreatedAt,
        UpdatedAt = c.UpdatedAt
    };

    private bool ShowEditor(string title, RevisionItem model)
        => _services.Dialogs.ShowEditor(title, new RevisionEditorView(), new RevisionEditorViewModel(model));

    private static IReadOnlyList<object> BuildFilter(IEnumerable<object> options)
    {
        var list = new List<object> { "Alle" };
        list.AddRange(options);
        return list;
    }

    private static RevisionItem Clone(RevisionItem r) => new()
    {
        Id = r.Id,
        Subject = r.Subject,
        Topic = r.Topic,
        Description = r.Description,
        Difficulty = r.Difficulty,
        Status = r.Status,
        PlannedDate = r.PlannedDate,
        ExamDate = r.ExamDate,
        ConfidenceLevel = r.ConfidenceLevel,
        LastReviewedAt = r.LastReviewedAt,
        NextReviewAt = r.NextReviewAt,
        CreatedAt = r.CreatedAt,
        UpdatedAt = r.UpdatedAt
    };
}
