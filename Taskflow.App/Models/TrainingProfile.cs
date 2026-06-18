using System;

namespace Taskflow.App.Models;

/// <summary>The trainee's training profile (Ausbildung). Normally a single row.</summary>
public class TrainingProfile
{
    public int Id { get; set; }
    public string? DisplayName { get; set; }
    public string? CompanyName { get; set; }
    public string? SchoolName { get; set; }
    public string? ClassName { get; set; }
    public string? InstructorName { get; set; }
    public string? HrContact { get; set; }
    public string? WorkDays { get; set; }
    public string? SchoolDays { get; set; }
    public string? MainSubjects { get; set; }
    public string? PersonalGoals { get; set; }

    /// <summary>Start of the apprenticeship.</summary>
    public DateTime? StartDate { get; set; }

    /// <summary>Planned end of the apprenticeship.</summary>
    public DateTime? EndDate { get; set; }

    /// <summary>End of the probation period (Probezeit).</summary>
    public DateTime? ProbezeitEndDate { get; set; }

    /// <summary>Total vacation days per year.</summary>
    public int VacationDaysTotal { get; set; }

    /// <summary>Vacation days already used.</summary>
    public int VacationDaysUsed { get; set; }

    /// <summary>Days the trainee attends vocational school (Berufsschule).</summary>
    public string? BerufsschuleDays { get; set; }

    /// <summary>Newline-separated list of important links.</summary>
    public string? ImportantLinks { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    /// <summary>Remaining vacation days for the year.</summary>
    public int VacationDaysRemaining => System.Math.Max(0, VacationDaysTotal - VacationDaysUsed);

    /// <summary>
    /// Progress through the apprenticeship as a percentage (0–100), based on the
    /// elapsed time between <see cref="StartDate"/> and <see cref="EndDate"/>.
    /// </summary>
    public int TrainingProgressPercent
    {
        get
        {
            if (!StartDate.HasValue || !EndDate.HasValue) return 0;
            var start = StartDate.Value.Date;
            var end = EndDate.Value.Date;
            if (end <= start) return 0;

            var total = (end - start).TotalDays;
            var elapsed = (DateTime.Today - start).TotalDays;
            var percent = elapsed / total * 100.0;
            if (percent < 0) return 0;
            if (percent > 100) return 100;
            return (int)System.Math.Round(percent);
        }
    }
}
