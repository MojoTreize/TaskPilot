using System;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Media;
using Taskflow.App.Helpers;
using Taskflow.App.Models;
using Taskflow.App.Services;

namespace Taskflow.App.ViewModels;

/// <summary>A compact list item used on the dashboard.</summary>
public record DashboardListItem(string Primary, string Secondary);

/// <summary>A single horizontal bar in a dashboard mini chart.</summary>
public record ChartBar(string Label, string ValueText, double BarWidth, Brush Fill);

/// <summary>An Azubi Coach tip with its accent colour for the UI.</summary>
public record CoachTipItem(string Message, Brush Accent);

/// <summary>View model for the Dashboard page. Reads real data from the database.</summary>
public class DashboardViewModel : BaseViewModel
{
    private const double MaxBarWidth = 180;
    private static readonly CultureInfo De = new("de-DE");

    private readonly ServiceLocator _services;
    private int _openTasks;
    private int _urgentTasks;
    private int _overdueTasks;
    private int _dueTodayCount;
    private int _openReportsCount;
    private string _averageText = "–";
    private string _bestSubjectText = "–";
    private string _weakSubjectText = "–";
    private int _trainingProgressPercent;
    private string _trainingProgressText = "–";

    public DashboardViewModel(ServiceLocator services, Action<string> navigate)
    {
        _services = services;
        UpcomingExams = new ObservableCollection<DashboardListItem>();
        LatestReports = new ObservableCollection<DashboardListItem>();
        TodayTasks = new ObservableCollection<DashboardListItem>();
        WeekTasks = new ObservableCollection<DashboardListItem>();
        NextDeadlines = new ObservableCollection<DashboardListItem>();
        CoachTips = new ObservableCollection<CoachTipItem>();
        GradeBars = new ObservableCollection<ChartBar>();
        TaskBars = new ObservableCollection<ChartBar>();

        NavigateCommand = new RelayCommand(p => navigate((string)p!));

        _ = LoadAsync();
    }

    public ObservableCollection<DashboardListItem> UpcomingExams { get; }
    public ObservableCollection<DashboardListItem> LatestReports { get; }
    public ObservableCollection<DashboardListItem> TodayTasks { get; }
    public ObservableCollection<DashboardListItem> WeekTasks { get; }
    public ObservableCollection<DashboardListItem> NextDeadlines { get; }
    public ObservableCollection<CoachTipItem> CoachTips { get; }
    public ObservableCollection<ChartBar> GradeBars { get; }
    public ObservableCollection<ChartBar> TaskBars { get; }

    public ICommand NavigateCommand { get; }

    public int OpenTasks { get => _openTasks; private set => SetProperty(ref _openTasks, value); }
    public int UrgentTasks { get => _urgentTasks; private set => SetProperty(ref _urgentTasks, value); }
    public int OverdueTasks { get => _overdueTasks; private set => SetProperty(ref _overdueTasks, value); }
    public int DueTodayCount { get => _dueTodayCount; private set => SetProperty(ref _dueTodayCount, value); }
    public int OpenReportsCount { get => _openReportsCount; private set => SetProperty(ref _openReportsCount, value); }
    public string AverageText { get => _averageText; private set => SetProperty(ref _averageText, value); }
    public string BestSubjectText { get => _bestSubjectText; private set => SetProperty(ref _bestSubjectText, value); }
    public string WeakSubjectText { get => _weakSubjectText; private set => SetProperty(ref _weakSubjectText, value); }
    public int TrainingProgressPercent { get => _trainingProgressPercent; private set => SetProperty(ref _trainingProgressPercent, value); }
    public string TrainingProgressText { get => _trainingProgressText; private set => SetProperty(ref _trainingProgressText, value); }

