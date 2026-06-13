using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace DownloadsOrganizer.App.ViewModels;

public class MainViewModel : INotifyPropertyChanged
{
    public string Title => "Downloads Organizer";

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? name = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
}
