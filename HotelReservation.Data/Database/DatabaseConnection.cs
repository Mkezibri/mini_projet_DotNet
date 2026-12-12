using Microsoft.Data.SqlClient;

namespace HotelReservation.Data.Database
{
    public static class DatabaseConnection
    {
        private static string connectionString =
            @"Server=localhost;Database=HotelReservationDB;Integrated Security=True;TrustServerCertificate=True;";

        public static async Task InitializeAsync(string? configuredConnectionString = null, CancellationToken cancellationToken = default)
        {
            if (!string.IsNullOrWhiteSpace(configuredConnectionString))
                connectionString = configuredConnectionString;

            SqlConnectionStringBuilder builder = new(connectionString);
            string databaseName = builder.InitialCatalog;
            if (string.IsNullOrWhiteSpace(databaseName))
                throw new InvalidOperationException("La chaîne de connexion doit définir une base de données.");

            builder.InitialCatalog = "master";
            await using (SqlConnection connection = new(builder.ConnectionString))
            {
                await connection.OpenAsync(cancellationToken);
                string escapedDatabaseName = databaseName.Replace("]", "]]");
                await using SqlCommand createDatabase = new(
                    $"IF DB_ID(N'{databaseName.Replace("'", "''")}') IS NULL CREATE DATABASE [{escapedDatabaseName}];",
                    connection);
                await createDatabase.ExecuteNonQueryAsync(cancellationToken);
            }

