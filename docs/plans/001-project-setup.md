# 001 — Project Setup

## Goal

Get a buildable WPF .NET 8 solution with a test project and basic MVVM wiring.
No real features yet. Just a shell that opens and compiles.

---

## Acceptance Criteria

- [ ] `dotnet build` passes with no errors
- [ ] App launches and shows a blank main window
- [ ] Test project exists and `dotnet test` passes
- [ ] Basic MVVM wiring: MainWindow binds to MainViewModel
- [ ] Folder structure matches the plan

---

## Folder Structure To Create

```
src/
  DownloadsOrganizer.App/
    Views/
      MainWindow.xaml
      MainWindow.xaml.cs
    ViewModels/
      MainViewModel.cs
    Models/          (empty for now)
    Services/        (empty for now)
    App.xaml
    App.xaml.cs
    DownloadsOrganizer.App.csproj
  DownloadsOrganizer.Tests/
    DownloadsOrganizer.Tests.csproj
DownloadsOrganizer.sln
```

---

## What Gets Built

### App project
- WPF .NET 8 project
- `App.xaml` — entry point
- `MainWindow.xaml` — blank window, title "Downloads Organizer"
- `MainViewModel.cs` — empty class, just a stub with a `Title` property
- `MainWindow.xaml.cs` — sets DataContext to MainViewModel, nothing else

### Test project
- xUnit test project
- One placeholder test that passes (confirms test runner works)

### Solution file
- References both projects

---

## What Does NOT Get Built Here

- No scanning logic
- No grouping logic
- No file moving
- No services
- No real UI controls beyond the window title

---

## Files To Create

| File | Purpose |
|---|---|
| `DownloadsOrganizer.sln` | Solution file |
| `src/DownloadsOrganizer.App/DownloadsOrganizer.App.csproj` | WPF app project |
| `src/DownloadsOrganizer.App/App.xaml` | App entry point |
| `src/DownloadsOrganizer.App/App.xaml.cs` | App code-behind |
| `src/DownloadsOrganizer.App/Views/MainWindow.xaml` | Main window UI |
| `src/DownloadsOrganizer.App/Views/MainWindow.xaml.cs` | Sets DataContext |
| `src/DownloadsOrganizer.App/ViewModels/MainViewModel.cs` | Stub ViewModel |
| `src/DownloadsOrganizer.Tests/DownloadsOrganizer.Tests.csproj` | Test project |
| `src/DownloadsOrganizer.Tests/PlaceholderTest.cs` | One passing test |

---

## Build Commands

```bash
dotnet build
dotnet test
```

Both must pass before this step is complete.

---

## UI Styling

- Default WPF controls only — no third-party UI libraries
- No custom colors, gradients, or rounded corners
- Standard Windows fonts and button styles
- Looks like a native Windows utility app (similar to system dialogs)

---

## Commit Message

```
chore: create WPF solution structure
```
