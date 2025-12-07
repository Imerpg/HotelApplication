using System.Configuration;
using System.Data;
using System.Windows;
using HotelApplication.Exceptions;
using HotelApplication.Models;
using HotelApplication.ViewModels;

namespace HotelApplication;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        MainWindow mainWindow = new MainWindow()
        {
            DataContext = new MainViewModel()
        };
        mainWindow.Show();
        base.OnStartup(e);
    }
}