using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using Taskflow.App.Helpers;
using Taskflow.App.Models;
using Taskflow.App.Services;

namespace Taskflow.App.ViewModels;

/// <summary>View model for the Ausbildung page: shows and edits the single training profile.</summary>
public class TrainingViewModel : BaseViewModel
{
    private readonly ServiceLocator _services;
    private TrainingProfile _profile = new();

    public TrainingViewModel(ServiceLocator services)
    {
        _services = services;
        SaveCommand = new AsyncRelayCommand(SaveAsync);
        _ = LoadAsync();
    }

    public ICommand SaveCommand { get; }

    public string? DisplayName { get => _profile.DisplayName; set { _profile.DisplayName = value; OnPropertyChanged(); } }
    public string? CompanyName { get => _profile.CompanyName; set { _profile.CompanyName = value; OnPropertyChanged(); } }
    public string? SchoolName { get => _profile.SchoolName; set { _profile.SchoolName = value; OnPropertyChanged(); } }
    public string? ClassName { get => _profile.ClassName; set { _profile.ClassName = value; OnPropertyChanged(); } }
    public string? InstructorName { get => _profile.InstructorName; set { _profile.InstructorName = value; OnPropertyChanged(); } }
    public string? HrContact { get => _profile.HrContact; set { _profile.HrContact = value; OnPropertyChanged(); } }
    public string? WorkDays { get => _profile.WorkDays; set { _profile.WorkDays = value; OnPropertyChanged(); } }
    public string? SchoolDays { get => _profile.SchoolDays; set { _profile.SchoolDays = value; OnPropertyChanged(); } }
    public string? MainSubjects { get => _profile.MainSubjects; set { _profile.MainSubjects = value; OnPropertyChanged(); } }
    public string? PersonalGoals { get => _profile.PersonalGoals; set { _profile.PersonalGoals = value; OnPropertyChanged(); } }

    public DateTime? StartDate
    {
        get => _profile.StartDate;
        set { _profile.StartDate = value; OnPropertyChanged(); RaiseProgress(); }
    }

    public DateTime? EndDate
    {
        get => _profile.EndDate;
        set { _profile.EndDate = value; OnPropertyChanged(); RaiseProgress(); }
    }

    public DateTime? ProbezeitEndDate
    {
        get => _profile.ProbezeitEndDate;
        set { _profile.ProbezeitEndDate = value; OnPropertyChanged(); }
    }

    public int VacationDaysTotal
    {
        get => _profile.VacationDaysTotal;
        set { _profile.VacationDaysTotal = value; OnPropertyChanged(); OnPropertyChanged(nameof(VacationDaysRemaining)); }
    }

    public int VacationDaysUsed
    {
        get => _profile.VacationDaysUsed;
        set { _profile.VacationDaysUsed = value; OnPropertyChanged(); OnPropertyChanged(nameof(VacationDaysRemaining)); }
    }

    public int VacationDaysRemaining => _profile.VacationDaysRemaining;

    public string? BerufsschuleDays
    {
        get => _profile.BerufsschuleDays;
        set { _profile.BerufsschuleDays = value; OnPropertyChanged(); }
    }

    public string? ImportantLinks
    {
        get => _profile.ImportantLinks;
        set { _profile.ImportantLinks = value; OnPropertyChanged(); }
    }

    public int TrainingProgressPercent => _profile.TrainingProgressPercent;

    public string ProgressSummaryText
    {
        get
        {
            var months = TrainingCalculator.MonthsRemaining(_profile.EndDate);
            return _profile.StartDate.HasValue && _profile.EndDate.HasValue
                ? $"{TrainingProgressPercent} % abgeschlossen · noch ca. {months} Monate"
                : "Bitte Start- und Enddatum eintragen, um den Fortschritt zu sehen.";
        }
    }

    private void RaiseProgress()
    {
        OnPropertyChanged(nameof(TrainingProgressPercent));
        OnPropertyChanged(nameof(ProgressSummaryText));
    }

    private async Task LoadAsync()
    {
        var all = await _services.TrainingProfiles.GetAllAsync();
        _profile = all.FirstOrDefault() ?? new TrainingProfile();
        RaiseAll();
    }

    private async Task SaveAsync()
    {
        _profile.UpdatedAt = DateTime.Now;
        if (_profile.Id == 0)
        {
            _profile.CreatedAt = DateTime.Now;
            await _services.TrainingProfiles.AddAsync(_profile);
        }
        else
        {
            await _services.TrainingProfiles.UpdateAsync(_profile);
        }
        _services.Dialogs.ShowInfo("Das Ausbildungsprofil wurde gespeichert.");
    }

    private void RaiseAll()
    {
        OnPropertyChanged(nameof(DisplayName));
        OnPropertyChanged(nameof(CompanyName));
        OnPropertyChanged(nameof(SchoolName));
        OnPropertyChanged(nameof(ClassName));
        OnPropertyChanged(nameof(InstructorName));
        OnPropertyChanged(nameof(HrContact));
        OnPropertyChanged(nameof(WorkDays));
        OnPropertyChanged(nameof(SchoolDays));
        OnPropertyChanged(nameof(MainSubjects));
        OnPropertyChanged(nameof(PersonalGoals));
        OnPropertyChanged(nameof(StartDate));
        OnPropertyChanged(nameof(EndDate));
        OnPropertyChanged(nameof(ProbezeitEndDate));
        OnPropertyChanged(nameof(VacationDaysTotal));
        OnPropertyChanged(nameof(VacationDaysUsed));
        OnPropertyChanged(nameof(VacationDaysRemaining));
        OnPropertyChanged(nameof(BerufsschuleDays));
        OnPropertyChanged(nameof(ImportantLinks));
        OnPropertyChanged(nameof(TrainingProgressPercent));
        OnPropertyChanged(nameof(ProgressSummaryText));
    }
}
