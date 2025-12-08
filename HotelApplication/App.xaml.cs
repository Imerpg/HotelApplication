using System.Configuration;
using System.Data;
using System.Windows;
using HotelApplication.Exceptions;
using HotelApplication.Models;
using HotelApplication.Services;
using HotelApplication.Stores;
using HotelApplication.ViewModels;

namespace HotelApplication;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    private readonly Hotel _hotel = new("Imer Sleep's");
    private readonly NavigationStore _navigationStore = new();

    protected override void OnStartup(StartupEventArgs e)
    {
        _navigationStore.CurrentViewModel = CreateReservationListViewModel();
        
        MainWindow mainWindow = new MainWindow()
        {
            DataContext = new MainViewModel(_navigationStore)
        };
        mainWindow.Show();
        base.OnStartup(e);
    }

    private AddReservationViewModel CreateAddReservationViewModel()
    {
        return new AddReservationViewModel(
            _hotel, 
            new NavigationService(
                _navigationStore,
                CreateReservationListViewModel)
            );
    }

    private ReservationListViewModel CreateReservationListViewModel()
    {
        return new ReservationListViewModel(
            _hotel,
            new NavigationService(
                _navigationStore,
                CreateAddReservationViewModel)
            );
    }
}