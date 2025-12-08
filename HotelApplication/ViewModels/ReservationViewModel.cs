using HotelApplication.Models;

namespace HotelApplication.ViewModels;

/// <summary>
/// ViewModel representing a single reservation.
/// Exposes reservation data in a format suitable for display in the UI.
/// </summary>
public class ReservationViewModel : ViewModelBase
{
    private readonly Reservation _reservation;

    /// <summary>
    /// Gets the username of the guest associated with this reservation.
    /// </summary>
    public string Username => _reservation.Username;

    /// <summary>
    /// Gets the check-in/start date of the reservation, formatted as "dd/MM/yyyy".
    /// </summary>
    public string StartDate => _reservation.StartDate.ToString("dd/MM/yyyy");

    /// <summary>
    /// Gets the check-out/end date of the reservation, formatted as "dd/MM/yyyy".
    /// </summary>
    public string EndDate => _reservation.EndDate.ToString("dd/MM/yyyy");

    /// <summary>
    /// Gets the reserved room as a string (typically "FloorNo - RoomNo").
    /// </summary>
    public string Room => _reservation.Room.ToString();

    /// <summary>
    /// Initializes a new instance of the <see cref="ReservationViewModel"/> class.
    /// </summary>
    /// <param name="reservation">The underlying reservation model to wrap.</param>
    public ReservationViewModel(Reservation reservation)
    {
        _reservation = reservation;
    }
}