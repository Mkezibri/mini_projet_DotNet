using System.Data;
using HotelReservation.Core.Enums;
using HotelReservation.Data.Database;
using Microsoft.Data.SqlClient;

namespace HotelReservation.Data.Services;

public sealed class ClientPaymentService
{
    public async Task CreatePendingAsync(int idReservation, decimal amount, ModePaiement mode, CancellationToken cancellationToken = default)
    {
        if (idReservation <= 0 || amount <= 0) throw new ArgumentException("Les informations de paiement sont invalides.");
        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        const string sql = "IF NOT EXISTS (SELECT 1 FROM dbo.Paiement WHERE IdReservation=@Reservation AND Statut IN ('EnAttente','Paye')) INSERT INTO dbo.Paiement (IdReservation,DatePaiement,Montant,ModePaiement,Statut) VALUES (@Reservation,SYSUTCDATETIME(),@Amount,@Mode,'EnAttente');";
        await using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@Reservation", SqlDbType.Int).Value = idReservation;
        command.Parameters.Add("@Amount", SqlDbType.Decimal).Value = amount;
        command.Parameters.Add("@Mode", SqlDbType.NVarChar, 30).Value = mode.ToString();
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
