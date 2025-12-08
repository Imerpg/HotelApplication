using System.Windows.Input;
using HotelApplication.Commands;
using HotelApplication.Models;
using HotelApplication.Services;

namespace HotelApplication.ViewModels;

/// <summary>
/// ViewModel responsible for capturing user input required
/// to create a new reservation.
/// Exposes form fields and commands for submission and cancellation.
/// </summary>
public class AddReservationViewModel : ViewModelBase
{
    private string? _username;
    /// <summary>
    /// The username of the guest making the reservation.
    /// </summary>
    public string? Username
    {
        get => _username;
        set
        {
            _username = value;
            OnPropertyChanged(nameof(Username));
        }
    }

    private int _floorNo;
    /// <summary>
    /// The floor number of the selected room.
    /// </summary>
    public int FloorNo
    {
        get => _floorNo;
        set
        {
            _floorNo = value;
            OnPropertyChanged(nameof(FloorNo));
        }
    }

    private int _roomNo;
    /// <summary>
    /// The room number selected for the reservation.
    /// </summary>
    public int RoomNo
    {
        get => _roomNo;
        set
        {
            _roomNo = value;
            OnPropertyChanged(nameof(RoomNo));
        }
    }

    private DateTime _startDate = DateTime.Now;
    /// <summary>
    /// The start date of the reservation period.
    /// Defaults to the current date.
    /// </summary>
    public DateTime StartDate
    {
        get => _startDate;
        set
        {
            _startDate = value;
            OnPropertyChanged(nameof(StartDate));
        }
    }

    private DateTime _endDate = DateTime.Now;
    /// <summary>
    /// The end date of the reservation period.
    /// Defaults to the current date.
    /// </summary>
    public DateTime EndDate
    {
        get => _endDate;
        set
        {
            _endDate = value;
            OnPropertyChanged(nameof(EndDate));
        }
    }

    /// <summary>
    /// Command executed to submit the reservation form.
    /// </summary>
    public ICommand SubmitCommand { get; }

    /// <summary>
    /// Command executed to cancel and return to the reservations view.
    /// </summary>
    public ICommand CancelCommand { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="AddReservationViewModel"/> class.
    /// Configures command bindings for form submission and cancellation.
    /// </summary>
    public AddReservationViewModel(Hotel hotel, NavigationService reservationViewNavigationService)
    {
        SubmitCommand = new AddReservationCommand(this, hotel, reservationViewNavigationService);
        CancelCommand = new NavigateCommand(reservationViewNavigationService);
    }
}