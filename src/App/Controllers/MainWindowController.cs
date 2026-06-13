using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using DownloadsOrganizer.App.Helpers;
using DownloadsOrganizer.App.Models;
using DownloadsOrganizer.App.Services;

namespace DownloadsOrganizer.App.Controllers;

public class MainWindowController : INotifyPropertyChanged
{    private readonly FolderScannerService _scanner = new();

    private string _selectedFolder = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile) + @"\Downloads";
    private string _statusMessage = "Ready.";

    public string SelectedFolder
    {
        get => _selectedFolder;
        set { _selectedFolder = value; OnPropertyChanged(); }
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set { _statusMessage = value; OnPropertyChanged(); }
    }

    public ObservableCollection<FoundFile> FoundFiles { get; } = new();

    public ICommand ScanCommand { get; }
    public ICommand BrowseFolderCommand { get; }

    public MainWindowController()
    {
        ScanCommand = new ButtonCommand(ExecuteScan);
        BrowseFolderCommand = new ButtonCommand(ExecuteBrowseFolder);
    }

    private void ExecuteScan()
    {
        FoundFiles.Clear();
        var files = _scanner.Scan(SelectedFolder);
        foreach (var file in files)
            FoundFiles.Add(file);

        StatusMessage = files.Count == 0
            ? "No files found."
            : $"{files.Count} file(s) found.";
    }

    private void ExecuteBrowseFolder()
    {
        var dialog = new System.Windows.Forms.FolderBrowserDialog();
        if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            SelectedFolder = dialog.SelectedPath;
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}