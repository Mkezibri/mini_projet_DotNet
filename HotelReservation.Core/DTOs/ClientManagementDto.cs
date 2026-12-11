namespace HotelReservation.Core.DTOs;

public sealed class ClientManagementDto
{
    public int IdClient { get; init; }
    public int IdUtilisateur { get; init; }
    public string Nom { get; init; } = "";
    public string Prenom { get; init; } = "";
    public string Email { get; init; } = "";
    public string Telephone { get; init; } = "";
    public string Adresse { get; init; } = "";
    public DateTime DateInscription { get; init; }
}
