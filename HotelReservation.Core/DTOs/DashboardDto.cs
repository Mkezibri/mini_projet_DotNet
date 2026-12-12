namespace HotelReservation.Core.DTOs;

public sealed class DashboardDto
{
    public int NombreReservations { get; init; }
    public int NombreReservationsDuJour { get; init; }
    public int NombreChambresDisponibles { get; init; }
    public int NombreChambresOccupees { get; init; }
    public int NombreChambres { get; init; }
    public int NombreChambresMaintenance { get; init; }
    public decimal TauxOccupation { get; init; }
    public decimal ChiffreAffaires { get; init; }
    public decimal ValeurReservations { get; init; }
    public int NombrePaiementsEnAttente { get; init; }
    public int NombreArriveesDuJour { get; init; }
    public int NombreDepartsDuJour { get; init; }
}
