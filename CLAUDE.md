# CLAUDE.md

## Project

This is a WPF .NET 8 desktop app called Downloads Organizer.

The app helps users safely organize a messy Downloads folder.

It scans a folder, groups files into suggested folders using deterministic rules, shows a checkbox-based preview tree, moves only approved files, handles duplicate filenames safely, logs move operations, and supports undo for the last move.

## Current Priority

Build a small, safe V1.

Prefer simple, working, testable code over complex architecture.

If a feature does not directly help users safely clean Downloads, do not add it.

## Non-Negotiable Rules

* Plan before editing.
* Inspect existing files before changing anything.
* Do not modify unrelated files.
* Do not add out-of-scope features.
* Do not add AI classification.
* Do not add a database.
* Do not add login, accounts, or cloud sync.
* Do not add analytics.
* Do not add background services.
* Keep file-system logic out of WPF code-behind.
* Services should be testable without launching the WPF app.
* Always summarize changed files after editing.
* Always suggest build/test commands after changes.
* Never add Co-Authored-By or any Claude/Anthropic credit to commit messages.

## Architecture

Use simple MVVM.

* Views contain XAML UI only.
* ViewModels contain UI state and commands.
* Services contain business logic and file-system logic.
* Models contain simple data structures.
* Tests cover core services.

The intended flow is:

```text
View
  -> ViewModel
    -> Service
      -> File system
```

Do not put scanning, grouping, moving, duplicate handling, undo, settings, or logging logic in XAML code-behind.

## Core Services

Expected services:

* `FileScannerService`
* `FileGroupingService`
* `MovePlannerService`
* `FileMoveService`
* `UndoService`
* `SettingsService`
* `LoggingService`

Keep services focused. Do not create large god classes.

## Core Models

Expected models:

* `ScannedFile`
* `SuggestedFolder`
* `PreviewFolderNode`
* `PreviewFileNode`
* `MovePlan`
* `MoveOperation`
* `MoveResult`
* `AppSettings`

Use simple models. Do not over-engineer the domain model.

## Safety Requirements

This app moves user files. Safety is the highest priority.

Rules:

1. Never delete files.
2. Never move files without preview.
3. Never overwrite files.
4. Handle duplicate filenames by generating a safe destination path.
5. Handle locked files and file-system errors without crashing.
6. Log successful move operations.
7. Support undo for the most recent move operation.
8. Undo must not overwrite existing files.
9. Show clear errors for failed files.

## Grouping Rules

Use deterministic rules only.

Apply keyword rules before extension fallback rules.

Keyword priority:

1. `SIT210`, `SIT102`, `SIT` → `University`
2. `invoice`, `receipt`, `tax`, `bill` → `Finance`
3. `resume`, `cv`, `cover letter` → `Career`
4. `screenshot`, `screen shot` → `Screenshots`
5. `assignment`, `report`, `task` → `University`
6. `setup`, `installer` → `Installers`

Extension fallback:

* `.pdf`, `.docx`, `.doc`, `.txt` → `Documents`
* `.jpg`, `.jpeg`, `.png`, `.webp`, `.gif` → `Images`
* `.mp4`, `.mov`, `.mkv`, `.avi` → `Videos`
* `.zip`, `.rar`, `.7z` → `Archives`
* `.exe`, `.msi` → `Installers`
* everything else → `Other`

## Testing Expectations

Add or update tests for core logic when implementing features.

Priority test areas:

* grouping rule priority
* extension fallback grouping
* duplicate destination filename generation
* move planning
* failed move handling
* undo behavior
* undo overwrite prevention

## Workflow

For each feature:

1. Read `PLAN.md`.
2. Read the relevant file in `docs/plans/`.
3. Inspect the existing repo.
4. Propose the smallest implementation plan.
5. Wait for approval before editing, unless explicitly told to implement.
6. Implement only the approved feature.
7. Run or recommend build/test commands.
8. Summarize changed files.

## Response Length Rule

Keep responses to 300 words or less.

I understand information better in small chunks. If the answer needs more than 300 words, stop at a logical point and ask me to say `continue`.

Do not compress important details just to fit the limit. Prioritize clarity, short sections, and step-by-step instructions.

## Response Format After Editing

After making changes, respond with:

```text
Changed files:
- ...

Key decisions:
- ...

Build/test commands:
- ...

Risks or follow-ups:
- ...
```

## Build Commands

Use these commands when relevant:

```bash
dotnet build
dotnet test
```

For release later:

```bash
dotnet publish src/DownloadsOrganizer.App -c Release -r win-x64 --self-contained true
```

## Out of Scope for V1

Do not implement:

* AI classification
* user accounts
* cloud sync
* database
* plugin system
* analytics
* updater
* background folder watcher
* auto-run on startup
* Microsoft Store packaging
* advanced themes
* complex settings UI
