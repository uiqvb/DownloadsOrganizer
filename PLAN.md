# PLAN.md — Downloads Organizer V1

## 1. Mission

Build a small, safe Windows desktop app that helps users clean their Downloads folder.

The app scans a folder, suggests destination folders, shows a preview, lets the user untick files or reassign them, moves only approved files, handles errors safely, and supports undo for the last move.

This is a focused V1, not a general file-management platform.

Core rule:

If a feature does not help users safely clean Downloads, cut it.

---

## 2. V1 Scope

### Must Have

* WPF + .NET 8 desktop app
* Scan a selected folder, defaulting to the user's Downloads folder
* Group files into suggested folders using deterministic rules
* Show a preview tree before moving anything
* Checkbox beside each suggested folder
* Checkbox beside each file
* User can untick files or folders before organizing
* User can right-click a file and reassign it to a different folder
* Move only selected files
* Handle duplicate filenames without overwriting
* Handle locked files and file-system errors without crashing
* Log every move operation
* Undo the last move operation
* Basic settings:

  * scan folder
  * destination folder
  * user-defined keyword rules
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
10. User right-clicks files to reassign them to different folders if needed.
11. User clicks Organize.
12. App moves selected files only.
13. App shows success and failure summary.
14. User can click Undo Last Move.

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

## 5. Grouping Rules (FINAL)

Two layers. Keyword rules run first. Extension fallback runs if no keyword matched.

### Layer 1 — User-Defined Keyword Rules

User defines keyword + folder name pairs in settings.

Examples:
* `SIT102` → `University`
* `invoice` → `Finance`

Matching is normalized: strip spaces, lowercase before comparing.
* `SIT102`, `SIT 102`, `sit102` all match the keyword `SIT102`

### Layer 2 — Extension Fallback

* `.pdf`, `.docx`, `.doc`, `.txt` → `Documents`
* `.jpg`, `.jpeg`, `.png`, `.webp`, `.gif` → `Images`
* `.mp4`, `.mov`, `.mkv`, `.avi` → `Videos`
* `.zip`, `.rar`, `.7z` → `Archives`
* `.exe`, `.msi` → `Installers`
* Everything else → `Other`

---

## 6. Preview Tree (FINAL)

* Checkbox tree: folders with file children
* Checking/unchecking a folder toggles all its children
* User can untick individual files
* Right-click any file → "Move to..." context menu:
  * List of existing preview folders
  * "Create new folder..." — user types a name, folder is created at destination
  * "Browse to folder..." — Windows FolderBrowserDialog, any path on disk
* MovePlannerService handles three destination types:
  * Suggested (from grouping rules)
  * Reassigned to an existing preview folder
  * Reassigned to an arbitrary disk path (browse)

---

## 7. UI Layout (FINAL)

Single main window. Top-to-bottom flow.

```
┌─────────────────────────────────────────┐
│  Downloads Organizer                     │
├─────────────────────────────────────────┤
│  Scan Folder:  [C:\Users\...\Downloads] [Browse] │
│  Dest Folder:  [C:\Users\...\Organized] [Browse] │
│                                          │
│  [Scan]                                  │
├─────────────────────────────────────────┤
│  Preview                                 │
│                                          │
│  ☑ Documents                            │
│    ☑ invoice_march.pdf                  │
│    ☑ resume_2024.pdf                    │
│  ☑ Images                               │
│    ☑ holiday.jpg                        │
│  ☑ University                           │
│    ☑ SIT102_notes.pdf                   │
│                                          │
├─────────────────────────────────────────┤
│  12 files selected                       │
│                                          │
│  [Organize]          [Undo Last Move]    │
└─────────────────────────────────────────┘
```

After organize, the preview area shows a results summary:

```
✓ 11 files moved successfully
✗ 1 file failed — invoice_old.pdf (file was locked)
```

---

## 8. Target Repo Structure

