using Microsoft.Data.SqlClient;

namespace HotelReservation.Data.Database;

public static class TransversalSchema
{
    public static async Task EnsureCreatedAsync(SqlConnection connection, CancellationToken cancellationToken = default)
    {
        const string sql = """
            IF OBJECT_ID(N'dbo.Notification', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.Notification (
                    IdNotification int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Notification PRIMARY KEY,
                    IdReservation int NOT NULL,
                    Destinataire nvarchar(255) NOT NULL,
                    Sujet nvarchar(255) NOT NULL,
                    Contenu nvarchar(max) NOT NULL,
                    DateEnvoi datetime2 NULL,
                    Statut nvarchar(30) NOT NULL
                );
            END;
            IF OBJECT_ID(N'dbo.Alerte', N'U') IS NULL
            BEGIN
                CREATE TABLE dbo.Alerte (
                    IdAlerte int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Alerte PRIMARY KEY,
                    Message nvarchar(500) NOT NULL,
                    DateAlerte datetime2 NOT NULL,
                    Type nvarchar(30) NOT NULL,
                    EstLue bit NOT NULL CONSTRAINT DF_Alerte_EstLue DEFAULT 0
                );
            END;
            """;
        using SqlCommand command = new(sql, connection);
        await command.ExecuteNonQueryAsync(cancellationToken);
    }
}
