using System.Collections.ObjectModel;
using System.Windows.Input;
using HotelApplication.Commands;
using HotelApplication.Models;
using HotelApplication.Services;
using HotelApplication.Stores;

namespace HotelApplication.ViewModels;

public class ReservationListViewModel : ViewModelBase
{
    private readonly ObservableCollection<ReservationViewModel> _reservations;
    private readonly Hotel _hotel;

    public IEnumerable<ReservationViewModel> Reservations => _reservations;
    
    public ICommand AddReservationCommand { get; }

    public ReservationListViewModel(Hotel hotel, NavigationService addReservationViewNavigationService)
    {
        _hotel = hotel;
        _reservations = new ObservableCollection<ReservationViewModel>();
        AddReservationCommand = new NavigateCommand(addReservationViewNavigationService);

        UpdateReservations();
    }

    private void UpdateReservations()
    {
        _reservations.Clear();

        foreach (var reservation in _hotel.GetReservations())
        {
            _reservations.Add(new ReservationViewModel(reservation));
        }
    }
}