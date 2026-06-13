using System.Windows;
using DownloadsOrganizer.App.Controllers;

namespace DownloadsOrganizer.App.Screens;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}
