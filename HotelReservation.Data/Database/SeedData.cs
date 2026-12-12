using Microsoft.Data.SqlClient;
using HotelReservation.Data.Services;
using System.Data;

namespace HotelReservation.Data.Database
{
    public static class SeedData
    {
        public static void Initialiser()
        {
            InitialiserAdministrateurs();

            AjouterUtilisateur(
                "Amine", "Karim",
                "employe@hotel.test",
                "EmployeTest2026!",
                "Employe",
                "EMP001",
                "Receptionniste");

            AjouterUtilisateur(
                "Sara", "Ali",
                "client@hotel.test",
                "ClientTest2026!",
                "Client",
                "", "");

            AjouterUtilisateur(
                "Nadia", "Test",
                "client2@hotel.test",
                "ClientTest2026#2",
                "Client",
                "", "");
        }

        public static void InitialiserAdministrateurs()
        {
            AjouterUtilisateur(
                "Admin", "Hotel",
                "admin@admin.com",
                "AdminTest2026!",
                "Administrateur",
                "ADM001",
                "Directeur");

            AjouterUtilisateur(
                "Admin", "Secondaire",
                "admin2@admin.com",
                "AdminTest2026#2",
                "Administrateur",
                "ADM002",
                "Superviseur");
        }

        private static void AjouterUtilisateur(
            string nom,
            string prenom,
            string email,
            string motDePasse,
            string role,
            string matricule,
            string poste)
        {
            using var connexion =
                DatabaseConnection.GetConnection();

            connexion.Open();

            using var transaction =
                connexion.BeginTransaction(
                    IsolationLevel.Serializable);

            try
            {
                string verification = @"
                    SELECT COUNT(*)
                    FROM Utilisateur U
                    LEFT JOIN Employe E
                        ON E.IdUtilisateur = U.IdUtilisateur
                    WHERE U.Email = @Email
                       OR (@Role <> 'Client'
                           AND E.Matricule = @Matricule)";

                using var cmdVerification =
                    new SqlCommand(
                        verification,
                        connexion,
                        transaction);

                cmdVerification.Parameters.AddWithValue(
                    "@Email", email);

                cmdVerification.Parameters.AddWithValue(
                    "@Role", role);

                cmdVerification.Parameters.AddWithValue(
                    "@Matricule", matricule);

                int existe = Convert.ToInt32(
                    cmdVerification.ExecuteScalar());

                if (existe > 0)
                {
                    transaction.Commit();
                    return;
                }

                string requete = @"
                    INSERT INTO Utilisateur
                    (Nom, Prenom, Email,
                     MotDePasseHash, Role)
                    OUTPUT INSERTED.IdUtilisateur
                    VALUES
                    (@Nom, @Prenom, @Email,
                     @Hash, @Role)";

                using var commande =
                    new SqlCommand(
                        requete,
                        connexion,
                        transaction);

                commande.Parameters.AddWithValue(
                    "@Nom", nom);

                commande.Parameters.AddWithValue(
                    "@Prenom", prenom);

                commande.Parameters.AddWithValue(
                    "@Email", email);

                commande.Parameters.AddWithValue(
                    "@Hash",
                    PasswordService.HacherMotDePasse(
                        motDePasse));

                commande.Parameters.AddWithValue(
                    "@Role", role);

                int idUtilisateur = Convert.ToInt32(
                    commande.ExecuteScalar());

                if (role == "Client")
                {
                    string sql = @"
                        INSERT INTO Client
                        (IdUtilisateur, Adresse)
                        VALUES (@Id, @Adresse)";

                    using var cmd =
                        new SqlCommand(
                            sql, connexion, transaction);

                    cmd.Parameters.AddWithValue(
                        "@Id", idUtilisateur);

                    cmd.Parameters.AddWithValue(
                        "@Adresse", "Casablanca");

                    cmd.ExecuteNonQuery();
                }
                else
                {
                    string sql = @"
                        INSERT INTO Employe
                        (IdUtilisateur, Matricule, Poste)
                        OUTPUT INSERTED.IdEmploye
                        VALUES (@Id, @Matricule, @Poste)";

                    using var cmd =
                        new SqlCommand(
                            sql, connexion, transaction);

                    cmd.Parameters.AddWithValue(
                        "@Id", idUtilisateur);

                    cmd.Parameters.AddWithValue(
                        "@Matricule", matricule);

                    cmd.Parameters.AddWithValue(
                        "@Poste", poste);

                    int idEmploye = Convert.ToInt32(
                        cmd.ExecuteScalar());

                    if (role == "Administrateur")
                    {
                        string sqlAdmin = @"
                            INSERT INTO Administrateur
                            (IdEmploye)
                            VALUES (@IdEmploye)";

                        using var cmdAdmin =
                            new SqlCommand(
                                sqlAdmin,
                                connexion,
                                transaction);

                        cmdAdmin.Parameters.AddWithValue(
                            "@IdEmploye", idEmploye);

                        cmdAdmin.ExecuteNonQuery();
                    }
                }

                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
    }
}