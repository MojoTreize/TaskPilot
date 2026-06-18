<h1 align="center">Taskflow</h1>

<p align="center">
  <strong>A local-first Windows desktop app that helps <em>Azubis</em> organize their <em>Ausbildung</em>.</strong>
</p>

<p align="center">
  <img alt="Platform" src="https://img.shields.io/badge/platform-Windows%2010%2F11-0078D6?logo=windows&logoColor=white">
  <img alt=".NET" src="https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet&logoColor=white">
  <img alt="UI" src="https://img.shields.io/badge/UI-WPF%20%2F%20XAML-2563EB">
  <img alt="Architecture" src="https://img.shields.io/badge/architecture-MVVM-1D4ED8">
  <img alt="Database" src="https://img.shields.io/badge/database-SQLite%20%2F%20EF%20Core-003B57?logo=sqlite&logoColor=white">
  <img alt="Tests" src="https://img.shields.io/badge/tests-xUnit-5E2750">
  <img alt="Status" src="https://img.shields.io/badge/status-active%20development-success">
  <img alt="License" src="https://img.shields.io/badge/license-MIT-green">
</p>

---

## Short description

**Taskflow** is a local-first Windows desktop application that helps **Azubis** (German trainees)
organize their **Aufgaben** (tasks), **Berichtshefte** (training reports), revisions, **Noten** (grades)
and overall training progress — all in one place, fully offline.

## Detailed description

During an **Ausbildung**, a trainee has to juggle work at the company, school at the **Berufsschule**,
exam preparation, weekly **Berichtshefte** and grades. These things usually end up scattered across
notebooks, phone reminders and spreadsheets.

Taskflow brings everything into a single, focused Windows app. It runs **completely locally** — no
login, no server, no cloud — and stores all data in a local **SQLite** database. On the **first start**,
the app seeds realistic sample data so it is immediately usable, and ships with a **Dark Mode** out of
the box.

## Project goal

Give Azubis one calm, offline place to:

- keep track of school and work **Aufgaben**,
- never miss a weekly **Berichtsheft**,
- prepare for exams with a structured revision planner and flashcards,
- monitor **Noten** and the overall training progress,
- and stay motivated with an in-app **Azubi Coach**.

## Target audience

- **Azubis** (German apprentices / trainees) in general.
- In particular trainees doing a **Fachinformatiker Anwendungsentwicklung** (IT application development) **Ausbildung**.
- Anyone who wants a simple, offline, single-user productivity app for a German vocational training.

---

## Features

| Feature | Description |
|---------|-------------|
| **Dashboard** | Open, urgent and overdue tasks, upcoming exams, latest **Berichtshefte**, grade average and quick actions at a glance. |
| **Aufgabenverwaltung** | Create, edit, delete and complete tasks; quick-add, templates, source (Schule / Arbeit / Privat), estimated duration and filters (today, this week, overdue, status, priority). |
| **Notebook** | Manage notes with pin & favorite, full-text search, predefined categories and "convert to revision". |
| **Revision Planner** | Organize learning topics with confidence levels, spaced-repetition scheduling, due-review filtering and a dedicated flashcards trainer. |
| **Berichtshefte Manager** | Manage weekly reports, auto-generate professional German text from tasks/notes, detect missing weeks, apply templates, copy and export as TXT. |
| **Notenverwaltung** | Record grades, weighted average per subject and overall, best/weakest subjects, "what grade do I need?" simulation and an alert below 4.0. |
| **Ausbildung Profile** | Maintain the training profile: company, school, dates, **Probezeit**, vacation days, **Berufsschule** days, important links and a progress bar. |
| **Einstellungen** | Display name, database path, open data folder, app version and data reset (double confirmation). |
| **Local Backup** | One-click local backup and JSON export/import — your data never leaves the machine. |
| **Dark Mode** | Built-in light and dark themes. |
| **Azubi Coach** | Context-aware, data-driven tips on the dashboard to keep training on track. |

On the **first start** sample data is seeded automatically, so the app is usable right away.

---

## Tech Stack

- **C#**
- **.NET 9** (`net9.0-windows`)
- **WPF** with **XAML**
- **MVVM** (custom `BaseViewModel`, `RelayCommand`, `AsyncRelayCommand`)
- **SQLite** via **Entity Framework Core** (9.0.x)
- **xUnit** for unit tests
- Local-first storage (no backend, no cloud)

