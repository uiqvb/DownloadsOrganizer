using System.Windows;
using DownloadsOrganizer.App.ViewModels;

namespace DownloadsOrganizer.App.Views;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = new MainViewModel();
    }
}
