using HotelApplication.Exceptions;

namespace HotelApplication.Models;

/// <summary>
/// Manages a collection of reservations and provides methods
/// to add new reservations with conflict checking.
/// </summary>
public class ReservationBook
{
    private readonly List<Reservation> _reservations = new();

    /// <summary>
    /// Retrieves all reservations in the book.
    /// Note: This method does not filter by username.
    /// </summary>
    /// <returns>A collection of all reservations</returns>
    public IEnumerable<Reservation> GetReservations()
    {
        return _reservations;
    }

    /// <summary>
    /// Adds a new reservation to the reservation book.
    /// Throws an exception if the reservation conflicts with an existing one.
    /// </summary>
    /// <param name="reservation">The reservation to add</param>
    /// <exception cref="ReservationConflictException">
    /// Thrown when the new reservation overlaps with an existing reservation
    /// for the same room
    /// </exception>
    public void AddReservation(Reservation reservation)
    {
        foreach (var existingReservation in _reservations)
        {
            if (existingReservation.Conflicts(reservation))
            {
                throw new ReservationConflictException(existingReservation, reservation);
            }
        }

        _reservations.Add(reservation);
    }
}