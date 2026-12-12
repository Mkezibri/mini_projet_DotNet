using System;
using System.Windows;
using System.Windows.Threading;
using HotelReservation.Core.Models;
using HotelReservation.Core.Enums;
using HotelReservation.Data.Logs;
using HotelReservation.Data.Services;
using HotelReservation.BackOffice.Controllers;

namespace HotelReservation.BackOffice.Views
{
    public partial class DashboardWindow : Window
    {
        private readonly Utilisateur utilisateurConnecte;
        private readonly DashboardService dashboardService = new();
        private readonly DispatcherTimer actualisationTimer;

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

            actualisationTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMinutes(1)
            };
            actualisationTimer.Tick += async (_, _) => await ActualiserStatistiquesAsync();
            Loaded += async (_, _) => await ActualiserStatistiquesAsync();
            Closed += (_, _) => actualisationTimer.Stop();
        }

        private async Task ActualiserStatistiquesAsync()
        {
            try
            {
                var statistiques = await dashboardService.ChargerAsync();
                TxtReservations.Text = statistiques.NombreReservations.ToString();
                TxtArrivees.Text = statistiques.NombreArriveesDuJour.ToString();
                TxtDeparts.Text = statistiques.NombreDepartsDuJour.ToString();
                TxtPaiements.Text = statistiques.NombrePaiementsEnAttente.ToString();
                TxtChambres.Text = $"Chambres disponibles : {statistiques.NombreChambresDisponibles} | occupées : {statistiques.NombreChambresOccupees}";
                TxtChiffreAffaires.Text = $"Chiffre d'affaires : {statistiques.ChiffreAffaires:0.00} €";
                TxtReservationsJour.Text = $"Réservations créées aujourd'hui : {statistiques.NombreReservationsDuJour}";
                actualisationTimer.Start();
            }
            catch (Exception ex)
            {
                LogService.Error($"Erreur d'actualisation du tableau de bord : {ex.GetType().Name}");
            }
        }

        private void ConfigurerPermissions()
        {
            if (utilisateurConnecte.Role == Role.Employe)
            {
                BtnEmployes.Visibility =
                    Visibility.Collapsed;

                BtnChambres.Visibility =
                    Visibility.Collapsed;

                BtnTypesChambres.Visibility =
                    Visibility.Collapsed;

                BtnImportExport.Visibility =
                    Visibility.Collapsed;

                BtnClients.Visibility =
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

        private void Alertes_Click(object sender, RoutedEventArgs e)
        {
            new AlertesWindow() { Owner = this }.ShowDialog();
        }

        private void Notifications_Click(object sender, RoutedEventArgs e)
        {
            new NotificationsWindow() { Owner = this }.ShowDialog();
        }

        private void Reservations_Click(object sender, RoutedEventArgs e)
        {
            new ReservationsWindow(utilisateurConnecte) { Owner = this }.ShowDialog();
        }

        private void Chambres_Click(object sender, RoutedEventArgs e)
        {
            if (utilisateurConnecte.Role != Role.Administrateur)
            {
                MessageBox.Show("Accès réservé aux administrateurs.");
                return;
            }

            new ChambresWindow { Owner = this }.ShowDialog();
        }

        private void Clients_Click(object sender, RoutedEventArgs e)
        {
            if (utilisateurConnecte.Role != Role.Administrateur)
            {
                MessageBox.Show("Accès réservé aux administrateurs.");
                return;
            }

            new ClientsWindow { Owner = this }.ShowDialog();
        }

        private void TypesChambres_Click(object sender, RoutedEventArgs e)
        {
            if (utilisateurConnecte.Role != Role.Administrateur)
            {
                MessageBox.Show("Accès réservé aux administrateurs.");
                return;
            }

            new TypesChambresWindow { Owner = this }.ShowDialog();
        }

        private void Disponibilites_Click(object sender, RoutedEventArgs e)
        {
            new DisponibilitesWindow { Owner = this }.ShowDialog();
        }

        private void Paiements_Click(object sender, RoutedEventArgs e)
        {
            new PaiementsWindow { Owner = this }.ShowDialog();
        }

        private void ImportExport_Click(object sender, RoutedEventArgs e)
        {
            new ImportExportWindow { Owner = this }.ShowDialog();
        }

        private void QRCode_Click(object sender, RoutedEventArgs e)
        {
            new QRCodeWindow { Owner = this }.ShowDialog();
        }

        private void PDF_Click(object sender, RoutedEventArgs e)
        {
            new PDFVoucherWindow { Owner = this }.ShowDialog();
        }

        private void Email_Click(object sender, RoutedEventArgs e)
        {
            new EmailManagementWindow { Owner = this }.ShowDialog();
        }

        private void Parametres_Click(object sender, RoutedEventArgs e)
        {
            new SettingsWindow { Owner = this }.ShowDialog();
        }
    }
}