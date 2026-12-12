using Microsoft.Data.SqlClient;
using HotelReservation.Core.Models;
using HotelReservation.Core.Enums;
using HotelReservation.Data.Database;
using System.Data;

namespace HotelReservation.Data.Services
{
    public class AuthService
    {
        public Utilisateur? SeConnecter(
            string email, string motDePasse)
        {
            using var connexion =
                DatabaseConnection.GetConnection();

            connexion.Open();

            string requete = @"
                SELECT U.*, E.IdEmploye,
                       E.Matricule, E.Poste,
                       C.IdClient, C.Adresse,
                       C.DateInscription,
                       A.IdEmploye AS IdAdministrateur
                FROM Utilisateur U
                LEFT JOIN Employe E
                    ON U.IdUtilisateur = E.IdUtilisateur
                LEFT JOIN Client C
                    ON U.IdUtilisateur = C.IdUtilisateur
                LEFT JOIN Administrateur A
                    ON E.IdEmploye = A.IdEmploye
                WHERE U.Email = @Email";

            using var commande =
                new SqlCommand(requete, connexion);

            commande.Parameters.Add(
                "@Email", SqlDbType.NVarChar, 150)
                .Value = email.Trim();

            using var reader = commande.ExecuteReader();

            if (!reader.Read())
                return null;

            string hash =
                reader["MotDePasseHash"].ToString()!;

            if (!PasswordService.VerifierMotDePasse(
                motDePasse, hash))
            {
                return null;
            }

            Role role = Enum.Parse<Role>(
                reader["Role"].ToString()!);
            if (role == Role.Administrateur
                && (!AdminAccountService.IsAdminEmail(email)
                    || reader["IdEmploye"] == DBNull.Value
                    || reader["IdAdministrateur"] == DBNull.Value))
            {
                return null;
            }

            Utilisateur utilisateur;

            switch (role)
            {
                case Role.Administrateur:
                    utilisateur = new Administrateur();
                    break;

                case Role.Employe:
                    utilisateur = new Employe();
                    break;

                case Role.Client:
                    utilisateur = new Client();
                    break;

                default:
                    return null;
            }

            utilisateur.IdUtilisateur =
                Convert.ToInt32(reader["IdUtilisateur"]);

            utilisateur.Nom =
                reader["Nom"].ToString()!;

            utilisateur.Prenom =
                reader["Prenom"].ToString()!;

            utilisateur.Email =
                reader["Email"].ToString()!;

            utilisateur.Telephone =
                reader["Telephone"] == DBNull.Value
                ? null
                : reader["Telephone"].ToString();

            utilisateur.Role = role;

            if (utilisateur is Employe employe)
            {
                if (reader["IdEmploye"] == DBNull.Value)
                    return null;

                employe.IdEmploye =
                    Convert.ToInt32(reader["IdEmploye"]);

                employe.Matricule =
                    reader["Matricule"].ToString()!;

                employe.Poste =
                    reader["Poste"].ToString()!;
            }

            if (utilisateur is Client client)
            {
                if (reader["IdClient"] == DBNull.Value)
                    return null;

                client.IdClient =
                    Convert.ToInt32(reader["IdClient"]);

                client.Adresse =
                    reader["Adresse"].ToString();

                client.DateInscription =
                    Convert.ToDateTime(
                        reader["DateInscription"]);
            }

            return utilisateur;
        }
    }
}