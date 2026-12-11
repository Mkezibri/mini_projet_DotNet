using System;
using System.Windows;
using HotelReservation.Core.Models;
using HotelReservation.Core.Enums;
using HotelReservation.Data.Logs;
using HotelReservation.BackOffice.Controllers;

namespace HotelReservation.BackOffice.Views
{
    public partial class DashboardWindow : Window
    {
        private readonly Utilisateur utilisateurConnecte;

        public DashboardWindow(Utilisateur utilisateur)
        {
            if (utilisateur.Role != Role.Administrateur &&
                utilisateur.Role != Role.Employe)
            {
                throw new UnauthorizedAccessException(
                    "Accès non autorisé.");
            }

            InitializeComponent();

            utilisateurConnecte = utilisateur;

            TxtBienvenue.Text =
                $"Bienvenue {utilisateur.Prenom} {utilisateur.Nom}";

            TxtRole.Text =
                $"Rôle : {utilisateur.Role}";

            ConfigurerPermissions();
        }

        private void ConfigurerPermissions()
        {
            if (utilisateurConnecte.Role == Role.Employe)
            {
                BtnEmployes.Visibility =
                    Visibility.Collapsed;

                BtnChambres.Visibility =
                    Visibility.Collapsed;

                BtnImportExport.Visibility =
                    Visibility.Collapsed;
            }
        }

        private void Employes_Click(
            object sender, RoutedEventArgs e)
        {
            if (utilisateurConnecte.Role !=
                Role.Administrateur)
            {
                MessageBox.Show("Accès non autorisé.");

                return;
            }

            EmployesWindow fenetre =
                EmployesController.Ouvrir(utilisateurConnecte);

            fenetre.Owner = this;

            fenetre.ShowDialog();
        }

        private void Deconnexion_Click(
            object sender, RoutedEventArgs e)
        {
            LogService.Info(
                $"Déconnexion : " +
                $"Utilisateur ID={utilisateurConnecte.IdUtilisateur}, " +
                $"Rôle={utilisateurConnecte.Role}");

            MainWindow login = LoginController.Ouvrir();

            login.Show();

            Close();
        }
    }
}