using System.Data;
using HotelReservation.Core.Enums;
using HotelReservation.Core.Interfaces;
using HotelReservation.Core.Models;
using HotelReservation.Data.Database;
using Microsoft.Data.SqlClient;

namespace HotelReservation.Data.Services;

public sealed class AlertService : IAlertService
{
    public async Task<IReadOnlyList<Alerte>> ListerAsync(CancellationToken cancellationToken = default)
    {
        List<Alerte> alertes = [];
        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await TransversalSchema.EnsureCreatedAsync(connection, cancellationToken);
        await using SqlCommand command = new("SELECT IdAlerte,Message,DateAlerte,Type,EstLue FROM dbo.Alerte ORDER BY DateAlerte DESC", connection);
        await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
            alertes.Add(new Alerte { IdAlerte = reader.GetInt32(0), Message = reader.GetString(1), DateAlerte = reader.GetDateTime(2), Type = Enum.Parse<TypeAlerte>(reader.GetString(3)), EstLue = reader.GetBoolean(4) });
        return alertes;
    }

    public async Task<IReadOnlyList<Alerte>> DetecterEtCreerAsync(DateTime date, CancellationToken cancellationToken = default)
    {
        List<Alerte> alertes = [];
        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await TransversalSchema.EnsureCreatedAsync(connection, cancellationToken);

        const string sql = """
            SELECT N'Arrivée du jour : réservation ' + CONVERT(nvarchar(20), IdReservation), N'Reservation'
            FROM dbo.Reservation WHERE DateArrivee=@Date AND Statut='Confirmee'
            UNION ALL
            SELECT N'Départ du jour : réservation ' + CONVERT(nvarchar(20), IdReservation), N'Reservation'
            FROM dbo.Reservation WHERE DateDepart=@Date AND Statut='Confirmee'
            UNION ALL
            SELECT N'Paiement en attente : réservation ' + CONVERT(nvarchar(20), R.IdReservation), N'Paiement'
            FROM dbo.Reservation R INNER JOIN dbo.Paiement P ON P.IdReservation=R.IdReservation
            WHERE P.Statut='EnAttente';
            """;
        await using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@Date", SqlDbType.Date).Value = date.Date;
        await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        List<(string Message, TypeAlerte Type)> candidates = [];
        while (await reader.ReadAsync(cancellationToken))
            candidates.Add((reader.GetString(0), Enum.Parse<TypeAlerte>(reader.GetString(1))));
        await reader.CloseAsync();

        foreach ((string message, TypeAlerte type) in candidates)
        {
            const string insert = """
                IF NOT EXISTS (SELECT 1 FROM dbo.Alerte WHERE Message=@Message AND Type=@Type AND CONVERT(date, DateAlerte)=@Date)
                INSERT INTO dbo.Alerte (Message, DateAlerte, Type, EstLue) VALUES (@Message, SYSUTCDATETIME(), @Type, 0);
                """;
            await using SqlCommand insertCommand = new(insert, connection);
            insertCommand.Parameters.Add("@Message", SqlDbType.NVarChar, 500).Value = message;
            insertCommand.Parameters.Add("@Type", SqlDbType.NVarChar, 30).Value = type.ToString();
            insertCommand.Parameters.Add("@Date", SqlDbType.Date).Value = date.Date;
            if (await insertCommand.ExecuteNonQueryAsync(cancellationToken) > 0)
                alertes.Add(new Alerte { Message = message, DateAlerte = DateTime.Now, Type = type });
        }
        return alertes;
    }

    public async Task MarquerLueAsync(int idAlerte, CancellationToken cancellationToken = default)
    {
        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await TransversalSchema.EnsureCreatedAsync(connection, cancellationToken);
        await using SqlCommand command = new("UPDATE dbo.Alerte SET EstLue=1 WHERE IdAlerte=@Id", connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = idAlerte;
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task MarquerToutesLuesAsync(CancellationToken cancellationToken = default)
    {
        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await TransversalSchema.EnsureCreatedAsync(connection, cancellationToken);
        await using SqlCommand command = new("UPDATE dbo.Alerte SET EstLue=1 WHERE EstLue=0", connection);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
