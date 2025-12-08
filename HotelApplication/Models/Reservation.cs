namespace HotelApplication.Models;

/// <summary>
/// Represents a hotel reservation made by a user.
/// Contains room information, check-in/check-out dates,
/// and logic to detect overlapping reservations.
/// </summary>
/// <param name="username">The username of the guest</param>
/// <param name="room">The reserved room</param>
/// <param name="checkIn">The start date of the stay</param>
/// <param name="checkOut">The end date of the stay</param>
public class Reservation(string? username, Room room, DateTime checkIn, DateTime checkOut)
{
    /// <summary>
    /// Gets the username associated with the reservation.
    /// </summary>
    public string? Username { get; } = username;

    /// <summary>
    /// Gets the check-in date of the reservation.
    /// </summary>
    public DateTime StartDate { get; } = checkIn;

    /// <summary>
    /// Gets the check-out date of the reservation.
    /// </summary>
    public DateTime EndDate { get; } = checkOut;

    /// <summary>
    /// Gets the duration of the stay.
    /// </summary>
    public TimeSpan CheckInTime => EndDate.Subtract(StartDate);

    /// <summary>
    /// Gets the reserved room.
    /// </summary>
    public Room Room { get; } = room;

    /// <summary>
    /// Checks whether the two reservations overlap.
    /// A conflict occurs when:
    /// - Both reservations are for the same room
    /// - Their date ranges intersect
    /// </summary>
    /// <param name="reservation">The reservation to compare with</param>
    /// <returns>true if the reservations conflict; otherwise false</returns>
    public bool Conflicts(Reservation reservation)
    {
        if (reservation.Room != Room)
        {
            return false;
        }

        return reservation.StartDate < EndDate || reservation.EndDate < StartDate;
    }
}