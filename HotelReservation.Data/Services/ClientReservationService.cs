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

    public async Task<Reservation?> GetByIdAsync(int idReservation, CancellationToken cancellationToken = default)
    {
        if (idReservation <= 0)
            return null;

        const string sql = """
            SELECT TOP 1 R.IdReservation, R.IdClient, R.IdEmploye, R.IdChambre,
                   R.DateReservation, R.DateArrivee, R.DateDepart, R.NombrePersonnes,
                   R.Statut, R.MontantTotal, R.PrixParNuit, R.MontantPenalite,
                   C.Numero, T.Nom
            FROM dbo.Reservation R
            LEFT JOIN dbo.Chambre C ON C.IdChambre = R.IdChambre
            LEFT JOIN dbo.TypeChambre T ON T.IdType = C.IdType
            WHERE R.IdReservation = @Id;
            """;

        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = idReservation;
        await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken))
            return null;

        return new Reservation
        {
            IdReservation = reader.GetInt32(0),
            IdClient = reader.GetInt32(1),
            IdEmploye = reader.IsDBNull(2) ? null : reader.GetInt32(2),
            IdChambre = reader.GetInt32(3),
            DateReservation = reader.GetDateTime(4),
            DateArrivee = reader.GetDateTime(5),
            DateDepart = reader.GetDateTime(6),
            NombrePersonnes = reader.GetInt32(7),
            Statut = Enum.Parse<StatutReservation>(reader.GetString(8)),
            MontantTotal = reader.GetDecimal(9),
            PrixParNuit = reader.GetDecimal(10),
            MontantPenalite = reader.GetDecimal(11),
            NumeroChambre = reader.IsDBNull(12) ? "" : reader.GetString(12),
            TypeChambre = reader.IsDBNull(13) ? "" : reader.GetString(13)
        };
    }

    public async Task<Reservation> CreateAsync(Client client, int idChambre, DateTime arrival, DateTime departure, int people, CancellationToken cancellationToken = default)
    {
        ValidateStay(arrival, departure);
        if (people <= 0)
            throw new ArgumentOutOfRangeException(nameof(people), "Le nombre de personnes doit être supérieur à zéro.");

        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using SqlTransaction transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            const string priceSql = """
                SELECT TOP 1 C.Capacite,P.PrixParNuit
                FROM dbo.Chambre C WITH (UPDLOCK,HOLDLOCK)
                INNER JOIN dbo.TypeChambre T ON T.IdType=C.IdType
                CROSS APPLY (SELECT TOP 1 TR.PrixParNuit FROM dbo.Tarif TR WHERE TR.IdChambre=C.IdChambre AND TR.DateDebut<=@Arrival AND TR.DateFin>=@Departure ORDER BY TR.DateDebut DESC) P
                WHERE C.IdChambre=@Room AND C.Statut<>'Maintenance'
                  AND NOT EXISTS (SELECT 1 FROM dbo.Reservation R WHERE R.IdChambre=C.IdChambre AND R.Statut IN ('EnAttentePaiement','Confirmee') AND R.DateArrivee<@Departure AND R.DateDepart>@Arrival);
                """;
            await using SqlCommand priceCommand = new(priceSql, connection, transaction);
            priceCommand.Parameters.Add("@Arrival", SqlDbType.Date).Value = arrival.Date;
            priceCommand.Parameters.Add("@Departure", SqlDbType.Date).Value = departure.Date;
            priceCommand.Parameters.Add("@Room", SqlDbType.Int).Value = idChambre;
            await using SqlDataReader priceReader = await priceCommand.ExecuteReaderAsync(cancellationToken);
            if (!await priceReader.ReadAsync(cancellationToken))
                throw new InvalidOperationException("Cette chambre n’est pas disponible pour les dates choisies.");
            int capacity = priceReader.GetInt32(0);
            decimal nightlyRate = priceReader.GetDecimal(1);
            await priceReader.CloseAsync();
            if (people > capacity)
                throw new InvalidOperationException($"Cette chambre peut accueillir au maximum {capacity} personne(s).");

            int nights = (departure.Date - arrival.Date).Days;
            decimal total = nights * nightlyRate;
            const string insertSql = """
                INSERT dbo.Reservation (IdClient,IdEmploye,IdChambre,DateArrivee,DateDepart,NombrePersonnes,Statut,MontantTotal,PrixParNuit,MontantPenalite)
                OUTPUT INSERTED.IdReservation
                VALUES (@Client,NULL,@Room,@Arrival,@Departure,@People,'EnAttentePaiement',@Total,@Rate,0);
                """;
            await using SqlCommand insert = new(insertSql, connection, transaction);
            insert.Parameters.Add("@Client", SqlDbType.Int).Value = client.IdClient;
            insert.Parameters.Add("@Room", SqlDbType.Int).Value = idChambre;
            insert.Parameters.Add("@Arrival", SqlDbType.Date).Value = arrival.Date;
            insert.Parameters.Add("@Departure", SqlDbType.Date).Value = departure.Date;
            insert.Parameters.Add("@People", SqlDbType.Int).Value = people;
            AddMoney(insert, "@Total", total);
            AddMoney(insert, "@Rate", nightlyRate);
            int reservationId = Convert.ToInt32(await insert.ExecuteScalarAsync(cancellationToken));
            await transaction.CommitAsync(cancellationToken);

            return new Reservation
            {
                IdReservation = reservationId,
                IdClient = client.IdClient,
                IdChambre = idChambre,
                DateArrivee = arrival.Date,
                DateDepart = departure.Date,
                NombrePersonnes = people,
                Statut = StatutReservation.EnAttentePaiement,
                PrixParNuit = nightlyRate,
                MontantTotal = total
            };
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task ModifyAsync(Client client, int idReservation, DateTime arrival, DateTime departure, int people, CancellationToken cancellationToken = default)
    {
        ValidateStay(arrival, departure);
        if (people <= 0)
            throw new ArgumentOutOfRangeException(nameof(people), "Le nombre de personnes doit être supérieur à zéro.");
        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using SqlTransaction transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            const string reservationSql = """
                SELECT IdChambre,Statut,DateArrivee
                FROM dbo.Reservation WITH (UPDLOCK,HOLDLOCK)
                WHERE IdReservation=@Id AND IdClient=@Client;
                """;
            await using SqlCommand reservationCommand = new(reservationSql, connection, transaction);
            reservationCommand.Parameters.Add("@Id", SqlDbType.Int).Value = idReservation;
            reservationCommand.Parameters.Add("@Client", SqlDbType.Int).Value = client.IdClient;
            await using SqlDataReader reservationReader = await reservationCommand.ExecuteReaderAsync(cancellationToken);
            if (!await reservationReader.ReadAsync(cancellationToken))
                throw new InvalidOperationException("Réservation introuvable.");
            int roomId = reservationReader.GetInt32(0);
            string status = reservationReader.GetString(1);
            DateTime originalArrival = reservationReader.GetDateTime(2);
            await reservationReader.CloseAsync();
            if (status is not ("EnAttentePaiement" or "Confirmee"))
                throw new InvalidOperationException("Cette réservation ne peut plus être modifiée.");
            DateTime now = DateTime.Now;
            if (!ReservationPolicy.IsModificationAllowed(originalArrival, now)
                || !ReservationPolicy.IsModificationAllowed(arrival.Date, now))
                throw new InvalidOperationException("Les modifications sont possibles jusqu’à 48 heures avant l’arrivée.");

            const string availabilitySql = """
                SELECT TOP 1 C.Capacite,P.PrixParNuit
                FROM dbo.Chambre C WITH (UPDLOCK,HOLDLOCK)
                INNER JOIN dbo.TypeChambre T ON T.IdType=C.IdType
                CROSS APPLY (SELECT TOP 1 TR.PrixParNuit FROM dbo.Tarif TR WHERE TR.IdChambre=C.IdChambre AND TR.DateDebut<=@Arrival AND TR.DateFin>=@Departure ORDER BY TR.DateDebut DESC) P
                WHERE C.IdChambre=@Room AND C.Statut<>'Maintenance'
                  AND NOT EXISTS (SELECT 1 FROM dbo.Reservation R WHERE R.IdChambre=C.IdChambre AND R.IdReservation<>@Id AND R.Statut IN ('EnAttentePaiement','Confirmee') AND R.DateArrivee<@Departure AND R.DateDepart>@Arrival);
                """;
            await using SqlCommand availability = new(availabilitySql, connection, transaction);
            availability.Parameters.Add("@Arrival", SqlDbType.Date).Value = arrival.Date;
            availability.Parameters.Add("@Departure", SqlDbType.Date).Value = departure.Date;
            availability.Parameters.Add("@Room", SqlDbType.Int).Value = roomId;
            availability.Parameters.Add("@Id", SqlDbType.Int).Value = idReservation;
            await using SqlDataReader availabilityReader = await availability.ExecuteReaderAsync(cancellationToken);
            if (!await availabilityReader.ReadAsync(cancellationToken))
                throw new InvalidOperationException("La chambre n’est pas disponible pour ces dates.");
            int capacity = availabilityReader.GetInt32(0);
            decimal nightlyRate = availabilityReader.GetDecimal(1);
            await availabilityReader.CloseAsync();
            if (people > capacity)
                throw new InvalidOperationException($"Cette chambre peut accueillir au maximum {capacity} personne(s).");

            const string updateSql = """
                UPDATE dbo.Reservation
                SET DateArrivee=@Arrival,DateDepart=@Departure,NombrePersonnes=@People,PrixParNuit=@Rate,MontantTotal=@Total
                WHERE IdReservation=@Id AND IdClient=@Client;
                """;
            await using SqlCommand update = new(updateSql, connection, transaction);
            update.Parameters.Add("@Arrival", SqlDbType.Date).Value = arrival.Date;
            update.Parameters.Add("@Departure", SqlDbType.Date).Value = departure.Date;
            update.Parameters.Add("@People", SqlDbType.Int).Value = people;
            AddMoney(update, "@Rate", nightlyRate);
            AddMoney(update, "@Total", (departure.Date - arrival.Date).Days * nightlyRate);
            update.Parameters.Add("@Id", SqlDbType.Int).Value = idReservation;
            update.Parameters.Add("@Client", SqlDbType.Int).Value = client.IdClient;
            await update.ExecuteNonQueryAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<decimal> CancelAsync(Client client, int idReservation, CancellationToken cancellationToken = default)
    {
        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using SqlTransaction transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            const string findSql = """
                SELECT DateArrivee,PrixParNuit,Statut
                FROM dbo.Reservation WITH (UPDLOCK,HOLDLOCK)
                WHERE IdReservation=@Id AND IdClient=@Client;
                """;
            await using SqlCommand find = new(findSql, connection, transaction);
            find.Parameters.Add("@Id", SqlDbType.Int).Value = idReservation;
            find.Parameters.Add("@Client", SqlDbType.Int).Value = client.IdClient;
            await using SqlDataReader reader = await find.ExecuteReaderAsync(cancellationToken);
            if (!await reader.ReadAsync(cancellationToken))
                throw new InvalidOperationException("Réservation introuvable.");
            DateTime arrival = reader.GetDateTime(0);
            decimal nightlyRate = reader.GetDecimal(1);
            string status = reader.GetString(2);
            await reader.CloseAsync();
            if (status is not ("EnAttentePaiement" or "Confirmee"))
                throw new InvalidOperationException("Cette réservation ne peut plus être annulée.");
            if (arrival.Date <= DateTime.Today)
                throw new InvalidOperationException("Une réservation ne peut plus être annulée après la date d’arrivée.");

            decimal penalty = ReservationPolicy.CalculateCancellationPenalty(arrival, nightlyRate, DateTime.Now);
            const string cancelSql = """
                UPDATE dbo.Reservation SET Statut='Annulee',MontantPenalite=@Penalty
                WHERE IdReservation=@Id AND IdClient=@Client;
                """;
            await using SqlCommand cancel = new(cancelSql, connection, transaction);
            AddMoney(cancel, "@Penalty", penalty);
            cancel.Parameters.Add("@Id", SqlDbType.Int).Value = idReservation;
            cancel.Parameters.Add("@Client", SqlDbType.Int).Value = client.IdClient;
            await cancel.ExecuteNonQueryAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return penalty;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private static void ValidateStay(DateTime arrival, DateTime departure)
    {
        if (arrival.Date < DateTime.Today)
            throw new ArgumentException("La date d’arrivée doit être aujourd’hui ou ultérieure.");
        if (departure.Date <= arrival.Date)
            throw new ArgumentException("La date de départ doit être postérieure à la date d’arrivée.");
    }

    private static void AddMoney(SqlCommand command, string name, decimal value)
    {
        SqlParameter parameter = command.Parameters.Add(name, SqlDbType.Decimal);
        parameter.Precision = 18;
        parameter.Scale = 2;
        parameter.Value = value;
    }
}
