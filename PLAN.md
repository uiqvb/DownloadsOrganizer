# PLAN.md — Downloads Organizer V1

## 1. Mission

Build a small, safe Windows desktop app that helps users clean their Downloads folder.

The app scans a folder, suggests destination folders, shows a preview, lets the user untick files, moves only approved files, handles errors safely, and supports undo for the last move.

This is a focused V1, not a general file-management platform.

Core rule:

If a feature does not help users safely clean Downloads, cut it.

---

## 2. V1 Scope

### Must Have

* WPF + .NET 8 desktop app
* Scan a selected folder, defaulting to the user’s Downloads folder
* Group files into suggested folders using deterministic rules
* Show a preview tree before moving anything
* Checkbox beside each suggested folder
* Checkbox beside each file
* User can untick files or folders before organizing
* Move only selected files
* Handle duplicate filenames without overwriting
* Handle locked files and file-system errors without crashing
* Log every move operation
* Undo the last move operation
* Basic settings:

  * scan folder
  * destination folder
* Basic release ZIP for testers

### Explicitly Out of Scope

Do not build:

* AI classification
* login or accounts
* cloud sync
* background service
* Microsoft Store release
* auto-run on startup
* complex settings page
* plugin system
* database
* analytics
* updater
* advanced themes

---

## 3. Product Flow

1. User opens app.
2. User selects or confirms scan folder.
3. User selects or confirms destination folder.
4. User clicks Scan.
5. App scans files in the selected folder.
6. App groups files into suggested folders.
7. App displays a checkbox preview tree.
8. User reviews the proposed organization.
9. User unticks anything they do not want moved.
10. User clicks Organize.
11. App moves selected files only.
12. App shows success and failure summary.
13. User can click Undo Last Move.

---

## 4. Safety Rules

The app handles user files. Safety is more important than cleverness.

Rules:

* Never delete files.
* Never move files without showing a preview first.
* Never overwrite existing files.
* If a destination filename already exists, generate a safe filename:

  * `file.pdf`
  * `file (1).pdf`
  * `file (2).pdf`
* Log every successful move.
* Failed moves should not stop the whole operation.
* Failed moves must be shown clearly to the user.
* Undo must not overwrite existing files.
* Undo only needs to support the most recent move operation for V1.

---

## 5. Grouping Rules

Use deterministic rules only. No AI.

### Keyword Rules

Apply keyword rules before extension fallback rules.

Priority order:

1. `SIT210`, `SIT102`, `SIT` → `University`
2. `invoice`, `receipt`, `tax`, `bill` → `Finance`
3. `resume`, `cv`, `cover letter` → `Career`
4. `screenshot`, `screen shot` → `Screenshots`
5. `assignment`, `report`, `task` → `University`
6. `setup`, `installer` → `Installers`

### Extension Fallback Rules

* `.pdf`, `.docx`, `.doc`, `.txt` → `Documents`
* `.jpg`, `.jpeg`, `.png`, `.webp`, `.gif` → `Images`
* `.mp4`, `.mov`, `.mkv`, `.avi` → `Videos`
* `.zip`, `.rar`, `.7z` → `Archives`
* `.exe`, `.msi` → `Installers`
* Everything else → `Other`

---

## 6. Target Repo Structure

```text
DownloadsOrganizer/
├─ src/
│  ├─ DownloadsOrganizer.App/
│  │  ├─ Views/
│  │  ├─ ViewModels/
│  │  ├─ Models/
│  │  ├─ Services/
│  │  ├─ Commands/
│  │  └─ App.xaml
│  └─ DownloadsOrganizer.Tests/
├─ docs/
│  ├─ plans/
│  ├─ architecture/
│  ├─ testing/
│  ├─ release-notes/
│  └─ user-feedback/
├─ CLAUDE.md
├─ AGENTS.md
├─ SKILLS.md
├─ PLAN.md
└─ README.md
```

---

## 7. Architecture

Use simple MVVM.

```text
Views
  ↓
ViewModels
  ↓
Services
  ↓
File system
```

### Rules

* Do not put file-moving logic in XAML code-behind.
* Views contain UI only.
* ViewModels contain UI state and commands.
* Services contain scanning, grouping, planning, moving, undo, settings, and logging logic.
* Models are simple data objects.
* Core services must be testable without launching WPF.
* No database for V1.
* Settings are stored in JSON.
* Move history is stored in a JSON log.

---

## 8. Core Classes

### Models

* `ScannedFile`
* `SuggestedFolder`
* `PreviewFolderNode`
* `PreviewFileNode`
* `MovePlan`
* `MoveOperation`
* `MoveResult`
* `AppSettings`

### Services

* `FileScannerService`
* `FileGroupingService`
* `MovePlannerService`
* `FileMoveService`
* `UndoService`
* `SettingsService`
* `LoggingService`

### ViewModels

* `MainViewModel`
* `PreviewFolderViewModel`
* `PreviewFileViewModel`

### Views

* `MainWindow.xaml`
* `SettingsWindow.xaml` only if time allows

---

## 9. Build Order

### 001 — Project Setup

Goal: app opens.

Acceptance criteria:

* WPF .NET 8 solution exists
* test project exists
* app launches
* basic MVVM wiring exists
* `dotnet build` passes

### 002 — File Scanner

Goal: scan folder and show files.

Acceptance criteria:

* default scan folder is Downloads
* user can scan selected folder
* files appear in UI
* scanner handles inaccessible files without crashing

### 003 — Grouping Rules

Goal: suggest folders.

Acceptance criteria:

* keyword rules work in priority order
* extension fallback works
* unknown files go to `Other`
* unit tests cover rule priority

### 004 — Preview Tree

Goal: user can review and untick files.

Acceptance criteria:

* files appear under suggested folders
* folder checkbox toggles child files
* user can untick individual files
* move plan uses only checked files

### 005 — Move Files

Goal: move selected files safely.

Acceptance criteria:

* destination folders are created
* selected files move
* unticked files stay unmoved
* duplicate names are handled safely
* locked files/errors are reported
* move log is written

### 006 — Undo

Goal: undo last move.

Acceptance criteria:

* last move log can be read
* moved files can be restored
* undo does not overwrite existing files
* undo failures are reported clearly

### 007 — Settings, Testing, Release

Goal: prepare app for testers.

Acceptance criteria:

* scan folder setting persists
* destination folder setting persists
* README explains usage
* release ZIP is created
* basic release notes exist

---

## 10. Testing Checklist

Before sending to users:

* App opens
* Scan works
* Empty folder does not crash
* Preview tree appears
* Folder checkbox toggles child files
* Unticked files stay put
* Move creates folders
* Move does not overwrite files
* Duplicate filename creates safe filename
* Locked file does not crash app
* Undo works
* Undo does not overwrite existing files
* Settings persist
* README explains usage

---

## 11. Git Workflow

Use one weekend branch for speed:

```bash
git checkout -b weekend-v1
```

Commit after every feature.

Suggested commits:

```text
chore: create WPF solution structure
feat(scanner): scan downloads folder
feat(grouping): suggest folders from rules
feat(preview): add checkbox move preview tree
feat(move): move selected files safely
feat(undo): restore last move operation
feat(settings): persist folder preferences
test: cover grouping move and undo behavior
chore(release): prepare V1 release package
```

Do not let Claude merge to main.

---

## 12. Final Rule

Do not build the app imagined in your head.

Build the smallest version that users can safely use.

The V1 win condition:

* 10 people can download it
* 10 people can open it
* 10 people can scan their Downloads folder
* at least 3 people say it is useful
