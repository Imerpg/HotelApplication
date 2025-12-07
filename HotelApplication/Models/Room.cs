namespace HotelApplication.Models;

/// <summary>
/// Represents a hotel room identified by its floor number and room number.
/// Provides value-based equality and string formatting.
/// </summary>
/// <param name="floorNumber">The floor on which the room is located</param>
/// <param name="roomNumber">The number identifying the room on that floor</param>
public class Room(int floorNumber, int roomNumber)
{
    /// <summary>
    /// Gets the floor number of the room.
    /// </summary>
    public int FloorNumber { get; } = floorNumber;

    /// <summary>
    /// Gets the room number on the floor.
    /// </summary>
    public int RoomNumber { get; } = roomNumber;

    /// <summary>
    /// Returns a string representation of the room (e.g., "2-15").
    /// </summary>
    public override string ToString()
    {
        return $"{FloorNumber}-{RoomNumber}";
    }

    /// <summary>
    /// Determines whether this room is equal to another object
    /// based on floor and room number.
    /// </summary>
    public override bool Equals(object? obj)
    {
        return obj is Room room &&
               FloorNumber == room.FloorNumber &&
               RoomNumber == room.RoomNumber;
    }

    /// <summary>
    /// Generates a hash code based on floor and room number.
    /// </summary>
    public override int GetHashCode()
    {
        return HashCode.Combine(FloorNumber, RoomNumber);
    }

    /// <summary>
    /// Checks value-based equality between two rooms.
    /// </summary>
    public static bool operator ==(Room room1, Room room2)
    {
        if (room1 is null && room2 is null)
            return true;

        return room1 is not null && room1.Equals(room2);
    }

    /// <summary>
    /// Checks value-based inequality between two rooms.
    /// </summary>
    public static bool operator !=(Room room1, Room room2)
    {
        return !(room1 == room2);
    }
}
