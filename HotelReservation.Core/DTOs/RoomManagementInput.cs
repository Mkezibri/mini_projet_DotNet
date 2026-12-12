namespace HotelReservation.Core.DTOs;

public sealed class RoomManagementInput
{
    public int IdChambre { get; init; }
    public string Numero { get; init; } = "";
    public string Type { get; init; } = "";
    public string? Description { get; init; }
    public string Equipements { get; init; } = "";
    public int Etage { get; init; }
    public int Capacite { get; init; }
    public decimal PrixParNuit { get; init; }
    public bool EnMaintenance { get; init; }
}
