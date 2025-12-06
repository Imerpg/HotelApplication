namespace HotelApplication.Models;

public class Room(int floorNumber, int roomNumber)
{
    public int FloorNumber { get; } = floorNumber;
    public int RoomNumber { get; } = roomNumber;

    public override string ToString()
    {
        return $"{FloorNumber}-{RoomNumber}";
    }

    public override bool Equals(object? obj)
    {
        return obj is Room room && FloorNumber == room.FloorNumber && RoomNumber == room.RoomNumber;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(FloorNumber, RoomNumber);
    }
    
    public static bool operator ==(Room room1, Room room2) {
        if (room1 is null && room2 is null)
        {
            return true;
        }
        
        return !(room1 is null) && room1.Equals(room2);
    }

    public static bool operator !=(Room room1, Room room2)
    {
        return !(room1 == room2);
    }
}