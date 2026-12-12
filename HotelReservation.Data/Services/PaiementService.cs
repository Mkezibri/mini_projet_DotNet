using System.Data;
using HotelReservation.Core.Models;
using HotelReservation.Core.Enums;
using HotelReservation.Data.Database;
using Microsoft.Data.SqlClient;

namespace HotelReservation.Data.Services;

public class PaiementService
{
    public async Task<List<Paiement>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        List<Paiement> paiements = [];
        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        const string sql = @"
            SELECT P.IdPaiement, P.IdReservation, P.DatePaiement, P.Montant, P.ModePaiement, P.Statut,
                   R.IdClient, C.Numero, T.Nom
            FROM dbo.Paiement P
            LEFT JOIN dbo.Reservation R ON R.IdReservation = P.IdReservation
            LEFT JOIN dbo.Chambre C ON C.IdChambre = R.IdChambre
            LEFT JOIN dbo.TypeChambre T ON T.IdType = C.IdType
            ORDER BY P.DatePaiement DESC";
        await using SqlCommand command = new(sql, connection);
        await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            paiements.Add(new Paiement
            {
                IdPaiement = reader.GetInt32(0),
                IdReservation = reader.GetInt32(1),
                DatePaiement = reader.GetDateTime(2),
                Montant = reader.GetDecimal(3),
                ModePaiement = Enum.Parse<ModePaiement>(reader.GetString(4)),
                Statut = Enum.Parse<StatutPaiement>(reader.GetString(5)),
                NumeroChambre = reader.IsDBNull(7) ? "" : reader.GetString(7),
                TypeChambre = reader.IsDBNull(8) ? "" : reader.GetString(8)
            });
        }
        return paiements;
    }

    public async Task<List<Paiement>> GetByReservationAsync(int idReservation, CancellationToken cancellationToken = default)
    {
        List<Paiement> paiements = [];
        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        const string sql = @"
            SELECT P.IdPaiement, P.IdReservation, P.DatePaiement, P.Montant, P.ModePaiement, P.Statut
            FROM dbo.Paiement P
            WHERE P.IdReservation = @IdReservation
            ORDER BY P.DatePaiement DESC";
        await using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@IdReservation", SqlDbType.Int).Value = idReservation;
        await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            paiements.Add(new Paiement
            {
                IdPaiement = reader.GetInt32(0),
                IdReservation = reader.GetInt32(1),
                DatePaiement = reader.GetDateTime(2),
                Montant = reader.GetDecimal(3),
                ModePaiement = Enum.Parse<ModePaiement>(reader.GetString(4)),
                Statut = Enum.Parse<StatutPaiement>(reader.GetString(5))
            });
        }
        return paiements;
    }

    public async Task AddAsync(Paiement paiement, CancellationToken cancellationToken = default)
    {
        if (paiement.Montant <= 0)
            throw new ArgumentException("Le montant doit être supérieur à zéro.");

        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        const string sql = @"
            INSERT INTO dbo.Paiement (IdReservation, DatePaiement, Montant, ModePaiement, Statut)
            VALUES (@IdReservation, @DatePaiement, @Montant, @ModePaiement, @Statut)";
        await using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@IdReservation", SqlDbType.Int).Value = paiement.IdReservation;
        command.Parameters.Add("@DatePaiement", SqlDbType.DateTime).Value = paiement.DatePaiement;
        command.Parameters.Add("@Montant", SqlDbType.Decimal).Value = paiement.Montant;
        command.Parameters.Add("@ModePaiement", SqlDbType.NVarChar, 30).Value = paiement.ModePaiement.ToString();
        command.Parameters.Add("@Statut", SqlDbType.NVarChar, 30).Value = paiement.Statut.ToString();
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task UpdateStatusAsync(int idPaiement, StatutPaiement statut, CancellationToken cancellationToken = default)
    {
        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        const string sql = "UPDATE dbo.Paiement SET Statut = @Statut WHERE IdPaiement = @IdPaiement";
        await using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@Statut", SqlDbType.NVarChar, 30).Value = statut.ToString();
        command.Parameters.Add("@IdPaiement", SqlDbType.Int).Value = idPaiement;
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task DeleteAsync(int idPaiement, CancellationToken cancellationToken = default)
    {
        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        const string sql = "DELETE FROM dbo.Paiement WHERE IdPaiement = @IdPaiement";
        await using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@IdPaiement", SqlDbType.Int).Value = idPaiement;
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    public async Task<decimal> GetTotalPaidAsync(int idReservation, CancellationToken cancellationToken = default)
    {
        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        const string sql = @"
            SELECT ISNULL(SUM(CASE WHEN Statut = 'Paye' THEN Montant ELSE 0 END), 0)
            FROM dbo.Paiement
            WHERE IdReservation = @IdReservation";
        await using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@IdReservation", SqlDbType.Int).Value = idReservation;
        return Convert.ToDecimal(await command.ExecuteScalarAsync(cancellationToken));
    }
}
