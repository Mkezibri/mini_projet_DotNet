using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using HotelReservation.Core.Models;
using HotelReservation.Core.Enums;
using HotelReservation.Data.Database;
using HotelReservation.Data.Services;
using HotelReservation.Data.Logs;

namespace HotelReservation.Data.Repositories
{
    public class EmployeRepository
    {
        private readonly Utilisateur utilisateurConnecte;

        public EmployeRepository(Utilisateur utilisateur)
        {
            utilisateurConnecte = utilisateur;
        }

        // Vérification des autorisations
        private void VerifierPermission()
        {
            if (utilisateurConnecte.Role != Role.Administrateur)
            {
                throw new UnauthorizedAccessException(
                    "Accès réservé aux administrateurs.");
            }
        }

        // 1. Afficher les employés
        public List<Employe> GetAll()
        {
            VerifierPermission();

            List<Employe> employes = new List<Employe>();

            using var connexion =
                DatabaseConnection.GetConnection();

            connexion.Open();

            string sql = @"
                SELECT E.IdEmploye, U.IdUtilisateur,
                       U.Nom, U.Prenom, U.Email,
                       U.Telephone, U.Role,
                       E.Matricule, E.Poste
                FROM Employe E
                INNER JOIN Utilisateur U
                    ON E.IdUtilisateur = U.IdUtilisateur
                WHERE U.Role = 'Employe'
                ORDER BY U.Nom, U.Prenom";

            using var cmd = new SqlCommand(sql, connexion);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Employe employe = new Employe
                {
                    IdEmploye = Convert.ToInt32(
                        reader["IdEmploye"]),

                    IdUtilisateur = Convert.ToInt32(
                        reader["IdUtilisateur"]),

                    Nom = reader["Nom"].ToString()!,
                    Prenom = reader["Prenom"].ToString()!,
                    Email = reader["Email"].ToString()!,
                    Telephone = reader["Telephone"].ToString(),
                    Matricule = reader["Matricule"].ToString()!,
                    Poste = reader["Poste"].ToString()!,
                    Role = Role.Employe
                };

                employes.Add(employe);
            }

            return employes;
        }

        // 2. Ajouter un employé
        public void Ajouter(Employe employe, string motDePasse)
        {
            VerifierPermission();

            string hash =
                PasswordService.HacherMotDePasse(motDePasse);

            using var connexion =
                DatabaseConnection.GetConnection();

            connexion.Open();

            using var transaction =
                connexion.BeginTransaction();

            try
            {
                string sqlUtilisateur = @"
                    INSERT INTO Utilisateur
                    (Nom, Prenom, Email, Telephone,
                     MotDePasseHash, Role)

                    OUTPUT INSERTED.IdUtilisateur

                    VALUES
                    (@Nom, @Prenom, @Email, @Telephone,
                     @Hash, 'Employe')";

                using var cmdUtilisateur = new SqlCommand(
                    sqlUtilisateur, connexion, transaction);

                cmdUtilisateur.Parameters.AddWithValue(
                    "@Nom", employe.Nom);

                cmdUtilisateur.Parameters.AddWithValue(
                    "@Prenom", employe.Prenom);

                cmdUtilisateur.Parameters.AddWithValue(
                    "@Email", employe.Email);

                cmdUtilisateur.Parameters.AddWithValue(
                    "@Telephone", employe.Telephone ?? "");

                cmdUtilisateur.Parameters.AddWithValue(
                    "@Hash", hash);

                int idUtilisateur = Convert.ToInt32(
                    cmdUtilisateur.ExecuteScalar());

                string sqlEmploye = @"
                    INSERT INTO Employe
                    (IdUtilisateur, Matricule, Poste)

                    VALUES
                    (@IdUtilisateur, @Matricule, @Poste)";

                using var cmdEmploye = new SqlCommand(
                    sqlEmploye, connexion, transaction);

                cmdEmploye.Parameters.AddWithValue(
                    "@IdUtilisateur", idUtilisateur);

                cmdEmploye.Parameters.AddWithValue(
                    "@Matricule", employe.Matricule);

                cmdEmploye.Parameters.AddWithValue(
                    "@Poste", employe.Poste);

                cmdEmploye.ExecuteNonQuery();

                transaction.Commit();
                LogService.Info(
                    $"Employé ajouté : " +
                    $"Utilisateur ID={idUtilisateur}, " +
                    $"Administrateur ID={utilisateurConnecte.IdUtilisateur}");
            }
            catch (Exception ex)
            {
                LogService.Error(
                    "Erreur de gestion des employés : " +
                    ex.GetType().Name);

                transaction.Rollback();

                throw;
            }
        }

