using HotelApplication.Exceptions;

namespace HotelApplication.Models;

public class ReservationBook
{
    public int Id { get; set; }

    private readonly List<Reservation> _reservations = new();

    public IEnumerable<Reservation> GetReservationsForUser(string username)
    {
        return _reservations.Where(r => r.Username == username);
    }

    public void AddReservation(Reservation reservation)
    {
        foreach (var existingReservation in _reservations)
        {
            if (existingReservation.Conflicts(reservation))
            {
                throw new ReservationConflictException(existingReservation,  reservation);
            }
        }
        
        _reservations.Add(reservation);
    }
}