            await using SqlConnection database = GetConnection();
            await database.OpenAsync(cancellationToken);
            const string schema = """
                IF OBJECT_ID(N'dbo.Utilisateur', N'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.Utilisateur (
                        IdUtilisateur int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Utilisateur PRIMARY KEY,
                        Nom nvarchar(100) NOT NULL,
                        Prenom nvarchar(100) NOT NULL,
                        Email nvarchar(150) NOT NULL CONSTRAINT UQ_Utilisateur_Email UNIQUE,
                        Telephone nvarchar(30) NULL,
                        MotDePasseHash nvarchar(255) NOT NULL,
                        Role nvarchar(30) NOT NULL
                    );
                END;
                IF OBJECT_ID(N'dbo.Client', N'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.Client (
                        IdClient int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Client PRIMARY KEY,
                        IdUtilisateur int NOT NULL CONSTRAINT UQ_Client_IdUtilisateur UNIQUE,
                        Adresse nvarchar(255) NULL,
                        DateInscription datetime2 NOT NULL CONSTRAINT DF_Client_DateInscription DEFAULT GETDATE(),
                        CONSTRAINT FK_Client_Utilisateur FOREIGN KEY (IdUtilisateur) REFERENCES dbo.Utilisateur(IdUtilisateur)
                    );
                END;
                IF OBJECT_ID(N'dbo.Employe', N'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.Employe (
                        IdEmploye int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Employe PRIMARY KEY,
                        IdUtilisateur int NOT NULL CONSTRAINT UQ_Employe_IdUtilisateur UNIQUE,
                        Matricule nvarchar(50) NOT NULL CONSTRAINT UQ_Employe_Matricule UNIQUE,
                        Poste nvarchar(100) NOT NULL,
                        CONSTRAINT FK_Employe_Utilisateur FOREIGN KEY (IdUtilisateur) REFERENCES dbo.Utilisateur(IdUtilisateur)
                    );
                END;
                IF OBJECT_ID(N'dbo.Administrateur', N'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.Administrateur (
                        IdEmploye int NOT NULL CONSTRAINT PK_Administrateur PRIMARY KEY,
                        CONSTRAINT FK_Administrateur_Employe FOREIGN KEY (IdEmploye) REFERENCES dbo.Employe(IdEmploye)
                    );
                END;
                IF OBJECT_ID(N'dbo.TypeChambre', N'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.TypeChambre (
                        IdType int IDENTITY(1,1) NOT NULL CONSTRAINT PK_TypeChambre PRIMARY KEY,
                        Nom nvarchar(100) NOT NULL CONSTRAINT UQ_TypeChambre_Nom UNIQUE,
                        Description nvarchar(1000) NULL,
                        Capacite int NOT NULL
                    );
                END;
                IF OBJECT_ID(N'dbo.Chambre', N'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.Chambre (
                        IdChambre int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Chambre PRIMARY KEY,
                        IdType int NOT NULL,
                        Numero nvarchar(20) NOT NULL CONSTRAINT UQ_Chambre_Numero UNIQUE,
                        Etage int NOT NULL,
                        Statut nvarchar(30) NOT NULL CONSTRAINT DF_Chambre_Statut DEFAULT N'Disponible',
                        Description nvarchar(1000) NULL,
                        Capacite int NOT NULL CONSTRAINT DF_Chambre_Capacite DEFAULT 2,
                        Equipements nvarchar(1000) NOT NULL CONSTRAINT DF_Chambre_Equipements DEFAULT N'',
                        CONSTRAINT FK_Chambre_TypeChambre FOREIGN KEY (IdType) REFERENCES dbo.TypeChambre(IdType)
                    );
                END;
                IF OBJECT_ID(N'dbo.Tarif', N'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.Tarif (
                        IdTarif int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Tarif PRIMARY KEY,
                        IdChambre int NOT NULL,
                        PrixParNuit decimal(18,2) NOT NULL,
                        DateDebut date NOT NULL,
                        DateFin date NOT NULL,
                        CONSTRAINT FK_Tarif_Chambre FOREIGN KEY (IdChambre) REFERENCES dbo.Chambre(IdChambre)
                    );
                END;
                IF OBJECT_ID(N'dbo.Reservation', N'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.Reservation (
                        IdReservation int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Reservation PRIMARY KEY,
                        IdClient int NOT NULL,
                        IdEmploye int NULL,
                        IdChambre int NOT NULL,
                        DateReservation datetime2 NOT NULL CONSTRAINT DF_Reservation_DateReservation DEFAULT GETDATE(),
                        DateArrivee datetime2 NOT NULL,
                        DateDepart datetime2 NOT NULL,
                        NombrePersonnes int NOT NULL,
                        Statut nvarchar(50) NOT NULL,
                        MontantTotal decimal(18,2) NOT NULL,
                        PrixParNuit decimal(18,2) NOT NULL CONSTRAINT DF_Reservation_PrixParNuit DEFAULT 0,
                        MontantPenalite decimal(18,2) NOT NULL CONSTRAINT DF_Reservation_MontantPenalite DEFAULT 0,
                        CONSTRAINT FK_Reservation_Client FOREIGN KEY (IdClient) REFERENCES dbo.Client(IdClient),
                        CONSTRAINT FK_Reservation_Employe FOREIGN KEY (IdEmploye) REFERENCES dbo.Employe(IdEmploye),
                        CONSTRAINT FK_Reservation_Chambre FOREIGN KEY (IdChambre) REFERENCES dbo.Chambre(IdChambre)
                    );
                END;
                IF COL_LENGTH(N'dbo.Reservation', N'PrixParNuit') IS NULL
                    ALTER TABLE dbo.Reservation ADD PrixParNuit decimal(18,2) NOT NULL CONSTRAINT DF_Reservation_PrixParNuit DEFAULT 0 WITH VALUES;
                IF COL_LENGTH(N'dbo.Reservation', N'MontantPenalite') IS NULL
                    ALTER TABLE dbo.Reservation ADD MontantPenalite decimal(18,2) NOT NULL CONSTRAINT DF_Reservation_MontantPenalite DEFAULT 0 WITH VALUES;
                IF OBJECT_ID(N'dbo.Paiement', N'U') IS NULL
                BEGIN
                    CREATE TABLE dbo.Paiement (
                        IdPaiement int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Paiement PRIMARY KEY,
                        IdReservation int NOT NULL,
                        DatePaiement datetime2 NOT NULL,
                        Montant decimal(18,2) NOT NULL,
                        ModePaiement nvarchar(30) NOT NULL,
                        Statut nvarchar(30) NOT NULL,
                        CONSTRAINT FK_Paiement_Reservation FOREIGN KEY (IdReservation) REFERENCES dbo.Reservation(IdReservation)
                    );
                END;
                IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE object_id = OBJECT_ID(N'dbo.Reservation') AND name = N'IX_Reservation_Chambre_Dates')
                    CREATE INDEX IX_Reservation_Chambre_Dates ON dbo.Reservation (IdChambre, DateArrivee, DateDepart) INCLUDE (Statut);

                """;
            await using SqlCommand createSchema = new(schema, database);
            await createSchema.ExecuteNonQueryAsync(cancellationToken);

