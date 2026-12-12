using System.Data;
using System.Security.Cryptography;
using System.Text;
using HotelReservation.Core.Enums;
using HotelReservation.Core.Models;
using HotelReservation.Data.Database;
using Microsoft.Data.SqlClient;

namespace HotelReservation.Data.Services;

public sealed class ClientAccountService
{
    public async Task<string?> CreatePasswordResetTokenAsync(string email, CancellationToken cancellationToken = default)
    {
        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        const string schema = """
            IF OBJECT_ID(N'dbo.PasswordResetToken', N'U') IS NULL CREATE TABLE dbo.PasswordResetToken (Id int IDENTITY PRIMARY KEY, IdUtilisateur int NOT NULL, TokenHash nvarchar(128) NOT NULL, ExpireLe datetime2 NOT NULL, Utilise bit NOT NULL DEFAULT 0);
            """;
        await using (SqlCommand schemaCommand = new(schema, connection)) await schemaCommand.ExecuteNonQueryAsync(cancellationToken);
        await using SqlCommand find = new("SELECT IdUtilisateur FROM dbo.Utilisateur WHERE Email=@Email AND Role='Client'", connection);
        find.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = email.Trim();
        object? id = await find.ExecuteScalarAsync(cancellationToken);
        if (id is null) return null;
        string token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32)).Replace('+', '-').Replace('/', '_').TrimEnd('=');
        string hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
        await using SqlCommand insert = new("INSERT INTO dbo.PasswordResetToken (IdUtilisateur,TokenHash,ExpireLe) VALUES (@Id,@Hash,DATEADD(hour,1,SYSUTCDATETIME()))", connection);
        insert.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        insert.Parameters.Add("@Hash", SqlDbType.NVarChar, 128).Value = hash;
        await insert.ExecuteNonQueryAsync(cancellationToken);
        return token;
    }

    public async Task ResetPasswordAsync(string token, string password, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(password) || password.Length < 8) throw new ArgumentException("Le mot de passe doit contenir au moins 8 caractères.");
        string hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));
        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using SqlTransaction transaction = (SqlTransaction)await connection.BeginTransactionAsync(cancellationToken);
        await using SqlCommand find = new("SELECT TOP 1 IdUtilisateur FROM dbo.PasswordResetToken WHERE TokenHash=@Hash AND ExpireLe>SYSUTCDATETIME() AND Utilise=0", connection, transaction);
        find.Parameters.Add("@Hash", SqlDbType.NVarChar, 128).Value = hash;
        object? id = await find.ExecuteScalarAsync(cancellationToken);
        if (id is null) { await transaction.RollbackAsync(cancellationToken); throw new InvalidOperationException("Le lien de réinitialisation est invalide ou expiré."); }
        await using SqlCommand update = new("UPDATE dbo.Utilisateur SET MotDePasseHash=@Password WHERE IdUtilisateur=@Id; UPDATE dbo.PasswordResetToken SET Utilise=1 WHERE TokenHash=@Hash", connection, transaction);
        update.Parameters.Add("@Password", SqlDbType.NVarChar, 255).Value = PasswordService.HacherMotDePasse(password);
        update.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        update.Parameters.Add("@Hash", SqlDbType.NVarChar, 128).Value = hash;
        await update.ExecuteNonQueryAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
    }
    public async Task<Client?> AuthenticateAsync(string email, string password, CancellationToken cancellationToken = default)
    {
        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        const string sql = """
            SELECT U.IdUtilisateur, U.Nom, U.Prenom, U.Email, U.Telephone, U.MotDePasseHash,
                   C.IdClient, C.Adresse, C.DateInscription
            FROM dbo.Utilisateur U INNER JOIN dbo.Client C ON C.IdUtilisateur=U.IdUtilisateur
            WHERE U.Email=@Email AND U.Role='Client';
            """;
        await using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = email.Trim();
        await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken) || !PasswordService.VerifierMotDePasse(password, reader.GetString(5)))
            return null;
        return ReadClient(reader);
    }

    public async Task<Client> RegisterAsync(Client client, string password, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(client.Email) || string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("L’adresse e-mail et le mot de passe sont obligatoires.");
        if (AdminAccountService.IsAdminEmail(client.Email))
            throw new ArgumentException("Cette adresse est réservée aux comptes administrateur.");
        if (password.Length < 8)
            throw new ArgumentException("Le mot de passe doit contenir au moins 8 caractères.");
        if (System.Text.Encoding.UTF8.GetByteCount(password) > 72)
            throw new ArgumentException("Le mot de passe est trop long (72 octets maximum).");

        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using SqlTransaction transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            await using SqlCommand exists = new("SELECT COUNT(*) FROM dbo.Utilisateur WHERE Email=@Email", connection, transaction);
            exists.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = client.Email.Trim();
            if (Convert.ToInt32(await exists.ExecuteScalarAsync(cancellationToken)) > 0)
                throw new InvalidOperationException("Cette adresse e-mail est déjà utilisée.");

            const string userSql = "INSERT INTO dbo.Utilisateur (Nom, Prenom, Email, Telephone, MotDePasseHash, Role) OUTPUT INSERTED.IdUtilisateur VALUES (@Nom,@Prenom,@Email,@Telephone,@Hash,'Client');";
            await using SqlCommand user = new(userSql, connection, transaction);
            AddClientParameters(user, client, password);
            client.IdUtilisateur = Convert.ToInt32(await user.ExecuteScalarAsync(cancellationToken));
            await using SqlCommand clientCommand = new("INSERT INTO dbo.Client (IdUtilisateur, Adresse) OUTPUT INSERTED.IdClient VALUES (@Id,@Adresse)", connection, transaction);
            clientCommand.Parameters.Add("@Id", SqlDbType.Int).Value = client.IdUtilisateur;
            clientCommand.Parameters.Add("@Adresse", SqlDbType.NVarChar, 255).Value = (object?)client.Adresse ?? DBNull.Value;
            client.IdClient = Convert.ToInt32(await clientCommand.ExecuteScalarAsync(cancellationToken));
            client.Role = Role.Client;
            await transaction.CommitAsync(cancellationToken);
            return client;
        }
        catch { await transaction.RollbackAsync(cancellationToken); throw; }
    }

    public async Task<Client?> GetByIdAsync(int idClient, CancellationToken cancellationToken = default)
    {
        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using SqlCommand command = new("SELECT U.IdUtilisateur,U.Nom,U.Prenom,U.Email,U.Telephone,U.MotDePasseHash,C.IdClient,C.Adresse,C.DateInscription FROM dbo.Client C INNER JOIN dbo.Utilisateur U ON U.IdUtilisateur=C.IdUtilisateur WHERE C.IdClient=@Id", connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = idClient;
        await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? ReadClient(reader) : null;
    }

    public async Task UpdateAsync(Client client, CancellationToken cancellationToken = default)
    {
        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using SqlCommand check = new("SELECT COUNT(*) FROM dbo.Utilisateur WHERE Email=@Email AND IdUtilisateur <> (SELECT IdUtilisateur FROM dbo.Client WHERE IdClient=@Id)", connection);
        check.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = client.Email.Trim();
        check.Parameters.Add("@Id", SqlDbType.Int).Value = client.IdClient;
        if (Convert.ToInt32(await check.ExecuteScalarAsync(cancellationToken)) > 0)
            throw new InvalidOperationException("Cette adresse e-mail est déjà utilisée.");
        const string sql = "UPDATE U SET U.Nom=@Nom,U.Prenom=@Prenom,U.Email=@Email,U.Telephone=@Telephone FROM dbo.Utilisateur U INNER JOIN dbo.Client C ON C.IdUtilisateur=U.IdUtilisateur WHERE C.IdClient=@Id; UPDATE dbo.Client SET Adresse=@Adresse WHERE IdClient=@Id;";
        await using SqlCommand command = new(sql, connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = client.IdClient;
        command.Parameters.Add("@Nom", SqlDbType.NVarChar, 100).Value = client.Nom;
        command.Parameters.Add("@Prenom", SqlDbType.NVarChar, 100).Value = client.Prenom;
        command.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = client.Email.Trim();
        command.Parameters.Add("@Telephone", SqlDbType.NVarChar, 30).Value = (object?)client.Telephone ?? DBNull.Value;
        command.Parameters.Add("@Adresse", SqlDbType.NVarChar, 255).Value = (object?)client.Adresse ?? DBNull.Value;
        await command.ExecuteNonQueryAsync(cancellationToken);
    }

    private static void AddClientParameters(SqlCommand command, Client client, string password)
    {
        command.Parameters.Add("@Nom", SqlDbType.NVarChar, 100).Value = client.Nom;
        command.Parameters.Add("@Prenom", SqlDbType.NVarChar, 100).Value = client.Prenom;
        command.Parameters.Add("@Email", SqlDbType.NVarChar, 150).Value = client.Email.Trim();
        command.Parameters.Add("@Telephone", SqlDbType.NVarChar, 30).Value = (object?)client.Telephone ?? DBNull.Value;
        command.Parameters.Add("@Hash", SqlDbType.NVarChar, 255).Value = PasswordService.HacherMotDePasse(password);
    }

    private static Client ReadClient(SqlDataReader reader) => new()
    {
        IdUtilisateur = reader.GetInt32(0), Nom = reader.GetString(1), Prenom = reader.GetString(2), Email = reader.GetString(3),
        Telephone = reader.IsDBNull(4) ? null : reader.GetString(4), MotDePasseHash = reader.GetString(5), IdClient = reader.GetInt32(6),
        Adresse = reader.IsDBNull(7) ? null : reader.GetString(7), DateInscription = reader.GetDateTime(8), Role = Role.Client
    };
}
