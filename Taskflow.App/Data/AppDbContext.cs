using Microsoft.EntityFrameworkCore;
using Taskflow.App.Helpers;
using Taskflow.App.Models;

namespace Taskflow.App.Data;

/// <summary>Entity Framework Core database context backed by a local SQLite file.</summary>
public class AppDbContext : DbContext
{
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<Note> Notes => Set<Note>();
    public DbSet<RevisionItem> RevisionItems => Set<RevisionItem>();
    public DbSet<ReportEntry> Reports => Set<ReportEntry>();
    public DbSet<GradeEntry> Grades => Set<GradeEntry>();
    public DbSet<TrainingProfile> TrainingProfiles => Set<TrainingProfile>();
    public DbSet<AppSetting> Settings => Set<AppSetting>();
    public DbSet<Flashcard> Flashcards => Set<Flashcard>();
    public DbSet<SubjectTarget> SubjectTargets => Set<SubjectTarget>();

    private readonly string _databaseFile;

    public AppDbContext()
    {
        _databaseFile = AppPaths.DatabaseFile;
    }

    /// <summary>Test/alternative constructor that allows pointing at a specific database file.</summary>
    public AppDbContext(string databaseFile)
    {
        _databaseFile = databaseFile;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite($"Data Source={_databaseFile}");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AppSetting>().HasIndex(s => s.Key).IsUnique();
        base.OnModelCreating(modelBuilder);
    }
}
