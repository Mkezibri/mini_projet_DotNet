using System.Data;
using HotelReservation.Core.Models;
using HotelReservation.Data.Database;
using Microsoft.Data.SqlClient;

namespace HotelReservation.Data.Services;

public sealed class AdminAccountService
{
    public static bool IsAdminEmail(string? email)
    {
        return !string.IsNullOrWhiteSpace(email)
            && email.Trim().EndsWith("@admin.com", StringComparison.OrdinalIgnoreCase);
    }

    public async Task<Administrateur?> AuthenticateAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        string normalizedEmail = email.Trim();
        if (!IsAdminEmail(normalizedEmail))
            return null;

        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        const string sql = """
            SELECT U.IdUtilisateur,U.Nom,U.Prenom,U.Email,U.Telephone,U.MotDePasseHash,
                   E.IdEmploye,E.Matricule,E.Poste
            FROM dbo.Utilisateur U
            INNER JOIN dbo.Employe E ON E.IdUtilisateur=U.IdUtilisateur
            INNER JOIN dbo.Administrateur A ON A.IdEmploye=E.IdEmploye
            WHERE U.Email=@Email AND U.Role='Administrateur';
            """;
        await using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = normalizedEmail;
        await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken)
            || !PasswordService.VerifierMotDePasse(password, reader.GetString(5)))
            return null;

        return new Administrateur
        {
            IdUtilisateur = reader.GetInt32(0),
            Nom = reader.GetString(1),
            Prenom = reader.GetString(2),
            Email = reader.GetString(3),
            Telephone = reader.IsDBNull(4) ? null : reader.GetString(4),
            IdEmploye = reader.GetInt32(6),
            Matricule = reader.GetString(7),
            Poste = reader.GetString(8),
            Role = HotelReservation.Core.Enums.Role.Administrateur
        };
    }
}