---

## Architecture

- **MVVM**: Views contain no business logic; ViewModels expose `ObservableCollection`s and commands.
- **Services**: encapsulated responsibilities (data access, navigation, dialogs, theme, export, backup, seeding, search, coaching).
- **Composition root**: `ServiceLocator` wires repositories and services, exposed via `App.Services`.
- **Database**: `AppDbContext` (EF Core / SQLite); the schema is created and upgraded idempotently by `DatabaseInitializer` (no EF migrations).
- **Testable logic**: WPF-free services such as `GradeCalculator`, `TaskQueries`, `ReportQueries`, `ReportTextGenerator`, `SpacedRepetition`, `TrainingCalculator` and `AzubiCoach` are covered by `Taskflow.Tests`.

---

## Screenshots

> Screenshots are not committed yet. Add them under [`screenshots/`](screenshots/) and reference them here, e.g.:

| Dashboard | Aufgaben | Berichtshefte |
|-----------|----------|---------------|
| `screenshots/dashboard.png` | `screenshots/aufgaben.png` | `screenshots/berichtshefte.png` |

See [screenshots/README.md](screenshots/README.md) for the recommended file names and capture tips.

---

## Installation

### Prerequisites
- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- Windows 10 / 11

### Get the code
```powershell
git clone https://github.com/MojoTreize/TaskPilot.git
cd TaskPilot
```

---

## How to run locally

```powershell
dotnet restore
dotnet build
dotnet run --project Taskflow.App
```

In **Visual Studio**: open `Taskflow.sln`, set `Taskflow.App` as the startup project and press **F5**.

Run the tests:
```powershell
dotnet test
```

---

## Publish as Windows .exe

Build a single, self-contained `.exe` for Windows (x64):

```powershell
dotnet publish Taskflow.App -c Release -r win-x64 --self-contained true /p:PublishSingleFile=true
```

The resulting executable is located at:
```
Taskflow.App/bin/Release/net9.0-windows/win-x64/publish/Taskflow.App.exe
```

> Tip: a generated desktop shortcut script lives in [`tools/create-shortcut.ps1`](tools/create-shortcut.ps1).

---

## Data storage

- Database: `%AppData%/Taskflow/taskflow.db`
- The folder is created automatically on the first start (`EnsureCreated` + idempotent upgrades).
- Backups are copied to `Documents/TaskflowBackups/` (`taskflow_backup_yyyyMMdd_HHmmss.db`).

---

## Folder structure

```
Taskflow/
├── Taskflow.sln
├── Taskflow.App/
│   ├── App.xaml / App.xaml.cs        # Startup, composition root, seeding, theme
│   ├── MainWindow.xaml               # Shell: sidebar + header + content
│   ├── Assets/                       # App icon
│   ├── Models/                       # Entities and enums
│   ├── Data/                         # AppDbContext (EF Core / SQLite)
│   ├── Services/                     # Navigation, dialogs, theme, export, backup, repos, seed, calculations, coach
│   ├── ViewModels/                   # MVVM ViewModels (incl. editor ViewModels)
│   ├── Views/                        # WPF pages and editor dialogs
│   ├── Helpers/                      # Commands, converters, paths, enum helpers
│   └── Resources/                    # LightTheme.xaml, DarkTheme.xaml, Styles.xaml
├── Taskflow.Tests/                   # xUnit tests
├── screenshots/                      # UI screenshots for the README
├── tools/                            # Icon + shortcut helper scripts
├── CHANGELOG.md
├── LICENSE
└── README.md
```

---

## Roadmap

- [ ] PDF export for **Berichtshefte**
- [ ] Charts and statistics on the dashboard
- [ ] Calendar integration and reminders
- [ ] Tag-based filters and global full-text search across all modules
- [ ] Smarter, automatic **Berichtsheft** suggestions from completed **Aufgaben**
- [ ] Optional multi-profile support
- [ ] Installer (MSIX / Inno Setup)

---

## Project status

**Active development.** Core features are implemented and covered by unit tests; the app builds and
runs on Windows. APIs and the database schema may still change before a stable `1.0.0`.

---

## Author

**Mimi Sagno** — [@mojotreize](https://github.com/mojotreize)

---

## License

Released under the [MIT License](LICENSE).
