using HotelApplication.Models;

namespace HotelApplication.ViewModels;

public class ReservationViewModel : ViewModelBase
{
    private readonly Reservation _reservation;

    /// <summary>
    /// Gets the username associated with the reservation.
    /// </summary>
    public string Username => _reservation.Username;

    /// <summary>
    /// Gets the check-in date of the reservation.
    /// </summary>
    public string StartDate  => _reservation.StartDate.ToString("dd/MM/yyyy");

    /// <summary>
    /// Gets the check-out date of the reservation.
    /// </summary>
    public string EndDate => _reservation.EndDate.ToString("dd/MM/yyyy");

    /// <summary>
    /// Gets the reserved room.
    /// </summary>
    public string Room => _reservation.Room.ToString();

    public ReservationViewModel(Reservation reservation)
    {
        _reservation = reservation;
    }
}