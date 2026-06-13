using System.Windows;
using DownloadsOrganizer.App.Controllers;

namespace DownloadsOrganizer.App.Windows;

public partial class MainWindow : Window
{
    private MainWindowController Controller
    {
        set => DataContext = value;
    }

    public MainWindow()
    {
        InitializeComponent();
        Controller = new MainWindowController();
    }
}