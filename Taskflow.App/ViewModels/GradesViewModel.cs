using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Taskflow.App.Helpers;
using Taskflow.App.Models;
using Taskflow.App.Services;
using Taskflow.App.ViewModels.Editors;
using Taskflow.App.Views.Editors;

namespace Taskflow.App.ViewModels;

/// <summary>A subject average prepared for display (German formatting + failing flag).</summary>
public record SubjectAverageDisplay(string Subject, double Average, string AverageText, int Count, bool IsWeak);

/// <summary>View model for the Noten page: grade CRUD plus weighted averages and alerts.</summary>
public class GradesViewModel : BaseViewModel
{
    private static readonly CultureInfo De = new("de-DE");

    private readonly ServiceLocator _services;
    private GradeEntry? _selected;
    private string _overallAverageText = "–";
    private string _alertText = string.Empty;
    private bool _hasAlert;
    private List<GradeEntry> _allGrades = new();
    private string? _simulationSubject;
    private double _simulationTarget = 2.0;
    private string _simulationResult = string.Empty;

    public GradesViewModel(ServiceLocator services)
    {
        _services = services;
        Grades = new ObservableCollection<GradeEntry>();
        SubjectAverages = new ObservableCollection<SubjectAverageDisplay>();
        BestSubjects = new ObservableCollection<SubjectAverageDisplay>();
        WeakSubjects = new ObservableCollection<SubjectAverageDisplay>();
        SimulationSubjects = new ObservableCollection<string>();

        AddCommand = new AsyncRelayCommand(AddAsync);
        EditCommand = new AsyncRelayCommand(EditAsync, () => Selected is not null);
        DeleteCommand = new AsyncRelayCommand(DeleteAsync, () => Selected is not null);
        SimulateCommand = new RelayCommand(Simulate, () => !string.IsNullOrWhiteSpace(SimulationSubject));

        _ = LoadAsync();
    }

    public ObservableCollection<GradeEntry> Grades { get; }
    public ObservableCollection<SubjectAverageDisplay> SubjectAverages { get; }
    public ObservableCollection<SubjectAverageDisplay> BestSubjects { get; }
    public ObservableCollection<SubjectAverageDisplay> WeakSubjects { get; }
    public ObservableCollection<string> SimulationSubjects { get; }

    public ICommand AddCommand { get; }
    public ICommand EditCommand { get; }
    public ICommand DeleteCommand { get; }
    public ICommand SimulateCommand { get; }

    public string? SimulationSubject
    {
        get => _simulationSubject;
        set => SetProperty(ref _simulationSubject, value);
    }

    public double SimulationTarget
    {
        get => _simulationTarget;
        set => SetProperty(ref _simulationTarget, value);
    }

    public string SimulationResult
    {
        get => _simulationResult;
        private set => SetProperty(ref _simulationResult, value);
    }

    public GradeEntry? Selected
    {
        get => _selected;
        set => SetProperty(ref _selected, value);
    }

    public string OverallAverageText
    {
        get => _overallAverageText;
        private set => SetProperty(ref _overallAverageText, value);
    }

    public string AlertText
    {
        get => _alertText;
        private set => SetProperty(ref _alertText, value);
    }

    public bool HasAlert
    {
        get => _hasAlert;
        private set => SetProperty(ref _hasAlert, value);
    }

    private async Task LoadAsync()
    {
        var all = (await _services.Grades.GetAllAsync())
            .OrderBy(g => g.Subject)
            .ThenByDescending(g => g.Date)
            .ToList();

        _allGrades = all;

        Grades.Clear();
        foreach (var grade in all) Grades.Add(grade);

        SimulationSubjects.Clear();
        foreach (var subject in all.Select(g => g.Subject).Distinct().OrderBy(s => s))
        {
            SimulationSubjects.Add(subject);
        }

        Recalculate(all);
    }

