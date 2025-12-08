using System.Collections.ObjectModel;
using System.Windows.Input;
using HotelApplication.Commands;
using HotelApplication.Models;
using HotelApplication.Services;
using HotelApplication.Stores;

namespace HotelApplication.ViewModels;

/// <summary>
/// ViewModel responsible for displaying a list of reservations.
/// Provides commands for adding new reservations and exposes the collection
/// of reservations to the view.
/// </summary>
public class ReservationListViewModel : ViewModelBase
{
    private readonly ObservableCollection<ReservationViewModel> _reservations;
    private readonly Hotel _hotel;

    /// <summary>
    /// Exposes the list of reservations to the view.
    /// This is read-only and backed by an ObservableCollection.
    /// </summary>
    public IEnumerable<ReservationViewModel> Reservations => _reservations;

    /// <summary>
    /// Command executed to navigate to the Add Reservation view.
    /// </summary>
    public ICommand AddReservationCommand { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ReservationListViewModel"/> class.
    /// </summary>
    /// <param name="hotel">The hotel model containing the reservations.</param>
    /// <param name="addReservationViewNavigationService">
    /// NavigationService used to navigate to the Add Reservation view.
    /// </param>
    public ReservationListViewModel(Hotel hotel, NavigationService addReservationViewNavigationService)
    {
        _hotel = hotel;
        _reservations = new ObservableCollection<ReservationViewModel>();

        AddReservationCommand = new NavigateCommand(addReservationViewNavigationService);

        // Populate the reservations list from the hotel model.
        UpdateReservations();
    }

    /// <summary>
    /// Refreshes the Reservations collection to reflect the current state of the Hotel model.
    /// </summary>
    private void UpdateReservations()
    {
        _reservations.Clear();

        foreach (var reservation in _hotel.GetReservations())
        {
            _reservations.Add(new ReservationViewModel(reservation));
        }
    }
}
