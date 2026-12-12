namespace HotelReservation.Core.DTOs;

public sealed class ClientRoomDto
{
    public int IdChambre { get; init; }
    public string Numero { get; init; } = "";
    public int Etage { get; init; }
    public string Type { get; init; } = "";
    public string? Description { get; init; }
    public int Capacite { get; init; }
    public decimal PrixParNuit { get; init; }
    public string Statut { get; init; } = "";
    public string PhotoUrl { get; init; } = "";
    public string Equipements { get; init; } = "";
    public bool EnMaintenance { get; init; }
    public string Disponibilite { get; set; } = "";
}
