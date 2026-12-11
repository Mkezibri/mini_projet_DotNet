using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using HotelReservation.Core.Models;
using HotelReservation.Core.Enums;
using HotelReservation.Core.Interfaces;
using HotelReservation.Data.Database;
using HotelReservation.Data.Logs;

namespace HotelReservation.Data.Services
{
    public class ReservationService : IReservationService
    {
        private readonly int idUtilisateur;
        private readonly Role role;
        private readonly int? idClientConnecte;
        private readonly int? idEmployeConnecte;

        public ReservationService(Utilisateur utilisateur)
        {
            idUtilisateur = utilisateur.IdUtilisateur;
            role = utilisateur.Role;

            if (utilisateur is Client client)
                idClientConnecte = client.IdClient;

            if (utilisateur is Employe employe)
                idEmployeConnecte = employe.IdEmploye;
        }
        private SqlDataReader ExecuterReservationAvecLog(
    SqlCommand commande)
        {
            try
            {
                return commande.ExecuteReader();
            }
            catch (SqlException ex) when (ex.Number == 50005)
            {
                LogService.Warning(
                    $"Réservation refusée : chevauchement. " +
                    $"Utilisateur ID={idUtilisateur}");

                throw;
            }
            catch (SqlException ex)
            {
                LogService.Error(
                    $"Erreur de réservation SQL : {ex.Number}");

                throw;
            }
        }
        // 1. Vérifier la disponibilité
        public bool VerifierDisponibilite(
            int idChambre,
            DateTime dateArrivee,
            DateTime dateDepart)
        {
            if (dateDepart.Date <= dateArrivee.Date)
            {
                throw new ArgumentException(
                    "Les dates sont invalides.");
            }

            using var connexion =
                DatabaseConnection.GetConnection();

            connexion.Open();

            using var cmd = new SqlCommand(
                "dbo.VerifierDisponibilite", connexion);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(
                "@IdChambre", SqlDbType.Int)
                .Value = idChambre;

            cmd.Parameters.Add(
                "@DateArrivee", SqlDbType.Date)
                .Value = dateArrivee.Date;

            cmd.Parameters.Add(
                "@DateDepart", SqlDbType.Date)
                .Value = dateDepart.Date;

            return Convert.ToBoolean(
                cmd.ExecuteScalar());
        }

        // 2. Créer une réservation
        public Reservation CreerReservation(
            Reservation reservation)
        {
            if (reservation.DateDepart.Date <=
                reservation.DateArrivee.Date)
            {
                throw new ArgumentException(
                    "Les dates sont invalides.");
            }

            if (reservation.NombrePersonnes <= 0)
            {
                throw new ArgumentException(
                    "Nombre de personnes invalide.");
            }

            if (role == Role.Client)
            {
                if (idClientConnecte == null ||
                    reservation.IdClient != idClientConnecte)
                {
                    throw new UnauthorizedAccessException(
                        "Réservation non autorisée.");
                }

                reservation.IdEmploye = null;
            }
            else
            {
                VerifierPersonnel();

                reservation.IdEmploye = idEmployeConnecte;
            }

            using var connexion =
                DatabaseConnection.GetConnection();

            connexion.Open();

            using var cmd = new SqlCommand(
                "dbo.CreerReservation", connexion);

            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add(
                "@IdClient", SqlDbType.Int)
                .Value = reservation.IdClient;

            cmd.Parameters.Add(
                "@IdEmploye", SqlDbType.Int)
                .Value = (object?)reservation.IdEmploye
                         ?? DBNull.Value;

            cmd.Parameters.Add(
                "@IdChambre", SqlDbType.Int)
                .Value = reservation.IdChambre;

            cmd.Parameters.Add(
                "@DateArrivee", SqlDbType.Date)
                .Value = reservation.DateArrivee.Date;

            cmd.Parameters.Add(
                "@DateDepart", SqlDbType.Date)
                .Value = reservation.DateDepart.Date;

            cmd.Parameters.Add(
                "@NombrePersonnes", SqlDbType.Int)
                .Value = reservation.NombrePersonnes;

            using var reader =
                ExecuterReservationAvecLog(cmd);

            if (!reader.Read())
            {
                throw new InvalidOperationException(
                    "La réservation n'a pas été créée.");
            }

            reservation.IdReservation =
                Convert.ToInt32(
                    reader["IdReservation"]);

            reservation.MontantTotal =
                Convert.ToDecimal(
                    reader["MontantTotal"]);

            reservation.Statut =
                StatutReservation.EnAttentePaiement;

            LogService.Info(
                $"Réservation créée : " +
                $"ID={reservation.IdReservation}, " +
                $"Chambre={reservation.IdChambre}, " +
                $"Client={reservation.IdClient}, " +
                $"Montant={reservation.MontantTotal}");

            return reservation;
        }

        // 3. Afficher toutes les réservations
        public List<Reservation> GetAll()
        {
            VerifierPersonnel();

            return LireReservations(null);
        }

        // 4. Afficher les réservations d'un client
        public List<Reservation> GetByClient(int idClient)
        {
            if (role == Role.Client)
            {
                if (idClientConnecte != idClient)
                {
                    throw new UnauthorizedAccessException(
                        "Accès non autorisé.");
                }
            }
            else
            {
                VerifierPersonnel();
            }

            return LireReservations(idClient);
        }

        // 5. Vérifier les permissions
        private void VerifierPersonnel()
        {
            if ((role != Role.Administrateur &&
                 role != Role.Employe) ||
                 idEmployeConnecte == null)
            {
                throw new UnauthorizedAccessException(
                    "Accès réservé au personnel.");
            }
        }

        // 6. Lecture des réservations depuis SQL
        private List<Reservation> LireReservations(
            int? idClient)
        {
            List<Reservation> reservations =
                new List<Reservation>();

            using var connexion =
                DatabaseConnection.GetConnection();

            connexion.Open();

            string sql = @"
                SELECT IdReservation,
                       IdClient,
                       IdEmploye,
                       IdChambre,
                       DateReservation,
                       DateArrivee,
                       DateDepart,
                       NombrePersonnes,
                       Statut,
                       MontantTotal
                FROM Reservation
                WHERE @IdClient IS NULL
                   OR IdClient = @IdClient
                ORDER BY DateReservation DESC";

            using var cmd =
                new SqlCommand(sql, connexion);

            cmd.Parameters.Add(
                "@IdClient", SqlDbType.Int)
                .Value = (object?)idClient ?? DBNull.Value;

            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Reservation reservation =
                    new Reservation
                    {
                        IdReservation = Convert.ToInt32(
                            reader["IdReservation"]),

                        IdClient = Convert.ToInt32(
                            reader["IdClient"]),

                        IdEmploye =
                            reader["IdEmploye"] == DBNull.Value
                            ? null
                            : Convert.ToInt32(
                                reader["IdEmploye"]),

                        IdChambre = Convert.ToInt32(
                            reader["IdChambre"]),

                        DateReservation = Convert.ToDateTime(
                            reader["DateReservation"]),

                        DateArrivee = Convert.ToDateTime(
                            reader["DateArrivee"]),

                        DateDepart = Convert.ToDateTime(
                            reader["DateDepart"]),

                        NombrePersonnes = Convert.ToInt32(
                            reader["NombrePersonnes"]),

                        Statut = Enum.Parse<StatutReservation>(
                            reader["Statut"].ToString()!),

                        MontantTotal = Convert.ToDecimal(
                            reader["MontantTotal"])
                    };

                reservations.Add(reservation);
            }

            return reservations;
        }
    }
}