using System.ComponentModel;
using System.Windows;
using HotelApplication.Exceptions;
using HotelApplication.Models;
using HotelApplication.Services;
using HotelApplication.ViewModels;

namespace HotelApplication.Commands;

/// <summary>
/// Command responsible for creating and adding a reservation.
/// Validates the ViewModel input, persists the reservation to the Hotel model,
/// and triggers navigation upon success.
/// </summary>
public class AddReservationCommand : CommandBase
{
    private readonly AddReservationViewModel _addReservationViewModel;
    private readonly Hotel _hotel;
    private readonly NavigationService _reservationViewNavigationService;

    /// <summary>
    /// Initializes a new instance of the <see cref="AddReservationCommand"/> class.
    /// Subscribes to ViewModel property changes to update command availability.
    /// </summary>
    public AddReservationCommand(
        AddReservationViewModel addReservationViewModel,
        Hotel hotel,
        NavigationService reservationViewNavigationService)
    {
        _addReservationViewModel = addReservationViewModel;
        _hotel = hotel;
        _reservationViewNavigationService = reservationViewNavigationService;

        // Monitor ViewModel changes to determine if execution conditions have changed.
        _addReservationViewModel.PropertyChanged += OnViewModelPropertyChanged;
    }

    /// <summary>
    /// Determines whether the command can execute.
    /// Ensures that all required fields are valid.
    /// </summary>
    public override bool CanExecute(object? parameter)
    {
        return !string.IsNullOrWhiteSpace(_addReservationViewModel.Username)
               && _addReservationViewModel is { FloorNo: >= 0, RoomNo: >= 0 }
               && base.CanExecute(parameter);
    }

    /// <summary>
    /// Executes the command: creates a new reservation and saves it to the system.
    /// Displays user feedback and handles potential reservation conflicts.
    /// </summary>
    public override void Execute(object? parameter)
    {
        Reservation reservation = new Reservation(
            _addReservationViewModel.Username,
            new Room(_addReservationViewModel.FloorNo, _addReservationViewModel.RoomNo),
            _addReservationViewModel.StartDate,
            _addReservationViewModel.EndDate
        );

        try
        {
            _hotel.AddReservation(reservation);

            MessageBox.Show(
                "Reservation successfully added.",
                "Success",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            // Navigate back to the reservations view.
            _reservationViewNavigationService.Navigate();
        }
        catch (ReservationConflictException)
        {
            MessageBox.Show(
                "This room is already reserved.",
                "Error",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    /// <summary>
    /// Handles ViewModel property changes affecting command availability.
    /// When relevant fields change, triggers reevaluation of CanExecute.
    /// </summary>
    private void OnViewModelPropertyChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(_addReservationViewModel.Username)
            || e.PropertyName == nameof(_addReservationViewModel.RoomNo)
            || e.PropertyName == nameof(_addReservationViewModel.FloorNo))
        {
            OnCanExecuteChanged();
        }
    }
}
