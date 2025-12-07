using System.Collections.ObjectModel;
using System.Windows.Input;
using HotelApplication.Models;

namespace HotelApplication.ViewModels;

public class ReservationListViewModel : ViewModelBase
{
    private readonly ObservableCollection<ReservationViewModel> _reservations;
    
    public IEnumerable<ReservationViewModel> Reservations => _reservations;
    
    public ICommand AddReservationCommand { get; }

    public ReservationListViewModel()
    {
        _reservations = new ObservableCollection<ReservationViewModel>();
        
        _reservations.Add(new ReservationViewModel(new Reservation(
            "Rémi",
            new Room(5, 25),
            new DateTime(2000, 1, 1),
            new DateTime(2000, 1, 2))));
        _reservations.Add(new ReservationViewModel(new Reservation(
            "Rémi",
            new Room(5, 26),
            new DateTime(2000, 1, 1),
            new DateTime(2000, 1, 2))));
        _reservations.Add(new ReservationViewModel(new Reservation(
            "Rémi",
            new Room(5, 25),
            new DateTime(2000, 1, 2),
            new DateTime(2000, 1, 4))));
    }
}