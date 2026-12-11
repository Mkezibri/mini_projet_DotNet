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
            UPDATE dbo.Reservation SET DateArrivee=@Arrival, DateDepart=@Departure
            WHERE IdReservation=@Id AND IdClient=@Client AND DateArrivee > CONVERT(date,GETDATE()) AND Statut IN ('EnAttentePaiement','Confirmee')
            AND NOT EXISTS (SELECT 1 FROM dbo.Reservation R WHERE R.IdChambre=dbo.Reservation.IdChambre AND R.IdReservation<>dbo.Reservation.IdReservation AND R.Statut IN ('EnAttentePaiement','Confirmee') AND R.DateArrivee < @Departure AND R.DateDepart > @Arrival);
            """, connection);
        command.Parameters.Add("@Arrival", SqlDbType.Date).Value = arrival.Date;
        command.Parameters.Add("@Departure", SqlDbType.Date).Value = departure.Date;
        command.Parameters.Add("@Id", SqlDbType.Int).Value = idReservation;
        command.Parameters.Add("@Client", SqlDbType.Int).Value = client.IdClient;
        if (await command.ExecuteNonQueryAsync(cancellationToken) == 0)
            throw new InvalidOperationException("La réservation est introuvable, déjà commencée ou indisponible.");
    }
}
