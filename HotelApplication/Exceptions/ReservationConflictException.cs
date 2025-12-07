using HotelApplication.Models;

namespace HotelApplication.Exceptions;

/// <summary>
/// Thrown when a new reservation conflicts with an existing reservation
/// in the reservation book.
/// </summary>
public class ReservationConflictException : Exception
{
    /// <summary>
    /// Gets the existing reservation that caused the conflict.
    /// </summary>
    public Reservation ExistingReservation { get; }

    /// <summary>
    /// Gets the incoming reservation that triggered the conflict.
    /// </summary>
    public Reservation IncomingReservation { get; }

    /// <summary>
    /// Initializes a new instance of the <see cref="ReservationConflictException"/> class.
    /// </summary>
    /// <param name="existingReservation">The reservation that already exists</param>
    /// <param name="incomingReservation">The reservation that caused the conflict</param>
    public ReservationConflictException(Reservation existingReservation, Reservation incomingReservation)
    {
        ExistingReservation = existingReservation;
        IncomingReservation = incomingReservation;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ReservationConflictException"/> class
    /// with a specified error message.
    /// </summary>
    /// <param name="message">The message describing the error</param>
    /// <param name="existingReservation">The reservation that already exists</param>
    /// <param name="incomingReservation">The reservation that caused the conflict</param>
    public ReservationConflictException(string message, Reservation existingReservation, Reservation incomingReservation) 
        : base(message)
    {
        ExistingReservation = existingReservation;
        IncomingReservation = incomingReservation;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ReservationConflictException"/> class
    /// with a specified error message and inner exception.
    /// </summary>
    /// <param name="message">The message describing the error</param>
    /// <param name="inner">The inner exception that caused this exception</param>
    /// <param name="existingReservation">The reservation that already exists</param>
    /// <param name="incomingReservation">The reservation that caused the conflict</param>
    public ReservationConflictException(string message, Exception inner, Reservation existingReservation, Reservation incomingReservation) 
        : base(message, inner)
    {
        ExistingReservation = existingReservation;
        IncomingReservation = incomingReservation;
    }
}
