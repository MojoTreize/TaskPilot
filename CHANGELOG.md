# Changelog

All notable changes to **Taskflow** are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [0.1.0] - 2026-06-18

Initial desktop version — a local-first Windows app for **Azubis**.

### Added
- **Dashboard** with open / urgent / overdue **Aufgaben**, upcoming exams, latest **Berichtshefte**, grade average and quick actions.
- **Aufgabenverwaltung**: create, edit, delete and complete tasks; quick-add, templates, task source, estimated duration and filters (today, this week, overdue, status, priority).
- **Notebook**: notes with pin & favorite, full-text search, predefined categories and "convert to revision".
- **Revision Planner**: confidence levels, spaced-repetition scheduling, due-review filter and a dedicated flashcards trainer.
- **Berichtshefte Manager**: weekly reports, auto-generated German text, missing-week detection, templates, copy and TXT export.
- **Notenverwaltung**: weighted average per subject and overall, best/weakest subjects, grade simulation and a below-4.0 alert.
- **Ausbildung Profile**: company, school, dates, **Probezeit**, vacation days, **Berufsschule** days, important links and progress bar.
- **Einstellungen**: display name, database path, open data folder, app version and data reset.
- **Local Backup** and JSON export/import (data stays on the machine).
- **Dark Mode** (light and dark themes).
- **Azubi Coach** with context-aware tips on the dashboard.
- Global search across tasks, notebook, revision, reports and grades.
- Automatic seeding of sample data on first start.
- Custom app icon and desktop shortcut helper scripts.
- Unit test suite (xUnit) for the WPF-free logic services.

### Tech
- C# / .NET 9 (WPF, XAML), MVVM.
- SQLite via Entity Framework Core; local-first storage in `%AppData%/Taskflow`.

[0.1.0]: https://github.com/MojoTreize/TaskPilot/releases/tag/v0.1.0
