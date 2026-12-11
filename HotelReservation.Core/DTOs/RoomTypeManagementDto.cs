namespace HotelReservation.Core.DTOs;

public sealed class RoomTypeManagementDto
{
    public int IdType { get; init; }
    public string Nom { get; init; } = "";
    public string Description { get; init; } = "";
    public int Capacite { get; init; }
}
