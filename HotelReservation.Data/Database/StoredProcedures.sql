-- Stored Procedure: VerifierDisponibilite
-- Vérifie si une chambre est disponible pour les dates données
CREATE OR ALTER PROCEDURE dbo.VerifierDisponibilite
    @IdChambre INT,
    @DateArrivee DATE,
    @DateDepart DATE
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Disponible BIT;

    -- Vérifie qu'il n'y a pas de réservation active qui chevauche les dates
    -- Les réservations annulées ne sont pas prises en compte
    SELECT @Disponible = CASE
        WHEN EXISTS (
            SELECT 1
            FROM dbo.Reservation R
            WHERE R.IdChambre = @IdChambre
              AND R.Statut <> 'Annulee'
              AND R.DateArrivee < @DateDepart
              AND R.DateDepart > @DateArrivee
        )
        THEN 0
        ELSE 1
    END;

    SELECT @Disponible AS Disponible;
END;
GO

-- Stored Procedure: CreerReservation
-- Crée une nouvelle réservation et retourne l'ID et le montant total
CREATE OR ALTER PROCEDURE dbo.CreerReservation
    @IdClient INT,
    @IdEmploye INT = NULL,
    @IdChambre INT,
    @DateArrivee DATE,
    @DateDepart DATE,
    @NombrePersonnes INT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRANSACTION;

    BEGIN TRY
        -- Vérifier la disponibilité
        IF EXISTS (
            SELECT 1
            FROM dbo.Reservation R
            WHERE R.IdChambre = @IdChambre
              AND R.Statut <> 'Annulee'
              AND R.DateArrivee < @DateDepart
              AND R.DateDepart > @DateArrivee
        )
        BEGIN
            -- Lever une erreur personnalisée pour le chevauchement
            RAISERROR('La chambre n''est pas disponible pour ces dates (chevauchement).', 16, 1);
        END;

        -- Calculer le nombre de nuits
        DECLARE @NombreNuits INT = DATEDIFF(DAY, @DateArrivee, @DateDepart);

        IF @NombreNuits <= 0
        BEGIN
            RAISERROR('Les dates sont invalides.', 16, 1);
        END;

        -- Récupérer le prix par nuit depuis la table Tarif
        DECLARE @PrixParNuit DECIMAL(18,2);
        SELECT TOP 1 @PrixParNuit = TR.PrixParNuit
        FROM dbo.Tarif TR
        WHERE TR.IdChambre = @IdChambre
          AND TR.DateDebut <= @DateArrivee
          AND (TR.DateFin IS NULL OR TR.DateFin >= @DateDepart)
        ORDER BY TR.DateDebut DESC;

        IF @PrixParNuit IS NULL
        BEGIN
            RAISERROR('Aucun tarif trouvé pour cette chambre sur ces dates.', 16, 1);
        END;

        -- Calculer le montant total
        DECLARE @MontantTotal DECIMAL(18,2) = @NombreNuits * @PrixParNuit;

        -- Insérer la réservation
        DECLARE @IdReservation INT;
        INSERT INTO dbo.Reservation (
            IdClient,
            IdEmploye,
            IdChambre,
            DateReservation,
            DateArrivee,
            DateDepart,
            NombrePersonnes,
            Statut,
            MontantTotal,
            PrixParNuit,
            MontantPenalite
        )
        VALUES (
            @IdClient,
            @IdEmploye,
            @IdChambre,
            GETDATE(),
            @DateArrivee,
            @DateDepart,
            @NombrePersonnes,
            'EnAttentePaiement',
            @MontantTotal,
            @PrixParNuit,
            0
        );

        SET @IdReservation = SCOPE_IDENTITY();

        COMMIT TRANSACTION;

        -- Retourner l'ID et le montant total
        SELECT
            @IdReservation AS IdReservation,
            @MontantTotal AS MontantTotal;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        -- Lever l'erreur avec le code 50005 pour le chevauchement
        IF ERROR_NUMBER() = 50000
        BEGIN
            RAISERROR('Chevauchement de réservation', 16, 1);
        END
        ELSE
        BEGIN
            THROW;
        END
    END CATCH;
END;
GO
