using System.Data;
using HotelReservation.Core.DTOs;
using HotelReservation.Core.Enums;
using HotelReservation.Data.Database;
using Microsoft.Data.SqlClient;

namespace HotelReservation.Data.Services;

public sealed class RoomManagementService
{
    public async Task<IReadOnlyList<ClientRoomDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        List<ClientRoomDto> rooms = [];
        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        const string sql = "SELECT C.IdChambre,C.Numero,C.Etage,C.Statut,T.Nom,T.Description,T.Capacite,COALESCE((SELECT TOP 1 TR.PrixParNuit FROM dbo.Tarif TR WHERE TR.IdChambre=C.IdChambre ORDER BY TR.DateDebut DESC),0) FROM dbo.Chambre C INNER JOIN dbo.TypeChambre T ON T.IdType=C.IdType ORDER BY C.Numero";
        const string sql = """
            SELECT C.IdChambre,C.Numero,C.Etage,
                   CASE WHEN C.Statut='Maintenance' THEN N'Maintenance'
                        WHEN EXISTS (SELECT 1 FROM dbo.Reservation R WHERE R.IdChambre=C.IdChambre AND R.Statut IN ('EnAttentePaiement','Confirmee') AND R.DateArrivee<=CONVERT(date,GETDATE()) AND R.DateDepart>CONVERT(date,GETDATE())) THEN N'Occupee'
                        ELSE N'Disponible' END,
                   T.Nom,COALESCE(C.Description,T.Description),C.Capacite,
                   COALESCE((SELECT TOP 1 TR.PrixParNuit FROM dbo.Tarif TR WHERE TR.IdChambre=C.IdChambre ORDER BY TR.DateDebut DESC),0),
                   C.Equipements,C.Statut
            FROM dbo.Chambre C INNER JOIN dbo.TypeChambre T ON T.IdType=C.IdType
            ORDER BY C.Numero;
            """;
        await using SqlCommand command = new(sql, connection);
        await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            string type = reader.GetString(4);
            rooms.Add(new ClientRoomDto
            {
                IdChambre = reader.GetInt32(0),
                Numero = reader.GetString(1),
                Etage = reader.GetInt32(2),
                Statut = reader.GetString(3),
                Type = type,
                Description = reader.IsDBNull(5) ? null : reader.GetString(5),
                Capacite = reader.GetInt32(6),
                PrixParNuit = reader.GetDecimal(7),
                Equipements = reader.GetString(8),
                EnMaintenance = reader.GetString(9) == "Maintenance",
                PhotoUrl = GetPhotoUrl(type)
            });
        }
        return rooms;
    }

    public async Task AddAsync(RoomManagementInput room, CancellationToken cancellationToken = default)
    {
        Validate(room);
        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using SqlTransaction transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            int typeId = await FindOrCreateTypeAsync(connection, transaction, room, cancellationToken);
            const string insertRoom = """
                INSERT dbo.Chambre (IdType,Numero,Etage,Statut,Description,Capacite,Equipements)
                VALUES (@Type,@Numero,@Floor,'Disponible',@Description,@Capacity,@Amenities);
                SELECT CONVERT(int,SCOPE_IDENTITY());
                """;
            await using SqlCommand command = new(insertRoom, connection, transaction);
            AddRoomParameters(command, room, typeId);
            int id = Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken));
            await InsertRateAsync(connection, transaction, id, room.PrixParNuit, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            await transaction.RollbackAsync(cancellationToken);
            throw new InvalidOperationException("Ce code de chambre est déjà utilisé.", ex);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task AddAsync(int idType, string numero, int etage, CancellationToken cancellationToken = default)
    {
        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        const string templateSql = """
            SELECT T.Nom,T.Description,T.Capacite,
                   (SELECT TOP 1 TR.PrixParNuit
                    FROM dbo.Chambre Existing
                    INNER JOIN dbo.Tarif TR ON TR.IdChambre=Existing.IdChambre
                    WHERE Existing.IdType=T.IdType
                    ORDER BY TR.DateDebut DESC)
            FROM dbo.TypeChambre T
            WHERE T.IdType=@Type;
            """;
        await using SqlCommand command = new(templateSql, connection);
        command.Parameters.Add("@Type", SqlDbType.Int).Value = idType;
        await using SqlDataReader reader = await command.ExecuteReaderAsync(cancellationToken);
        if (!await reader.ReadAsync(cancellationToken) || reader.IsDBNull(3))
            throw new InvalidOperationException("Ce type n’a pas encore de tarif. Ajoutez la chambre depuis l’espace administrateur pour définir son prix.");

        RoomManagementInput room = new()
        {
            Numero = numero,
            Type = reader.GetString(0),
            Description = reader.IsDBNull(1) ? null : reader.GetString(1),
            Capacite = reader.GetInt32(2),
            Etage = etage,
            PrixParNuit = reader.GetDecimal(3)
        };
        await reader.CloseAsync();
        await AddAsync(room, cancellationToken);
    }

    public async Task UpdateAsync(RoomManagementInput room, CancellationToken cancellationToken = default)
    {
        Validate(room);
        if (room.IdChambre <= 0)
            throw new ArgumentException("La chambre sélectionnée est invalide.");

        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using SqlTransaction transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            await using (SqlCommand exists = new("SELECT COUNT(*) FROM dbo.Chambre WITH (UPDLOCK,HOLDLOCK) WHERE IdChambre=@Id", connection, transaction))
            {
                exists.Parameters.Add("@Id", SqlDbType.Int).Value = room.IdChambre;
                if (Convert.ToInt32(await exists.ExecuteScalarAsync(cancellationToken)) == 0)
                    throw new InvalidOperationException("La chambre sélectionnée n’existe plus.");
            }

            const string bookingConflictSql = """
                SELECT COUNT(*) FROM dbo.Reservation WITH (UPDLOCK,HOLDLOCK)
                WHERE IdChambre=@Id AND Statut IN ('EnAttentePaiement','Confirmee')
                  AND DateDepart>CONVERT(date,GETDATE())
                  AND (@Maintenance=1 OR NombrePersonnes>@Capacity);
                """;
            await using (SqlCommand bookingConflict = new(bookingConflictSql, connection, transaction))
            {
                bookingConflict.Parameters.Add("@Id", SqlDbType.Int).Value = room.IdChambre;
                bookingConflict.Parameters.Add("@Maintenance", SqlDbType.Bit).Value = room.EnMaintenance;
                bookingConflict.Parameters.Add("@Capacity", SqlDbType.Int).Value = room.Capacite;
                if (Convert.ToInt32(await bookingConflict.ExecuteScalarAsync(cancellationToken)) > 0)
                    throw new InvalidOperationException("La capacité ou la mise en maintenance ne peut pas invalider une réservation active.");
            }

            int typeId = await FindOrCreateTypeAsync(connection, transaction, room, cancellationToken);
            const string updateRoom = """
                UPDATE dbo.Chambre
                SET IdType=@Type,Numero=@Numero,Etage=@Floor,Description=@Description,Capacite=@Capacity,Equipements=@Amenities,
                    Statut=CASE WHEN @Maintenance=1 THEN 'Maintenance' ELSE 'Disponible' END
                WHERE IdChambre=@Id;
                UPDATE dbo.Tarif SET PrixParNuit=@Price WHERE IdChambre=@Id;
                """;
            await using SqlCommand command = new(updateRoom, connection, transaction);
            AddRoomParameters(command, room, typeId);
            command.Parameters.Add("@Id", SqlDbType.Int).Value = room.IdChambre;
            command.Parameters.Add("@Maintenance", SqlDbType.Bit).Value = room.EnMaintenance;
            AddMoney(command, "@Price", room.PrixParNuit);
            int updated = await command.ExecuteNonQueryAsync(cancellationToken);
            if (updated < 1)
                throw new InvalidOperationException("La chambre n’a pas pu être mise à jour.");

            await using SqlCommand rateCount = new("SELECT COUNT(*) FROM dbo.Tarif WHERE IdChambre=@Id", connection, transaction);
            rateCount.Parameters.Add("@Id", SqlDbType.Int).Value = room.IdChambre;
            if (Convert.ToInt32(await rateCount.ExecuteScalarAsync(cancellationToken)) == 0)
                await InsertRateAsync(connection, transaction, room.IdChambre, room.PrixParNuit, cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            await transaction.RollbackAsync(cancellationToken);
            throw new InvalidOperationException("Ce code de chambre est déjà utilisé.", ex);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task DeleteAsync(int roomId, CancellationToken cancellationToken = default)
    {
        if (roomId <= 0)
            throw new ArgumentOutOfRangeException(nameof(roomId));

        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using SqlTransaction transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            await using SqlCommand roomExists = new("SELECT COUNT(*) FROM dbo.Chambre WITH (UPDLOCK,HOLDLOCK) WHERE IdChambre=@Id", connection, transaction);
            roomExists.Parameters.Add("@Id", SqlDbType.Int).Value = roomId;
            if (Convert.ToInt32(await roomExists.ExecuteScalarAsync(cancellationToken)) == 0)
                throw new InvalidOperationException("La chambre sélectionnée n’existe plus.");

            await using SqlCommand hasReservations = new("SELECT COUNT(*) FROM dbo.Reservation WITH (UPDLOCK,HOLDLOCK) WHERE IdChambre=@Id", connection, transaction);
            hasReservations.Parameters.Add("@Id", SqlDbType.Int).Value = roomId;
            if (Convert.ToInt32(await hasReservations.ExecuteScalarAsync(cancellationToken)) > 0)
                throw new InvalidOperationException("Cette chambre possède un historique de réservations et ne peut pas être supprimée. Vous pouvez la conserver et la retirer du service depuis la gestion de maintenance.");

            await using SqlCommand delete = new("DELETE FROM dbo.Tarif WHERE IdChambre=@Id; DELETE FROM dbo.Chambre WHERE IdChambre=@Id;", connection, transaction);
            delete.Parameters.Add("@Id", SqlDbType.Int).Value = roomId;
            await delete.ExecuteNonQueryAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task UpdateStatusAsync(int idChambre, StatutChambre status, CancellationToken cancellationToken = default)
    {
        if (status == StatutChambre.Occupee)
            throw new InvalidOperationException("L’occupation est calculée automatiquement à partir des réservations actives.");
        await using SqlConnection connection = DatabaseConnection.GetConnection();
        await connection.OpenAsync(cancellationToken);
        await using SqlTransaction transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
        try
        {
            await using SqlCommand roomExists = new("SELECT COUNT(*) FROM dbo.Chambre WITH (UPDLOCK,HOLDLOCK) WHERE IdChambre=@Id", connection, transaction);
            roomExists.Parameters.Add("@Id", SqlDbType.Int).Value = idChambre;
            if (Convert.ToInt32(await roomExists.ExecuteScalarAsync(cancellationToken)) == 0)
                throw new InvalidOperationException("La chambre sélectionnée n’existe plus.");

            if (status == StatutChambre.Maintenance)
            {
                await using SqlCommand activeBookings = new("SELECT COUNT(*) FROM dbo.Reservation WITH (UPDLOCK,HOLDLOCK) WHERE IdChambre=@Id AND Statut IN ('EnAttentePaiement','Confirmee') AND DateDepart>CONVERT(date,GETDATE())", connection, transaction);
                activeBookings.Parameters.Add("@Id", SqlDbType.Int).Value = idChambre;
                if (Convert.ToInt32(await activeBookings.ExecuteScalarAsync(cancellationToken)) > 0)
                    throw new InvalidOperationException("La chambre ne peut pas être mise en maintenance tant qu’elle possède une réservation active.");
            }

            await using SqlCommand command = new("UPDATE dbo.Chambre SET Statut=@Statut WHERE IdChambre=@Id", connection, transaction);
            command.Parameters.Add("@Id", SqlDbType.Int).Value = idChambre;
            command.Parameters.Add("@Statut", SqlDbType.NVarChar, 30).Value = status.ToString();
            await command.ExecuteNonQueryAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }
    }

    private static async Task<int> FindOrCreateTypeAsync(SqlConnection connection, SqlTransaction transaction, RoomManagementInput room, CancellationToken cancellationToken)
    {
        await using SqlCommand find = new("SELECT IdType FROM dbo.TypeChambre WITH (UPDLOCK,HOLDLOCK) WHERE Nom=@Name", connection, transaction);
        find.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = room.Type.Trim();
        object? existing = await find.ExecuteScalarAsync(cancellationToken);
        if (existing is not null)
            return Convert.ToInt32(existing);

        await using SqlCommand create = new("INSERT dbo.TypeChambre (Nom,Description,Capacite) OUTPUT INSERTED.IdType VALUES (@Name,@Description,@Capacity)", connection, transaction);
        create.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = room.Type.Trim();
        create.Parameters.Add("@Description", SqlDbType.NVarChar, 1000).Value = (object?)room.Description?.Trim() ?? DBNull.Value;
        create.Parameters.Add("@Capacity", SqlDbType.Int).Value = room.Capacite;
        return Convert.ToInt32(await create.ExecuteScalarAsync(cancellationToken));
    }

    private static async Task InsertRateAsync(SqlConnection connection, SqlTransaction transaction, int roomId, decimal price, CancellationToken cancellationToken)
    {
        await using SqlCommand rate = new("INSERT dbo.Tarif (IdChambre,PrixParNuit,DateDebut,DateFin) VALUES (@Id,@Price,'2020-01-01','2100-12-31')", connection, transaction);
        rate.Parameters.Add("@Id", SqlDbType.Int).Value = roomId;
        AddMoney(rate, "@Price", price);
        await rate.ExecuteNonQueryAsync(cancellationToken);
    }

    private static void AddRoomParameters(SqlCommand command, RoomManagementInput room, int typeId)
    {
        command.Parameters.Add("@Type", SqlDbType.Int).Value = typeId;
        command.Parameters.Add("@Numero", SqlDbType.NVarChar, 20).Value = room.Numero.Trim();
        command.Parameters.Add("@Floor", SqlDbType.Int).Value = room.Etage;
        command.Parameters.Add("@Description", SqlDbType.NVarChar, 1000).Value = (object?)room.Description?.Trim() ?? DBNull.Value;
        command.Parameters.Add("@Capacity", SqlDbType.Int).Value = room.Capacite;
        command.Parameters.Add("@Amenities", SqlDbType.NVarChar, 1000).Value = room.Equipements?.Trim() ?? "";
    }

    private static void AddMoney(SqlCommand command, string name, decimal value)
    {
        SqlParameter parameter = command.Parameters.Add(name, SqlDbType.Decimal);
        parameter.Precision = 18;
        parameter.Scale = 2;
        parameter.Value = value;
    }

    private static void Validate(RoomManagementInput room)
    {
        if (string.IsNullOrWhiteSpace(room.Numero) || room.Numero.Trim().Length > 20)
            throw new ArgumentException("Le code de chambre est obligatoire et limité à 20 caractères.");
        if (string.IsNullOrWhiteSpace(room.Type) || room.Type.Trim().Length > 100)
            throw new ArgumentException("Le type de chambre est obligatoire et limité à 100 caractères.");
        if (room.Etage < 0 || room.Etage > 100)
            throw new ArgumentOutOfRangeException(nameof(room.Etage), "L’étage doit être compris entre 0 et 100.");
        if (room.Capacite < 1 || room.Capacite > 20)
            throw new ArgumentOutOfRangeException(nameof(room.Capacite), "La capacité doit être comprise entre 1 et 20 personnes.");
        if (room.PrixParNuit <= 0 || room.PrixParNuit > 100000)
            throw new ArgumentOutOfRangeException(nameof(room.PrixParNuit), "Le tarif doit être supérieur à 0 et inférieur ou égal à 100 000 €.");
        if ((room.Description?.Length ?? 0) > 1000 || (room.Equipements?.Length ?? 0) > 1000)
            throw new ArgumentException("La description et les équipements sont limités à 1 000 caractères.");
    }

    private static string GetPhotoUrl(string type) => type switch
    {
        "Chambre Deluxe" => "https://images.unsplash.com/photo-1618221195710-dd6b41faaea6?auto=format&fit=crop&w=1400&q=85",
        "Suite Junior" => "https://images.unsplash.com/photo-1616486338812-3dadae4b4ace?auto=format&fit=crop&w=1400&q=85",
        "Suite Familiale" => "https://images.unsplash.com/photo-1571896349842-33c89424de2d?auto=format&fit=crop&w=1400&q=85",
        _ => "https://images.unsplash.com/photo-1611892440504-42a792e24d32?auto=format&fit=crop&w=1400&q=85"
    };
}
