using System.Windows.Input;
using HotelApplication.Commands;
using HotelApplication.Models;
using HotelApplication.Services;
using HotelApplication.Stores;

namespace HotelApplication.ViewModels;

public class AddReservationViewModel : ViewModelBase
{
    private string _username;
    public string Username
    {
        get => _username;
        set
        {
            _username = value;
            OnPropertyChanged(nameof(Username));
        }
    }

    private int _floorNo;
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
    public DateTime StartDate
    {
        get => _startDate;
        set
        {
            _startDate = value;
            OnPropertyChanged(nameof(StartDate));
        }
    }
    
    private DateTime _endDate =  DateTime.Now;
    public DateTime EndDate
    {
        get => _endDate;
        set
        {
            _endDate = value;
            OnPropertyChanged(nameof(EndDate));
        }
    }
    
    public ICommand SubmitCommand { get; }
    public ICommand CancelCommand { get; }

    public AddReservationViewModel(Hotel hotel, NavigationService reservationViewNavigationService)
    {
        SubmitCommand = new AddReservationCommand(this, hotel, reservationViewNavigationService);
        CancelCommand = new NavigateCommand(reservationViewNavigationService);
    }

}