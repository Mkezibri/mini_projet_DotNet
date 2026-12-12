using HotelReservation.Core.DTOs;
using HotelReservation.Core.Interfaces;
using HotelReservation.Data.Database;
using Microsoft.Data.SqlClient;

namespace HotelReservation.Data.Services;

public sealed class DashboardService : IDashboardService
{
    public async Task<DashboardDto> ChargerAsync(CancellationToken cancellationToken = default)
    {
        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        const string sql = """
            SELECT
                (SELECT COUNT(*) FROM dbo.Reservation),
                (SELECT COUNT(*) FROM dbo.Reservation WHERE DateReservation >= CONVERT(date, GETDATE()) AND DateReservation < DATEADD(day, 1, CONVERT(date, GETDATE()))),
                (SELECT COUNT(*) FROM dbo.Chambre C WHERE C.Statut<>'Maintenance' AND NOT EXISTS (SELECT 1 FROM dbo.Reservation R WHERE R.IdChambre=C.IdChambre AND R.Statut IN ('EnAttentePaiement','Confirmee') AND R.DateArrivee<=CONVERT(date,GETDATE()) AND R.DateDepart>CONVERT(date,GETDATE()))),
                (SELECT COUNT(*) FROM dbo.Chambre C WHERE C.Statut<>'Maintenance' AND EXISTS (SELECT 1 FROM dbo.Reservation R WHERE R.IdChambre=C.IdChambre AND R.Statut IN ('EnAttentePaiement','Confirmee') AND R.DateArrivee<=CONVERT(date,GETDATE()) AND R.DateDepart>CONVERT(date,GETDATE()))),
                (SELECT COUNT(*) FROM dbo.Chambre),
                (SELECT COUNT(*) FROM dbo.Chambre WHERE Statut='Maintenance'),
                (SELECT COALESCE(SUM(Montant), 0) FROM dbo.Paiement WHERE Statut='Paye'),
                (SELECT COALESCE(SUM(MontantTotal), 0) FROM dbo.Reservation WHERE Statut<>'Annulee'),
                (SELECT COUNT(*) FROM dbo.Paiement WHERE Statut='EnAttente'),
                (SELECT COUNT(*) FROM dbo.Reservation WHERE DateArrivee=CONVERT(date, GETDATE()) AND Statut='Confirmee'),
                (SELECT COUNT(*) FROM dbo.Reservation WHERE DateDepart=CONVERT(date, GETDATE()) AND Statut='Confirmee');
            """;
        await using SqlCommand command = new(sql, connection);
        await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
            throw new InvalidOperationException("Les statistiques du tableau de bord sont indisponibles.");

        return new DashboardDto
        {
            NombreReservations = reader.GetInt32(0), NombreReservationsDuJour = reader.GetInt32(1),
            NombreChambresDisponibles = reader.GetInt32(2), NombreChambresOccupees = reader.GetInt32(3),
            NombreChambres = reader.GetInt32(4), NombreChambresMaintenance = reader.GetInt32(5),
            TauxOccupation = reader.GetInt32(4) - reader.GetInt32(5) > 0
                ? (decimal)reader.GetInt32(3) / (reader.GetInt32(4) - reader.GetInt32(5)) * 100
                : 0,
            ChiffreAffaires = reader.GetDecimal(6), ValeurReservations = reader.GetDecimal(7),
            NombrePaiementsEnAttente = reader.GetInt32(8),
            NombreArriveesDuJour = reader.GetInt32(9), NombreDepartsDuJour = reader.GetInt32(10)
        };
    }
}
