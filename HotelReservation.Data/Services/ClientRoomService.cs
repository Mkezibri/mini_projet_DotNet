using System.Data;
using HotelReservation.Core.DTOs;
using HotelReservation.Data.Database;
using Microsoft.Data.SqlClient;

namespace HotelReservation.Data.Services;

public sealed class ClientRoomService
{
    public async Task<IReadOnlyList<ClientRoomDto>> GetCatalogAsync(CancellationToken cancellationToken = default)
    {
        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        const string sql = """
            SELECT C.IdChambre,C.Numero,C.Etage,
                   CASE WHEN C.Statut='Maintenance' THEN N'Maintenance'
                        WHEN EXISTS (SELECT 1 FROM dbo.Reservation R WHERE R.IdChambre=C.IdChambre AND R.Statut IN ('EnAttentePaiement','Confirmee') AND R.DateArrivee<=CONVERT(date,GETDATE()) AND R.DateDepart>CONVERT(date,GETDATE())) THEN N'Occupee'
                        ELSE N'Disponible' END,
                   T.Nom,COALESCE(C.Description,T.Description),C.Capacite,COALESCE(P.PrixParNuit,0),C.Equipements
            FROM dbo.Chambre C INNER JOIN dbo.TypeChambre T ON T.IdType=C.IdType
            OUTER APPLY (SELECT TOP 1 TR.PrixParNuit FROM dbo.Tarif TR WHERE TR.IdChambre=C.IdChambre AND TR.DateDebut<=CONVERT(date,GETDATE()) AND TR.DateFin>=CONVERT(date,GETDATE()) ORDER BY TR.DateDebut DESC) P
            WHERE C.Statut<>'Maintenance'
            ORDER BY C.IdChambre;
            """;
        await using SqlCommand command = new(sql, connection);
        await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        List<ClientRoomDto> rooms = [];
        while (await reader.ReadAsync(cancellationToken))
            rooms.Add(ReadRoom(reader));
        return rooms;
    }

    public async Task<ClientRoomDto?> GetByIdAsync(int roomId, CancellationToken cancellationToken = default)
    {
        if (roomId <= 0)
            return null;

        return (await GetCatalogAsync(cancellationToken)).FirstOrDefault(room => room.IdChambre == roomId);
    }

    public async Task<IReadOnlyList<ClientRoomDto>> SearchAvailableAsync(DateTime arrival, DateTime departure, int? people = null, CancellationToken cancellationToken = default)
    {
        if (arrival.Date < DateTime.Today)
            throw new ArgumentException("La date d’arrivée doit être aujourd’hui ou ultérieure.");
        if (departure.Date <= arrival.Date)
            throw new ArgumentException("La date de départ doit être postérieure à la date d’arrivée.");
        if (people is <= 0)
            throw new ArgumentOutOfRangeException(nameof(people), "Le nombre de personnes doit être supérieur à zéro.");

        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        const string sql = """
            SELECT C.IdChambre,C.Numero,C.Etage,
                   CASE WHEN EXISTS (SELECT 1 FROM dbo.Reservation R WHERE R.IdChambre=C.IdChambre AND R.Statut IN ('EnAttentePaiement','Confirmee') AND R.DateArrivee<=CONVERT(date,GETDATE()) AND R.DateDepart>CONVERT(date,GETDATE())) THEN N'Occupee' ELSE N'Disponible' END,
                   T.Nom,COALESCE(C.Description,T.Description),C.Capacite,P.PrixParNuit,C.Equipements
            FROM dbo.Chambre C INNER JOIN dbo.TypeChambre T ON T.IdType=C.IdType
            WHERE C.Statut='Disponible' AND NOT EXISTS (SELECT 1 FROM dbo.Reservation R WHERE R.IdChambre=C.IdChambre AND R.Statut <> 'Annulee' AND R.DateArrivee < @Departure AND R.DateDepart > @Arrival)
            CROSS APPLY (SELECT TOP 1 TR.PrixParNuit FROM dbo.Tarif TR WHERE TR.IdChambre=C.IdChambre AND TR.DateDebut<=@Arrival AND TR.DateFin>=@Departure ORDER BY TR.DateDebut DESC) P
            WHERE C.Statut<>'Maintenance' AND (@People IS NULL OR C.Capacite>=@People)
              AND NOT EXISTS (SELECT 1 FROM dbo.Reservation R WHERE R.IdChambre=C.IdChambre AND R.Statut IN ('EnAttentePaiement','Confirmee') AND R.DateArrivee < @Departure AND R.DateDepart > @Arrival)
            ORDER BY C.Numero;
            """;
        await using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@Arrival", SqlDbType.Date).Value = arrival.Date;
        command.Parameters.Add("@Departure", SqlDbType.Date).Value = departure.Date;
        command.Parameters.Add("@People", SqlDbType.Int).Value = (object?)people ?? DBNull.Value;
        await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        List<ClientRoomDto> rooms = [];
        while (await reader.ReadAsync(cancellationToken))
            rooms.Add(ReadRoom(reader));
        return rooms;
    }

    private static ClientRoomDto ReadRoom(SqlDataReader reader)
    {
        string type = reader.GetString(4);
        return new ClientRoomDto
        {
            IdChambre = reader.GetInt32(0),
            Numero = reader.GetString(1),
            Etage = reader.GetInt32(2),
            Statut = reader.GetString(3),
            Type = type,
            Description = reader.IsDBNull(5) ? null : reader.GetString(5),
            Capacite = reader.GetInt32(6),
            PrixParNuit = reader.GetDecimal(7),
            PhotoUrl = GetPhotoUrl(type),
            Equipements = reader.GetString(8)
        };
    }

    private static string GetPhotoUrl(string type) => type switch
    {
        "Chambre Deluxe" => "https://images.unsplash.com/photo-1618221195710-dd6b41faaea6?auto=format&fit=crop&w=1400&q=85",
        "Suite Junior" => "https://images.unsplash.com/photo-1616486338812-3dadae4b4ace?auto=format&fit=crop&w=1400&q=85",
        "Suite Familiale" => "https://images.unsplash.com/photo-1571896349842-33c89424de2d?auto=format&fit=crop&w=1400&q=85",
        _ => "https://images.unsplash.com/photo-1611892440504-42a792e24d32?auto=format&fit=crop&w=1400&q=85"
    };
}
