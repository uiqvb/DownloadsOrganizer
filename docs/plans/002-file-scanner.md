# 002 — File Scanner

## Goal

Scan a folder and display the found files in the UI.
No grouping yet. Just read what's in the folder and show it.

---

## Acceptance Criteria

- [ ] Default scan folder is the user's Downloads folder
- [ ] User can type a different folder path
- [ ] User can browse for a folder using a folder picker dialog
- [ ] User clicks Scan and files appear in the UI
- [ ] Each file shows its name and extension
- [ ] Inaccessible or locked files are skipped without crashing
- [ ] Empty folder shows a friendly message, not an error
- [ ] `dotnet build` passes
- [ ] `dotnet test` passes

---

## What Gets Built

### Model — `ScannedFile`
A simple object representing one file found on disk.

```
FullPath      — C:\Users\...\Downloads\invoice_2024.pdf
FileName      — invoice_2024.pdf
Extension     — .pdf
SizeBytes     — 204800
```

### Service — `FileScannerService`
One method: `Scan(string folderPath)` → returns `List<ScannedFile>`

Rules:
- Only scans the top level of the folder (not subfolders) for V1
- Skips files it cannot read (locked, no permission)
- Returns empty list if folder is empty or does not exist

### Controller — `MainViewModel` (updated)
Adds:
- `ScanFolder` property — the folder path string
- `ScannedFiles` property — the list of files to display
- `ScanCommand` — calls `FileScannerService.Scan()`
- `BrowseFolderCommand` — opens folder picker dialog
- `StatusMessage` — e.g. "12 files found" or "No files found"

### Screen — `MainWindow.xaml` (updated)
Adds:
- Scan folder path text box
- Browse button
- Scan button
- A simple list showing scanned file names
- Status message label at the bottom

### Helper — `RelayCommand`
A small reusable class that lets us wire button clicks to methods in the Controller.
Lives in a new `Helpers/` folder.

---

## Folder Structure After This Step

```
src/App/
  Screens/
    MainWindow.xaml
    MainWindow.xaml.cs
  Controllers/
    MainViewModel.cs
  Models/
    ScannedFile.cs
  Services/
    FileScannerService.cs
  Helpers/
    RelayCommand.cs
src/Tests/
  FileScannerServiceTests.cs
```

---

## Files To Create Or Update

| File | Action |
|---|---|
| `Models/ScannedFile.cs` | Create |
| `Services/FileScannerService.cs` | Create |
| `Helpers/RelayCommand.cs` | Create |
| `Controllers/MainViewModel.cs` | Update |
| `Screens/MainWindow.xaml` | Update |
| `Screens/MainWindow.xaml.cs` | Update |
| `Tests/FileScannerServiceTests.cs` | Create |

---

## Tests To Write

- Scan a real temp folder with 3 files → returns 3 ScannedFile objects
- Scan an empty folder → returns empty list, no crash
- Scan a non-existent folder → returns empty list, no crash

---

## What Does NOT Get Built Here

- No grouping logic
- No move planning
- No checkboxes in the preview tree
- No destination folder yet

---

## Build Commands

```bash
dotnet build
dotnet test
```

---

## Commit Message

```
feat(scanner): scan downloads folder and display files
```