```text
DownloadsOrganizer/
├─ src/
│  ├─ DownloadsOrganizer.App/
│  │  ├─ Views/
│  │  ├─ ViewModels/
│  │  ├─ Models/
│  │  ├─ Services/
│  │  └─ App.xaml
│  └─ DownloadsOrganizer.Tests/
├─ docs/
│  ├─ plans/
│  ├─ architecture/
│  ├─ testing/
│  ├─ release-notes/
│  └─ user-feedback/
├─ CLAUDE.md
├─ PLAN.md
└─ README.md
```

---

## 9. Architecture (FINAL)

Simple MVVM. No DI container. No framework.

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
* Services contain all business logic.
* Models are simple data objects.
* Core services must be testable without launching WPF.
* Settings stored in JSON.
* Move history stored in a JSON log.

---

## 10. Core Models

* `ScannedFile` — FullPath, FileName, Extension, SizeBytes
* `SuggestedFolder` — FolderName, Files
* `PreviewFolderNode` — FolderName, IsChecked, Children
* `PreviewFileNode` — FileName, IsChecked, SourcePath, DestinationOverride
* `MovePlan` — Operations
* `MoveOperation` — SourcePath, DestinationPath
* `MoveResult` — Operation, Success, ErrorMessage
* `AppSettings` — ScanFolder, DestinationFolder, KeywordRules
* `KeywordRule` — Keyword, FolderName

---

## 11. Core Services

* `FileScannerService` — scan folder, return ScannedFile list, skip locked files
* `FileGroupingService` — apply keyword rules then extension fallback, normalize keywords
* `MovePlannerService` — build MovePlan from checked files, handle duplicates, respect destination overrides
* `FileMoveService` — execute MovePlan, per-file error handling, call LoggingService
* `UndoService` — read last log, restore files, skip if destination would be overwritten
* `LoggingService` — write move operations to JSON log
* `SettingsService` — read/write AppSettings JSON

---

## 12. Core ViewModels

* `MainViewModel` — ScanFolder, DestinationFolder, IsScanning, IsOrganizing, PreviewFolders, StatusMessage, CanOrganize, CanUndo, ScanCommand, OrganizeCommand, UndoCommand, BrowseScanFolder, BrowseDestination
* `PreviewFolderViewModel` — FolderName, IsChecked (toggles children), Children
* `PreviewFileViewModel` — FileName, IsChecked, DestinationFolder (null = use suggested)

---

## 13. Build Order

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

* extension fallback works
* user keyword rules run before extension fallback
* keyword normalization works (SIT102 / SIT 102 / sit102 all match)
* unknown files go to `Other`
* unit tests cover rule priority and normalization

### 004 — Preview Tree

Goal: user can review, untick, and reassign files.

Acceptance criteria:

* files appear under suggested folders
* folder checkbox toggles child files
* user can untick individual files
* right-click → Move to... → existing folder works
* right-click → Create new folder works
* right-click → Browse to folder works
* move plan uses only checked files with correct destinations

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
* user keyword rules persist
* README explains usage
* release ZIP is created

---

## 14. Testing Checklist

Before sending to users:

* App opens
* Scan works
* Empty folder does not crash
* Preview tree appears
* Folder checkbox toggles child files
* Unticked files stay put
* Right-click reassignment works
* Move creates folders
* Move does not overwrite files
* Duplicate filename creates safe filename
* Locked file does not crash app
* Undo works
* Undo does not overwrite existing files
* Keyword rules match with different casing and spacing
* Settings persist

---

## 15. Git Workflow

Use one weekend branch for speed:

```bash
git checkout -b weekend-v1
```

Commit after every feature.

Do not merge to main without review.

---

## 16. Final Rule

Build the smallest version that users can safely use.

The V1 win condition:

* 10 people can download it
* 10 people can open it
* 10 people can scan their Downloads folder
* at least 3 people say it is useful
