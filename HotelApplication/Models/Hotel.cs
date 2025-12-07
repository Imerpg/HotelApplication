namespace HotelApplication.Models;

/// <summary>
/// Represents a hotel containing a reservation book
/// and exposing methods to manage reservations.
/// </summary>
/// <param name="name">The name of the hotel</param>
public class Hotel(string name)
{
    /// <summary>
    /// Gets the name of the hotel.
    /// </summary>
    public string Name { get; } = name;

    private readonly ReservationBook _reservationBook = new();

    /// <summary>
    /// Retrieves all reservations stored in the reservation book.
    /// Note: This method does not filter by username.
    /// </summary>
    /// <param name="username">Unused parameter</param>
    /// <returns>All reservations in the hotel</returns>
    public IEnumerable<Reservation> GetReservationsForUser(string username)
        => _reservationBook.GetReservations();

    /// <summary>
    /// Adds a reservation to the hotel after validating
    /// it does not conflict with existing reservations.
    /// </summary>
    /// <param name="reservation">The reservation to add</param>
    /// <exception cref="ReservationConflitException">
    /// Thrown when the reservation conflicts with an existing reservation
    /// </exception>
    public void AddReservation(Reservation reservation)
        => _reservationBook.AddReservation(reservation);
}