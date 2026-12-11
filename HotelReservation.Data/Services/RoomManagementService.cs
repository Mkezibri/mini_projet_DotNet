using System.Data;
using HotelReservation.Core.DTOs;
using HotelReservation.Core.Enums;
using HotelReservation.Data.Database;
using Microsoft.Data.SqlClient;

namespace HotelReservation.Data.Services;

public sealed class RoomManagementService
{
    public async Task<IReadOnlyList<ClientRoomDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        List<ClientRoomDto> rooms = [];
        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        const string sql = "SELECT C.IdChambre,C.Numero,C.Etage,C.Statut,T.Nom,T.Description,T.Capacite,COALESCE((SELECT TOP 1 TR.PrixParNuit FROM dbo.Tarif TR WHERE TR.IdChambre=C.IdChambre ORDER BY TR.DateDebut DESC),0) FROM dbo.Chambre C INNER JOIN dbo.TypeChambre T ON T.IdType=C.IdType ORDER BY C.Numero";
        await using SqlCommand command = new(sql, connection);
        await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
            rooms.Add(new ClientRoomDto { IdChambre = reader.GetInt32(0), Numero = reader.GetString(1), Etage = reader.GetInt32(2), Statut = reader.GetString(3), Type = reader.GetString(4), Description = reader.IsDBNull(5) ? null : reader.GetString(5), Capacite = reader.GetInt32(6), PrixParNuit = reader.GetDecimal(7) });
        return rooms;
    }

    public async Task AddAsync(int idType, string numero, int etage, CancellationToken cancellationToken = default)
    {
        if (idType <= 0 || string.IsNullOrWhiteSpace(numero)) throw new ArgumentException("Le type et le numéro sont obligatoires.");
        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using SqlCommand command = new("INSERT INTO dbo.Chambre (IdType,Numero,Etage,Statut) VALUES (@Type,@Numero,@Etage,'Disponible')", connection);
        command.Parameters.Add("@Type", SqlDbType.Int).Value = idType;
        command.Parameters.Add("@Numero", SqlDbType.NVarChar, 30).Value = numero.Trim();
        command.Parameters.Add("@Etage", SqlDbType.Int).Value = etage;
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task UpdateStatusAsync(int idChambre, StatutChambre status, CancellationToken cancellationToken = default)
    {
        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using SqlCommand command = new("UPDATE dbo.Chambre SET Statut=@Statut WHERE IdChambre=@Id", connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = idChambre;
        command.Parameters.Add("@Statut", SqlDbType.NVarChar, 30).Value = status.ToString();
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