        // 3. Modifier un employé
        public void Modifier(Employe employe)
        {
            VerifierPermission();

            using var connexion =
                DatabaseConnection.GetConnection();

            connexion.Open();

            using var transaction =
                connexion.BeginTransaction();

            try
            {
                string sqlUtilisateur = @"
                    UPDATE U
                    SET U.Nom = @Nom,
                        U.Prenom = @Prenom,
                        U.Email = @Email,
                        U.Telephone = @Telephone
                    FROM Utilisateur U
                    INNER JOIN Employe E
                        ON E.IdUtilisateur = U.IdUtilisateur
                    WHERE E.IdEmploye = @IdEmploye
                      AND U.Role = 'Employe'";

                using var cmdUtilisateur = new SqlCommand(
                    sqlUtilisateur, connexion, transaction);

                cmdUtilisateur.Parameters.AddWithValue(
                    "@Nom", employe.Nom);

                cmdUtilisateur.Parameters.AddWithValue(
                    "@Prenom", employe.Prenom);

                cmdUtilisateur.Parameters.AddWithValue(
                    "@Email", employe.Email);

                cmdUtilisateur.Parameters.AddWithValue(
                    "@Telephone", employe.Telephone ?? "");

                cmdUtilisateur.Parameters.AddWithValue(
                    "@IdEmploye", employe.IdEmploye);

                if (cmdUtilisateur.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException(
                        "Employé introuvable.");

                string sqlEmploye = @"
                    UPDATE Employe
                    SET Matricule = @Matricule,
                        Poste = @Poste
                    WHERE IdEmploye = @IdEmploye";

                using var cmdEmploye = new SqlCommand(
                    sqlEmploye, connexion, transaction);

                cmdEmploye.Parameters.AddWithValue(
                    "@Matricule", employe.Matricule);

                cmdEmploye.Parameters.AddWithValue(
                    "@Poste", employe.Poste);

                cmdEmploye.Parameters.AddWithValue(
                    "@IdEmploye", employe.IdEmploye);

                cmdEmploye.ExecuteNonQuery();

                transaction.Commit();
                LogService.Info(
                    $"Employé modifié : " +
                    $"ID={employe.IdEmploye}, " +
                    $"Administrateur ID={utilisateurConnecte.IdUtilisateur}");
            }
            catch (Exception ex)
            {
                LogService.Error(
                    "Erreur de gestion des employés : " +
                    ex.GetType().Name);

                transaction.Rollback();

                throw;
            }
        }

        // 4. Supprimer un employé
        public void Supprimer(int idEmploye)
        {
            VerifierPermission();

            using var connexion =
                DatabaseConnection.GetConnection();

            connexion.Open();

            using var transaction =
                connexion.BeginTransaction(
                    IsolationLevel.Serializable);

            try
            {
                string sql = @"
                    SELECT E.IdUtilisateur
                    FROM Employe E
                    INNER JOIN Utilisateur U
                        ON E.IdUtilisateur = U.IdUtilisateur
                    WHERE E.IdEmploye = @IdEmploye
                      AND U.Role = 'Employe'";

                using var cmdRecherche = new SqlCommand(
                    sql, connexion, transaction);

                cmdRecherche.Parameters.AddWithValue(
                    "@IdEmploye", idEmploye);

                object? resultat =
                    cmdRecherche.ExecuteScalar();

                if (resultat == null)
                    throw new InvalidOperationException(
                        "Employé introuvable.");

                int idUtilisateur =
                    Convert.ToInt32(resultat);

                string verification = @"
                    SELECT COUNT(*)
                    FROM Reservation
                    WHERE IdEmploye = @IdEmploye";

                using var cmdVerification = new SqlCommand(
                    verification, connexion, transaction);

                cmdVerification.Parameters.AddWithValue(
                    "@IdEmploye", idEmploye);

                int nombreReservations = Convert.ToInt32(
                    cmdVerification.ExecuteScalar());

                if (nombreReservations > 0)
                    throw new InvalidOperationException(
                        "Cet employé est associé à des réservations.");

                using var cmdEmploye = new SqlCommand(
                    "DELETE FROM Employe WHERE IdEmploye = @Id",
                    connexion, transaction);

                cmdEmploye.Parameters.AddWithValue(
                    "@Id", idEmploye);

                cmdEmploye.ExecuteNonQuery();

                using var cmdUtilisateur = new SqlCommand(
                    "DELETE FROM Utilisateur WHERE IdUtilisateur = @Id",
                    connexion, transaction);

                cmdUtilisateur.Parameters.AddWithValue(
                    "@Id", idUtilisateur);

                cmdUtilisateur.ExecuteNonQuery();

                transaction.Commit();
                LogService.Info(
                    $"Employé supprimé : " +
                    $"ID={idEmploye}, " +
                    $"Administrateur ID={utilisateurConnecte.IdUtilisateur}");
            }
            catch (Exception ex)
            {
                LogService.Error(
                    "Erreur de gestion des employés : " +
                    ex.GetType().Name);

                transaction.Rollback();

                throw;
            }
        }
    }
}