using System.ComponentModel;
using System.Windows;
using HotelApplication.Exceptions;
using HotelApplication.Models;
using HotelApplication.Services;
using HotelApplication.ViewModels;
using HotelApplication.Views;

namespace HotelApplication.Commands;

public class AddReservationCommand : CommandBase
{
    private readonly AddReservationViewModel _addReservationViewModel;
    private readonly Hotel _hotel;
    private readonly NavigationService _reservationViewNavigationService;

    public AddReservationCommand(AddReservationViewModel addReservationViewModel, Hotel hotel, NavigationService reservationViewNavigationService)
    {
        _addReservationViewModel = addReservationViewModel;
        _hotel = hotel;

        _reservationViewNavigationService = reservationViewNavigationService;
        _addReservationViewModel.PropertyChanged += OnViewModelPropertyChaged;
    }

    public override bool CanExecute(object? parameter)
    {
        return !string.IsNullOrEmpty(_addReservationViewModel.Username) 
               && _addReservationViewModel is { FloorNo: >= 0, RoomNo: >= 0 }
               && base.CanExecute(parameter);
    }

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
            MessageBox.Show("Successfully added reservation", 
                "Succes", MessageBoxButton.OK, MessageBoxImage.Information);
            
            _reservationViewNavigationService.Navigate();
        }
        catch (ReservationConflictException e)
        {
            MessageBox.Show("This Room is already taken.", 
                "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        }

    }
    
    private void OnViewModelPropertyChaged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(_addReservationViewModel.Username)
            || e.PropertyName == nameof(_addReservationViewModel.RoomNo)
            || e.PropertyName == nameof(_addReservationViewModel.FloorNo))
        {
            OnCanExecuteChanged();
        }
    }
    
}