    private void Simulate()
    {
        if (string.IsNullOrWhiteSpace(SimulationSubject))
        {
            SimulationResult = "Bitte ein Fach wählen.";
            return;
        }

        var subjectGrades = _allGrades.Where(g => g.Subject == SimulationSubject).ToList();
        if (subjectGrades.Count == 0)
        {
            SimulationResult = "Keine Noten für dieses Fach vorhanden.";
            return;
        }

        var required = GradeCalculator.RequiredNextGrade(subjectGrades, SimulationTarget);
        var currentAvg = GradeCalculator.WeightedAverage(subjectGrades);
        var currentText = currentAvg.HasValue ? currentAvg.Value.ToString("0.00", De) : "–";

        if (required <= 1.0)
            SimulationResult = $"Aktueller Schnitt in {SimulationSubject}: {currentText}. Der Zielschnitt {SimulationTarget:0.0} ist bereits erreicht.";
        else if (required > 6.0)
            SimulationResult = $"Aktueller Schnitt in {SimulationSubject}: {currentText}. Der Zielschnitt {SimulationTarget:0.0} ist mit einer einzelnen Note nicht mehr erreichbar.";
        else
            SimulationResult = $"Aktueller Schnitt in {SimulationSubject}: {currentText}. Du brauchst in der nächsten Note (Gewicht 1) eine {required.ToString("0.0", De)}, um den Zielschnitt {SimulationTarget:0.0} zu erreichen.";
    }

    private void Recalculate(IReadOnlyList<GradeEntry> all)
    {
        var overall = GradeCalculator.WeightedAverage(all);
        OverallAverageText = overall.HasValue ? overall.Value.ToString("0.00", De) : "–";

        SubjectAverages.Clear();
        foreach (var s in GradeCalculator.AveragesBySubject(all))
        {
            SubjectAverages.Add(ToDisplay(s));
        }

        BestSubjects.Clear();
        foreach (var s in GradeCalculator.BestSubjects(all, 3))
        {
            BestSubjects.Add(ToDisplay(s));
        }

        WeakSubjects.Clear();
        foreach (var s in GradeCalculator.WeakSubjects(all))
        {
            WeakSubjects.Add(ToDisplay(s));
        }

        if (WeakSubjects.Count > 0)
        {
            HasAlert = true;
            var names = string.Join(", ", WeakSubjects.Select(s => s.Subject));
            AlertText = $"Achtung: In folgenden Fächern liegst du schlechter als 4,0: {names}";
        }
        else
        {
            HasAlert = false;
            AlertText = string.Empty;
        }
    }

    private static SubjectAverageDisplay ToDisplay(SubjectAverage s)
        => new(s.Subject, s.Average, s.Average.ToString("0.00", De), s.Count, s.Average > GradeCalculator.FailingThreshold);

    private async Task AddAsync()
    {
        var model = new GradeEntry { Grade = 2.0, Weight = 1.0, Date = DateTime.Today };
        if (ShowEditor("Neue Note", model))
        {
            model.CreatedAt = DateTime.Now;
            model.UpdatedAt = DateTime.Now;
            await _services.Grades.AddAsync(model);
            await LoadAsync();
        }
    }

    private async Task EditAsync()
    {
        if (Selected is null) return;
        var copy = Clone(Selected);
        if (ShowEditor("Note bearbeiten", copy))
        {
            copy.UpdatedAt = DateTime.Now;
            await _services.Grades.UpdateAsync(copy);
            await LoadAsync();
        }
    }

    private async Task DeleteAsync()
    {
        if (Selected is null) return;
        if (!_services.Dialogs.Confirm($"Note in \"{Selected.Subject}\" wirklich löschen?")) return;
        await _services.Grades.DeleteAsync(Selected);
        await LoadAsync();
    }

    private bool ShowEditor(string title, GradeEntry model)
        => _services.Dialogs.ShowEditor(title, new GradeEditorView(), new GradeEditorViewModel(model));

    private static GradeEntry Clone(GradeEntry g) => new()
    {
        Id = g.Id,
        Subject = g.Subject,
        Grade = g.Grade,
        Weight = g.Weight,
        Description = g.Description,
        Date = g.Date,
        Type = g.Type,
        CreatedAt = g.CreatedAt,
        UpdatedAt = g.UpdatedAt
    };
}
