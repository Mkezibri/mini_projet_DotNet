using System.Data;
using HotelReservation.Core.DTOs;
using HotelReservation.Data.Database;
using Microsoft.Data.SqlClient;

namespace HotelReservation.Data.Services;

public sealed class ClientRoomService
{
    public async Task<IReadOnlyList<ClientRoomDto>> SearchAvailableAsync(DateTime arrival, DateTime departure, CancellationToken cancellationToken = default)
    {
        if (departure.Date <= arrival.Date)
            throw new ArgumentException("La date de départ doit être postérieure à la date d’arrivée.");
        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        const string sql = """
            SELECT C.IdChambre,C.Numero,C.Etage,C.Statut,T.Nom,T.Description,T.Capacite,COALESCE((SELECT TOP 1 TR.PrixParNuit FROM dbo.Tarif TR WHERE TR.IdChambre=C.IdChambre AND @Arrival < TR.DateFin AND @Departure > TR.DateDebut ORDER BY TR.DateDebut DESC),0)
            FROM dbo.Chambre C INNER JOIN dbo.TypeChambre T ON T.IdType=C.IdType
            WHERE C.Statut='Disponible' AND NOT EXISTS (SELECT 1 FROM dbo.Reservation R WHERE R.IdChambre=C.IdChambre AND R.Statut IN ('EnAttentePaiement','Confirmee') AND R.DateArrivee < @Departure AND R.DateDepart > @Arrival)
            ORDER BY C.Numero;
            """;
        await using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@Arrival", SqlDbType.Date).Value = arrival.Date;
        command.Parameters.Add("@Departure", SqlDbType.Date).Value = departure.Date;
        await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        List<ClientRoomDto> rooms = [];
        while (await reader.ReadAsync(cancellationToken))
            rooms.Add(new ClientRoomDto { IdChambre = reader.GetInt32(0), Numero = reader.GetString(1), Etage = reader.GetInt32(2), Statut = reader.GetString(3), Type = reader.GetString(4), Description = reader.IsDBNull(5) ? null : reader.GetString(5), Capacite = reader.GetInt32(6), PrixParNuit = reader.GetDecimal(7) });
        return rooms;
    }
}