            bool capacityColumnMissing;
            await using (SqlCommand checkRoomColumns = new("SELECT CASE WHEN COL_LENGTH(N'dbo.Chambre',N'Capacite') IS NULL THEN 1 ELSE 0 END", database))
                capacityColumnMissing = Convert.ToInt32(await checkRoomColumns.ExecuteScalarAsync(cancellationToken)) == 1;

            const string migrateRoomColumns = """
                IF COL_LENGTH(N'dbo.Chambre', N'Description') IS NULL
                    ALTER TABLE dbo.Chambre ADD Description nvarchar(1000) NULL;
                IF COL_LENGTH(N'dbo.Chambre', N'Capacite') IS NULL
                    ALTER TABLE dbo.Chambre ADD Capacite int NOT NULL CONSTRAINT DF_Chambre_Capacite DEFAULT 2 WITH VALUES;
                IF COL_LENGTH(N'dbo.Chambre', N'Equipements') IS NULL
                    ALTER TABLE dbo.Chambre ADD Equipements nvarchar(1000) NOT NULL CONSTRAINT DF_Chambre_Equipements DEFAULT N'' WITH VALUES;
                """;
            await using (SqlCommand migrate = new(migrateRoomColumns, database))
                await migrate.ExecuteNonQueryAsync(cancellationToken);

            if (capacityColumnMissing)
            {
                const string backfillCapacity = "UPDATE C SET Capacite=T.Capacite FROM dbo.Chambre C INNER JOIN dbo.TypeChambre T ON T.IdType=C.IdType";
                await using SqlCommand backfill = new(backfillCapacity, database);
                await backfill.ExecuteNonQueryAsync(cancellationToken);
            }

            const string seedRoomCatalog = """
                IF NOT EXISTS (SELECT 1 FROM dbo.Chambre)
                BEGIN
                    INSERT dbo.TypeChambre (Nom, Description, Capacite)
                    SELECT catalog.Nom,catalog.Description,catalog.Capacite
                    FROM (VALUES
                        (N'Chambre Classique', N'Un cocon élégant et lumineux, idéal pour une escapade à deux.', 2),
                        (N'Chambre Deluxe', N'Une chambre spacieuse aux matières nobles et au confort raffiné.', 2),
                        (N'Suite Junior', N'Un espace généreux avec salon privé pour un séjour d’exception.', 3),
                        (N'Suite Familiale', N'Une suite confortable pensée pour accueillir toute la famille.', 4)
                    ) catalog(Nom,Description,Capacite)
                    WHERE NOT EXISTS (SELECT 1 FROM dbo.TypeChambre existing WHERE existing.Nom=catalog.Nom);

                    INSERT dbo.Chambre (IdType, Numero, Etage, Statut, Description, Capacite, Equipements)
                    SELECT IdType, N'101', 1, N'Disponible', Description, Capacite, N'Wi-Fi, climatisation, coffre-fort' FROM dbo.TypeChambre WHERE Nom = N'Chambre Classique'
                    UNION ALL
                    SELECT IdType, N'201', 2, N'Disponible', Description, Capacite, N'Wi-Fi, climatisation, minibar, balcon' FROM dbo.TypeChambre WHERE Nom = N'Chambre Deluxe'
                    UNION ALL
                    SELECT IdType, N'301', 3, N'Disponible', Description, Capacite, N'Wi-Fi, salon, minibar, baignoire' FROM dbo.TypeChambre WHERE Nom = N'Suite Junior'
                    UNION ALL
                    SELECT IdType, N'401', 4, N'Disponible', Description, Capacite, N'Wi-Fi, deux chambres, salon, kitchenette' FROM dbo.TypeChambre WHERE Nom = N'Suite Familiale';

                    INSERT dbo.Tarif (IdChambre, PrixParNuit, DateDebut, DateFin)
                    SELECT IdChambre,
                           CASE Numero
                               WHEN N'101' THEN 149.00
                               WHEN N'201' THEN 219.00
                               WHEN N'301' THEN 349.00
                               ELSE 279.00
                           END,
                           '2020-01-01', '2100-12-31'
                    FROM dbo.Chambre;
                END;
                """;
            await using SqlCommand seedRooms = new(seedRoomCatalog, database);
            await seedRooms.ExecuteNonQueryAsync(cancellationToken);
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}