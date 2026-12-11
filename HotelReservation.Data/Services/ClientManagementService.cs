using System.Data;
using HotelReservation.Core.DTOs;
using HotelReservation.Core.Enums;
using HotelReservation.Data.Database;
using Microsoft.Data.SqlClient;

namespace HotelReservation.Data.Services;

public sealed class ClientManagementService
{
    public async Task<IReadOnlyList<ClientManagementDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        const string sql = """
            SELECT C.IdClient, U.IdUtilisateur, U.Nom, U.Prenom, U.Email,
                   U.Telephone, C.Adresse, C.DateInscription
            FROM dbo.Client C
            INNER JOIN dbo.Utilisateur U ON U.IdUtilisateur = C.IdUtilisateur
            WHERE U.Role = 'Client'
            ORDER BY U.Nom, U.Prenom;
            """;
        await using SqlCommand command = new(sql, connection);
        await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        List<ClientManagementDto> clients = new();
        while (await reader.ReadAsync(cancellationToken))
        {
            clients.Add(new ClientManagementDto
            {
                IdClient = reader.GetInt32(0),
                IdUtilisateur = reader.GetInt32(1),
                Nom = reader.GetString(2),
                Prenom = reader.GetString(3),
                Email = reader.GetString(4),
                Telephone = reader.IsDBNull(5) ? "" : reader.GetString(5),
                Adresse = reader.IsDBNull(6) ? "" : reader.GetString(6),
                DateInscription = reader.GetDateTime(7)
            });
        }
        return clients;
    }

    public async Task DeleteAsync(int idClient, CancellationToken cancellationToken = default)
    {
        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using SqlTransaction transaction = (SqlTransaction)await connection.BeginTransactionAsync(cancellationToken);
        try
        {
            await using SqlCommand check = new("""
                IF EXISTS (SELECT 1 FROM dbo.Reservation WHERE IdClient = @IdClient)
                    THROW 50003, 'Ce client est associé à des réservations et ne peut pas être supprimé.', 1;
                """, connection, transaction);
            check.Parameters.Add("@IdClient", SqlDbType.Int).Value = idClient;
            await check.ExecuteNonQueryAsync(cancellationToken);

            const string sql = """
                DECLARE @IdUtilisateur int;
                SELECT @IdUtilisateur = IdUtilisateur FROM dbo.Client WHERE IdClient = @IdClient;
                IF @IdUtilisateur IS NULL THROW 50001, 'Client introuvable.', 1;
                DELETE FROM dbo.Client WHERE IdClient = @IdClient;
                DELETE FROM dbo.Utilisateur WHERE IdUtilisateur = @IdUtilisateur;
                """;
            await using SqlCommand command = new(sql, connection, transaction);
            command.Parameters.Add("@IdClient", SqlDbType.Int).Value = idClient;
            await command.ExecuteNonQueryAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
