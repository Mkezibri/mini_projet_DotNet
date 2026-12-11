using System.Data;
using HotelReservation.Core.DTOs;
using HotelReservation.Data.Database;
using Microsoft.Data.SqlClient;

namespace HotelReservation.Data.Services;

public sealed class RoomTypeManagementService
{
    public async Task<IReadOnlyList<RoomTypeManagementDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        const string sql = "SELECT IdType,Nom,Description,Capacite FROM dbo.TypeChambre ORDER BY Nom";
        await using SqlCommand command = new(sql, connection);
        await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        List<RoomTypeManagementDto> types = new();
        while (await reader.ReadAsync(cancellationToken))
        {
            types.Add(new RoomTypeManagementDto
            {
                IdType = reader.GetInt32(0),
                Nom = reader.GetString(1),
                Description = reader.IsDBNull(2) ? "" : reader.GetString(2),
                Capacite = reader.GetInt32(3)
            });
        }
        return types;
    }

    public async Task AddAsync(string nom, string description, int capacite, CancellationToken cancellationToken = default)
    {
        Validate(nom, capacite);
        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using SqlCommand command = new("INSERT INTO dbo.TypeChambre (Nom,Description,Capacite) VALUES (@Nom,@Description,@Capacite)", connection);
        AddParameters(command, nom, description, capacite);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task UpdateAsync(int idType, string nom, string description, int capacite, CancellationToken cancellationToken = default)
    {
        Validate(nom, capacite);
        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using SqlCommand command = new("UPDATE dbo.TypeChambre SET Nom=@Nom,Description=@Description,Capacite=@Capacite WHERE IdType=@IdType", connection);
        AddParameters(command, nom, description, capacite);
        command.Parameters.Add("@IdType", SqlDbType.Int).Value = idType;
        if (await command.ExecuteNonQueryAsync(cancellationToken) == 0) throw new InvalidOperationException("Type de chambre introuvable.");
    }

    public async Task DeleteAsync(int idType, CancellationToken cancellationToken = default)
    {
        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using SqlCommand command = new("""
            IF EXISTS (SELECT 1 FROM dbo.Chambre WHERE IdType=@IdType)
                THROW 50002, 'Ce type est utilisé par une ou plusieurs chambres.', 1;
            DELETE FROM dbo.TypeChambre WHERE IdType=@IdType;
            """, connection);
        command.Parameters.Add("@IdType", SqlDbType.Int).Value = idType;
        if (await command.ExecuteNonQueryAsync(cancellationToken) == 0) throw new InvalidOperationException("Type de chambre introuvable.");
    }

    private static void Validate(string nom, int capacite)
    {
        if (string.IsNullOrWhiteSpace(nom)) throw new ArgumentException("Le nom du type est obligatoire.");
        if (capacite <= 0) throw new ArgumentException("La capacité doit être supérieure à zéro.");
    }

    private static void AddParameters(SqlCommand command, string nom, string description, int capacite)
    {
        command.Parameters.Add("@Nom", SqlDbType.NVarChar, 100).Value = nom.Trim();
        command.Parameters.Add("@Description", SqlDbType.NVarChar, -1).Value = string.IsNullOrWhiteSpace(description) ? DBNull.Value : description.Trim();
        command.Parameters.Add("@Capacite", SqlDbType.Int).Value = capacite;
    }
}
