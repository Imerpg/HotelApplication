namespace HotelApplication.Models;

public class Reservation(string username, Room room, DateTime checkIn, DateTime checkOut)
{
    public string Username { get; } = username;

    public DateTime CheckIn { get; } = checkIn;
    public DateTime CheckOut { get; } = checkOut;
    
    public TimeSpan CheckInTime => CheckOut.Subtract(CheckIn);
    
    public Room Room { get; } = room;

    public bool Conflicts(Reservation reservation)
    {
        if (reservation.Room != Room)
        {
            return false;
        }
        
        return reservation.CheckIn < CheckOut || reservation.CheckOut < CheckIn;
    }
}