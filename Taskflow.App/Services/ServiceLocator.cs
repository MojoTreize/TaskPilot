using Taskflow.App.Models;

namespace Taskflow.App.Services;

/// <summary>
/// Lightweight composition root. Creates and exposes the shared service instances
/// used across the application (no external DI container needed for a desktop app).
/// </summary>
public class ServiceLocator
{
    public ToastService Toasts { get; } = new();
    public DialogService Dialogs { get; }
    public NavigationService Navigation { get; } = new();
    public ThemeService Theme { get; } = new();
    public ExportService Export { get; } = new();
    public BackupService Backup { get; } = new();
    public DataTransferService DataTransfer { get; } = new();
    public SettingsService Settings { get; } = new();
    public SeedDataService Seed { get; } = new();

    public ServiceLocator()
    {
        Dialogs = new DialogService(Toasts);
    }

    public Repository<TaskItem> Tasks { get; } = new();
    public Repository<Note> Notes { get; } = new();
    public Repository<RevisionItem> RevisionItems { get; } = new();
    public Repository<ReportEntry> Reports { get; } = new();
    public Repository<GradeEntry> Grades { get; } = new();
    public Repository<TrainingProfile> TrainingProfiles { get; } = new();
    public Repository<Flashcard> Flashcards { get; } = new();
    public Repository<SubjectTarget> SubjectTargets { get; } = new();
}
