using System.Data;
using HotelReservation.Core.Enums;
using HotelReservation.Core.Models;
using HotelReservation.Data.Database;
using Microsoft.Data.SqlClient;

namespace HotelReservation.Data.Services;

public sealed class ClientReservationService
{
    public async Task<IReadOnlyList<Reservation>> GetByClientAsync(Client client, CancellationToken cancellationToken = default)
    {
        return await Task.Run(() => new ReservationService(client).GetByClient(client.IdClient), cancellationToken);
    }

    public async Task<Reservation> CreateAsync(Client client, int idChambre, DateTime arrival, DateTime departure, int people, CancellationToken cancellationToken = default)
    {
        Reservation reservation = new() { IdClient = client.IdClient, IdChambre = idChambre, DateArrivee = arrival, DateDepart = departure, NombrePersonnes = people };
        return await Task.Run(() => new ReservationService(client).CreerReservation(reservation), cancellationToken);
    }

    public async Task ModifyAsync(Client client, int idReservation, DateTime arrival, DateTime departure, CancellationToken cancellationToken = default)
    {
        if (departure.Date <= arrival.Date)
            throw new ArgumentException("La date de départ doit être postérieure à la date d’arrivée.");
        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using SqlCommand command = new("""
            UPDATE dbo.Reservation SET DateArrivee=@Arrival, DateDepart=@Departure,
                MontantTotal = @Prix * DATEDIFF(day, @Arrival, @Departure)
            WHERE IdReservation=@Id AND IdClient=@Client AND DateArrivee > CONVERT(date,GETDATE()) AND Statut IN ('EnAttentePaiement','Confirmee')
            AND NOT EXISTS (SELECT 1 FROM dbo.Reservation R WHERE R.IdChambre=dbo.Reservation.IdChambre AND R.IdReservation<>dbo.Reservation.IdReservation AND R.Statut <> 'Annulee' AND R.DateArrivee < @Departure AND R.DateDepart > @Arrival);
            """, connection);
        command.Parameters.Add("@Arrival", SqlDbType.Date).Value = arrival.Date;
        command.Parameters.Add("@Departure", SqlDbType.Date).Value = departure.Date;
        command.Parameters.Add("@Prix", SqlDbType.Decimal).Value = await GetPrixCouvertAsync(connection, idReservation, arrival, departure, cancellationToken);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = idReservation;
        command.Parameters.Add("@Client", SqlDbType.Int).Value = client.IdClient;
        if (await command.ExecuteNonQueryAsync(cancellationToken) == 0)
            throw new InvalidOperationException("La réservation est introuvable, déjà commencée ou indisponible.");
    }

    private static async Task<decimal> GetPrixCouvertAsync(SqlConnection connection, int idReservation, DateTime arrival, DateTime departure, CancellationToken cancellationToken)
    {
        await using SqlCommand command = new("""
            SELECT COALESCE((SELECT TOP 1 TR.PrixParNuit FROM dbo.Tarif TR
                INNER JOIN dbo.Reservation R ON R.IdChambre = TR.IdChambre
                WHERE R.IdReservation = @Id AND TR.DateDebut <= @Arrival AND (TR.DateFin IS NULL OR TR.DateFin >= @Departure)
                ORDER BY TR.DateDebut DESC), 0);
            """, connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = idReservation;
        command.Parameters.Add("@Arrival", SqlDbType.Date).Value = arrival.Date;
        command.Parameters.Add("@Departure", SqlDbType.Date).Value = departure.Date;
        object? result = await command.ExecuteScalarAsync(cancellationToken);
        return result is null or DBNull ? 0m : Convert.ToDecimal(result);
    }
}
