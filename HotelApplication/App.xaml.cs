using System.Configuration;
using System.Data;
using System.Windows;
using HotelApplication.Exceptions;
using HotelApplication.Models;

namespace HotelApplication;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
    protected override void OnStartup(StartupEventArgs e)
    {
        Hotel hotel = new Hotel("ImerRoom");

        try
        {
            hotel.AddReservation(new Reservation(
                "Rémi",
                new Room(5, 25),
                new DateTime(2000, 1, 1),
                new DateTime(2000, 1, 2)));

            hotel.AddReservation(new Reservation(
                "Rémi",
                new Room(5, 25),
                new DateTime(2000, 1, 2),
                new DateTime(2000, 1, 4)));
        }
        catch (ReservationConflictException reservationConflictException)
        {
            
        }

        IEnumerable<Reservation> reservations = hotel.GetReservationsForUser("Rémi");
        
        base.OnStartup(e);
    }
}