    private async Task LoadAsync()
    {
        var tasks = await _services.Tasks.GetAllAsync();
        OpenTasks = tasks.Count(t => t.Status != TaskItemStatus.Done);
        UrgentTasks = tasks.Count(t => t.Status != TaskItemStatus.Done && t.Priority == Priority.Urgent);
        OverdueTasks = TaskQueries.GetOverdue(tasks).Count;
        DueTodayCount = TaskQueries.GetDueToday(tasks).Count;

        TodayTasks.Clear();
        foreach (var t in TaskQueries.GetDueToday(tasks).Take(5))
            TodayTasks.Add(new DashboardListItem(t.Title, EnumHelper.GetDescription(t.Priority)));

        WeekTasks.Clear();
        foreach (var t in TaskQueries.GetDueThisWeek(tasks).Take(6))
            WeekTasks.Add(new DashboardListItem(t.Title,
                t.DueDate!.Value.ToString("ddd, dd.MM.", De)));

        NextDeadlines.Clear();
        foreach (var t in tasks
                     .Where(t => t.Status != TaskItemStatus.Done && t.DueDate.HasValue && t.DueDate.Value.Date >= DateTime.Today)
                     .OrderBy(t => t.DueDate)
                     .Take(5))
            NextDeadlines.Add(new DashboardListItem(t.Title, t.DueDate!.Value.ToString("dd.MM.yyyy", De)));

        var revisions = await _services.RevisionItems.GetAllAsync();
        UpcomingExams.Clear();
        foreach (var item in revisions
                     .Where(r => r.ExamDate.HasValue && r.ExamDate.Value.Date >= DateTime.Today)
                     .OrderBy(r => r.ExamDate)
                     .Take(5))
        {
            UpcomingExams.Add(new DashboardListItem(
                $"{item.Subject} – {item.Topic}",
                item.ExamDate!.Value.ToString("dd.MM.yyyy", De)));
        }

        var reports = await _services.Reports.GetAllAsync();
        OpenReportsCount = reports.Count(r => r.Status is ReportStatus.Draft or ReportStatus.Rejected);
        LatestReports.Clear();
        foreach (var report in reports
                     .OrderByDescending(r => r.Year)
                     .ThenByDescending(r => r.CalendarWeek)
                     .Take(5))
        {
            LatestReports.Add(new DashboardListItem(
                report.Label,
                EnumHelper.GetDescription(report.Status)));
        }

        var grades = await _services.Grades.GetAllAsync();
        var average = GradeCalculator.WeightedAverage(grades);
        AverageText = average.HasValue ? average.Value.ToString("0.00", De) : "–";

        var best = GradeCalculator.BestSubject(grades);
        BestSubjectText = best is null ? "–" : $"{best.Subject} ({best.Average.ToString("0.0", De)})";
        var weak = GradeCalculator.WeakestSubject(grades);
        WeakSubjectText = weak is null ? "–" : $"{weak.Subject} ({weak.Average.ToString("0.0", De)})";

        var profiles = await _services.TrainingProfiles.GetAllAsync();
        var profile = profiles.FirstOrDefault();
        if (profile is not null)
        {
            TrainingProgressPercent = profile.TrainingProgressPercent;
            var months = TrainingCalculator.MonthsRemaining(profile.EndDate);
            TrainingProgressText = profile.EndDate.HasValue
                ? $"{TrainingProgressPercent}% · noch ca. {months} Monate"
                : $"{TrainingProgressPercent}%";
        }

        CoachTips.Clear();
        foreach (var tip in AzubiCoach.Build(tasks, reports, grades, revisions))
            CoachTips.Add(new CoachTipItem(tip.Message, CoachBrush(tip.Kind)));

        BuildGradeBars(grades);
        BuildTaskBars(tasks);
    }

    private void BuildGradeBars(System.Collections.Generic.IReadOnlyList<GradeEntry> grades)
    {
        GradeBars.Clear();
        foreach (var subject in GradeCalculator.AveragesBySubject(grades).Take(6))
        {
            var width = Math.Max(8, subject.Average / 6.0 * MaxBarWidth);
            GradeBars.Add(new ChartBar(
                subject.Subject,
                subject.Average.ToString("0.0", De),
                width,
                GradeBrush(subject.Average)));
        }
    }

    private void BuildTaskBars(System.Collections.Generic.IReadOnlyList<TaskItem> tasks)
    {
        TaskBars.Clear();
        var groups = new[]
        {
            ("Offen", tasks.Count(t => t.Status == TaskItemStatus.Open), Hex("#3B82F6")),
            ("In Bearbeitung", tasks.Count(t => t.Status == TaskItemStatus.InProgress), Hex("#D97706")),
            ("Erledigt", tasks.Count(t => t.Status == TaskItemStatus.Done), Hex("#16A34A")),
        };
        var max = Math.Max(1, groups.Max(g => g.Item2));
        foreach (var (label, count, brush) in groups)
        {
            var width = count == 0 ? 4 : Math.Max(8, (double)count / max * MaxBarWidth);
            TaskBars.Add(new ChartBar(label, count.ToString(CultureInfo.InvariantCulture), width, brush));
        }
    }

    private static Brush GradeBrush(double average) => average switch
    {
        <= 2.5 => Hex("#16A34A"),
        <= 4.0 => Hex("#D97706"),
        _ => Hex("#DC2626")
    };

    private static Brush CoachBrush(CoachTipKind kind) => kind switch
    {
        CoachTipKind.Positive => Hex("#16A34A"),
        CoachTipKind.Warning => Hex("#DC2626"),
        _ => Hex("#2563EB")
    };

    private static Brush Hex(string hex) => new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
}
