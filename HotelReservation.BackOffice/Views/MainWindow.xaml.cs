using System;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using HotelReservation.Core.Enums;
using HotelReservation.Data.Services;
using HotelReservation.Data.Logs;
using HotelReservation.BackOffice.Controllers;
using HotelReservation.Core.Models;

namespace HotelReservation.BackOffice.Views
{
    public partial class MainWindow : Window
    {
        private readonly AuthService authService =
            new AuthService();

        public MainWindow()
        {
            InitializeComponent();
        }

        private async void Connexion_Click(
            object sender, RoutedEventArgs e)
        {
            string email = TxtEmail.Text.Trim();
            string motDePasse = GetMotDePasse();

            TxtMessage.Text = "";

            // Vérification des champs
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(motDePasse))
            {
                TxtMessage.Foreground = Brushes.Red;

                TxtMessage.Text =
                    "Veuillez remplir tous les champs.";

                return;
            }

            BtnConnexion.IsEnabled = false;

            try
            {
                // Vérification des identifiants
                var utilisateur = await Task.Run(() =>
                    authService.SeConnecter(
                        email, motDePasse));

                if (utilisateur == null)
                {
                    LogService.Warning("Tentative de connexion échouée.");
                    TxtMessage.Foreground = Brushes.Red;

                    TxtMessage.Text =
                        "Email ou mot de passe incorrect.";

                    return;
                }
                LogService.Info(
                    $"Authentification réussie : " +
                    $"Utilisateur ID={utilisateur.IdUtilisateur}, " +
                    $"Rôle={utilisateur.Role}");
                // Identification du rôle
                switch (utilisateur.Role)
                {
                    case Role.Administrateur:

                        DashboardWindow dashboardAdmin =
                            DashboardController.Ouvrir(utilisateur);

                        dashboardAdmin.Show();
                        Close();

                        break;

                    case Role.Employe:

                        DashboardWindow dashboardEmploye =
                            DashboardController.Ouvrir(utilisateur);

                        dashboardEmploye.Show();
                        Close();

                        break;

                    case Role.Client:
                        Client client = (Client)utilisateur;
                        ClientDashboardWindow clientDashboard = ClientController.Ouvrir(client);
                        clientDashboard.Show();
                        Close();
                        break;
                }
            }
            catch (Exception ex)
            {
                LogService.Error(
                    "Erreur d'authentification : " +
                    ex.GetType().Name);

                TxtMessage.Foreground = Brushes.Red;

                TxtMessage.Text =
                    "Une erreur est survenue lors de la connexion.";
            }
            finally
            {
                BtnConnexion.IsEnabled = true;
                TxtMotDePasse.Clear();
                TxtMotDePasseVisible.Clear();
            }
        }

        private string GetMotDePasse()
        {
            return TxtMotDePasse.Visibility == Visibility.Visible
                ? TxtMotDePasse.Password
                : TxtMotDePasseVisible.Text;
        }

        private void TogglePassword_Click(object sender, RoutedEventArgs e)
        {
            if (TxtMotDePasse.Visibility == Visibility.Visible)
            {
                TxtMotDePasseVisible.Text = TxtMotDePasse.Password;
                TxtMotDePasse.Visibility = Visibility.Collapsed;
                TxtMotDePasseVisible.Visibility = Visibility.Visible;
                TxtMotDePasseVisible.Focus();
                EyeSlash.Visibility = Visibility.Visible;
            }
            else
            {
                TxtMotDePasse.Password = TxtMotDePasseVisible.Text;
                TxtMotDePasseVisible.Visibility = Visibility.Collapsed;
                TxtMotDePasse.Visibility = Visibility.Visible;
                TxtMotDePasse.Focus();
                EyeSlash.Visibility = Visibility.Collapsed;
            }
        }

        private void TxtMotDePasseVisible_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (TxtMotDePasseVisible.Visibility == Visibility.Visible)
                TxtMotDePasse.Password = TxtMotDePasseVisible.Text;
        }
    }
}