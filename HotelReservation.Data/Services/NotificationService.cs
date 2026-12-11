using System.Data;
using HotelReservation.Core.Enums;
using HotelReservation.Core.Interfaces;
using HotelReservation.Core.Models;
using HotelReservation.Data.Database;
using Microsoft.Data.SqlClient;

namespace HotelReservation.Data.Services;

public sealed class NotificationService : INotificationService
{
    public async Task CreerAsync(Notification notification, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(notification);
        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await TransversalSchema.EnsureCreatedAsync(connection, cancellationToken);

        const string sql = """
            IF NOT EXISTS (SELECT 1 FROM dbo.Notification WHERE IdReservation=@IdReservation AND Sujet=@Sujet AND Statut IN ('EnAttente','Envoyee'))
            INSERT INTO dbo.Notification (IdReservation, Destinataire, Sujet, Contenu, DateEnvoi, Statut)
            VALUES (@IdReservation, @Destinataire, @Sujet, @Contenu, @DateEnvoi, @Statut);
            """;
        await using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@IdReservation", SqlDbType.Int).Value = notification.IdReservation;
        command.Parameters.Add("@Destinataire", SqlDbType.NVarChar, 255).Value = notification.Destinataire;
        command.Parameters.Add("@Sujet", SqlDbType.NVarChar, 255).Value = notification.Sujet;
        command.Parameters.Add("@Contenu", SqlDbType.NVarChar).Value = notification.Contenu;
        command.Parameters.Add("@DateEnvoi", SqlDbType.DateTime2).Value = (object?)notification.DateEnvoi ?? DBNull.Value;
        command.Parameters.Add("@Statut", SqlDbType.NVarChar, 30).Value = notification.Statut.ToString();
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Notification>> ListerAsync(CancellationToken cancellationToken = default)
    {
        List<Notification> notifications = [];
        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await TransversalSchema.EnsureCreatedAsync(connection, cancellationToken);
        await using SqlCommand command = new("SELECT IdNotification, IdReservation, Destinataire, Sujet, Contenu, DateEnvoi, Statut FROM dbo.Notification ORDER BY IdNotification DESC", connection);
        await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            notifications.Add(new Notification
            {
                IdNotification = reader.GetInt32(0), IdReservation = reader.GetInt32(1), Destinataire = reader.GetString(2),
                Sujet = reader.GetString(3), Contenu = reader.GetString(4), DateEnvoi = reader.IsDBNull(5) ? null : reader.GetDateTime(5),
                Statut = Enum.Parse<StatutNotification>(reader.GetString(6))
            });
        }
        return notifications;
    }

    public async Task MarquerLueAsync(int idNotification, CancellationToken cancellationToken = default)
    {
        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await TransversalSchema.EnsureCreatedAsync(connection, cancellationToken);
        await using SqlCommand command = new("UPDATE dbo.Notification SET Statut='Envoyee', DateEnvoi=COALESCE(DateEnvoi, SYSUTCDATETIME()) WHERE IdNotification=@Id", connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = idNotification;
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
