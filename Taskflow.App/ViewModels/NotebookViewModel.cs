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

/// <summary>View model for the Notebook page with CRUD, search and category filter.</summary>
public class NotebookViewModel : BaseViewModel
{
    private readonly ServiceLocator _services;
    private List<Note> _all = new();
    private Note? _selectedNote;
    private string _searchText = string.Empty;
    private string? _categoryFilter;
    private bool _onlyFavorites;

    public NotebookViewModel(ServiceLocator services)
    {
        _services = services;
        Notes = new ObservableCollection<Note>();
        Categories = new ObservableCollection<string>();

        AddCommand = new AsyncRelayCommand(AddAsync);
        EditCommand = new AsyncRelayCommand(EditAsync, () => SelectedNote is not null);
        DeleteCommand = new AsyncRelayCommand(DeleteAsync, () => SelectedNote is not null);
        TogglePinCommand = new AsyncRelayCommand(TogglePinAsync, () => SelectedNote is not null);
        ToggleFavoriteCommand = new AsyncRelayCommand(ToggleFavoriteAsync, () => SelectedNote is not null);
        ConvertToRevisionCommand = new AsyncRelayCommand(ConvertToRevisionAsync, () => SelectedNote is not null);

        _ = LoadAsync();
    }

    public ObservableCollection<Note> Notes { get; }
    public ObservableCollection<string> Categories { get; }

    public ICommand AddCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand TogglePinCommand { get; }
    public ICommand ToggleFavoriteCommand { get; }
    public ICommand ConvertToRevisionCommand { get; }

    public Note? SelectedNote
    {
        get => _selectedNote;
        set => SetProperty(ref _selectedNote, value);
    }

    public bool OnlyFavorites
    {
        get => _onlyFavorites;
        set { if (SetProperty(ref _onlyFavorites, value)) ApplyFilter(); }
    }

    public string SearchText
    {
        get => _searchText;
        set { if (SetProperty(ref _searchText, value)) ApplyFilter(); }
    }

    public string? CategoryFilter
    {
        get => _categoryFilter;
        set { if (SetProperty(ref _categoryFilter, value)) ApplyFilter(); }
    }

    private static readonly string[] PredefinedCategories =
        { "Allgemein", "Schule", "Arbeit", "Projekt", "Prüfung", "Tipps" };

    private async Task LoadAsync()
    {
        _all = (await _services.Notes.GetAllAsync())
            .OrderByDescending(n => n.IsPinned)
            .ThenByDescending(n => n.UpdatedAt)
            .ToList();

        Categories.Clear();
        Categories.Add("Alle");
        foreach (var category in _all.Select(n => n.Category)
                     .Concat(PredefinedCategories)
                     .Where(c => !string.IsNullOrWhiteSpace(c))
                     .Distinct()
                     .OrderBy(c => c))
        {
            Categories.Add(category!);
        }

        ApplyFilter();
    }

    private void ApplyFilter()
    {
        IEnumerable<Note> query = _all;

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            var term = SearchText.Trim();
            query = query.Where(n =>
                (n.Title?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (n.Content?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (n.Tags?.Contains(term, StringComparison.OrdinalIgnoreCase) ?? false));
        }

        if (!string.IsNullOrWhiteSpace(CategoryFilter) && CategoryFilter != "Alle")
        {
            query = query.Where(n => n.Category == CategoryFilter);
        }

        if (OnlyFavorites)
        {
            query = query.Where(n => n.IsFavorite);
        }

        Notes.Clear();
        foreach (var note in query) Notes.Add(note);
    }

    private async Task TogglePinAsync()
    {
        if (SelectedNote is null) return;
        var copy = Clone(SelectedNote);
        copy.IsPinned = !copy.IsPinned;
        copy.UpdatedAt = DateTime.Now;
        await _services.Notes.UpdateAsync(copy);
        await LoadAsync();
    }

    private async Task ToggleFavoriteAsync()
    {
        if (SelectedNote is null) return;
        var copy = Clone(SelectedNote);
        copy.IsFavorite = !copy.IsFavorite;
        copy.UpdatedAt = DateTime.Now;
        await _services.Notes.UpdateAsync(copy);
        await LoadAsync();
    }

    private async Task ConvertToRevisionAsync()
    {
        if (SelectedNote is null) return;

        var revision = new RevisionItem
        {
            Subject = string.IsNullOrWhiteSpace(SelectedNote.Category) ? "Notebook" : SelectedNote.Category!,
            Topic = SelectedNote.Title,
            Description = SelectedNote.Content,
            Status = RevisionStatus.Open,
            ConfidenceLevel = 3,
            CreatedAt = DateTime.Now,
            UpdatedAt = DateTime.Now
        };
        await _services.RevisionItems.AddAsync(revision);
        _services.Dialogs.ShowInfo($"Notiz \"{SelectedNote.Title}\" als Revision übernommen.");
    }

    private async Task AddAsync()
    {
        var model = new Note();
        if (ShowEditor("Neue Notiz", model))
        {
            model.CreatedAt = DateTime.Now;
            model.UpdatedAt = DateTime.Now;
            await _services.Notes.AddAsync(model);
            await LoadAsync();
        }
    }

    private async Task EditAsync()
    {
        if (SelectedNote is null) return;
        var copy = Clone(SelectedNote);
        if (ShowEditor("Notiz bearbeiten", copy))
        {
            copy.UpdatedAt = DateTime.Now;
            await _services.Notes.UpdateAsync(copy);
            await LoadAsync();
        }
    }

    private async Task DeleteAsync()
    {
        if (SelectedNote is null) return;
        if (!_services.Dialogs.Confirm($"Notiz \"{SelectedNote.Title}\" wirklich löschen?")) return;
        await _services.Notes.DeleteAsync(SelectedNote);
        await LoadAsync();
    }

    private bool ShowEditor(string title, Note model)
        => _services.Dialogs.ShowEditor(title, new NoteEditorView(), new NoteEditorViewModel(model));

    private static Note Clone(Note n) => new()
    {
        Id = n.Id,
        Title = n.Title,
        Content = n.Content,
        Category = n.Category,
        Tags = n.Tags,
        IsFavorite = n.IsFavorite,
        IsPinned = n.IsPinned,
        CreatedAt = n.CreatedAt,
        UpdatedAt = n.UpdatedAt
    };
}
