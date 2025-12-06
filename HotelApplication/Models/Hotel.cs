namespace HotelApplication.Models;

public class Hotel(string name)
{
    /// <summary>
    /// Name of Hotel
    /// </summary>
    public string Name { get; } = name;
    
    private readonly ReservationBook _reservationBook = new();
    
    /// <summary>
    /// Get reservation for the user
    /// </summary>
    /// <param name="username">The username of the user</param>
    /// <returns>The reservation for the user</returns>
    public IEnumerable<Reservation> GetReservationsForUser(string username) 
        => _reservationBook.GetReservationsForUser(username);
    
    /// <summary>
    /// Add a reservation in reservationBook
    /// </summary>
    /// <param name="reservation">The incoming reservation</param>
    /// <exception cref="ReservationConflitException"/>
    public void AddReservation(Reservation reservation)  
        => _reservationBook.AddReservation(reservation);
}