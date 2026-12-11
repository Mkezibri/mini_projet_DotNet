using System.Windows;
using HotelReservation.BackOffice.Controllers;
using HotelReservation.Core.Models;
using HotelReservation.Data.Logs;

namespace HotelReservation.BackOffice.Views;

public partial class ClientDashboardWindow : Window
{
    private readonly Client client;

    public ClientDashboardWindow(Client client)
    {
        this.client = client;
        InitializeComponent();
        TxtBienvenue.Text = $"Bienvenue {client.Prenom} {client.Nom}";
    }

    private void Chambres_Click(object sender, RoutedEventArgs e) => new ClientRoomsWindow(client) { Owner = this }.ShowDialog();
    private void Reservations_Click(object sender, RoutedEventArgs e) => new ClientReservationsWindow(client) { Owner = this }.ShowDialog();
    private void Profil_Click(object sender, RoutedEventArgs e) => new ClientProfileWindow(client) { Owner = this }.ShowDialog();
    private void Notifications_Click(object sender, RoutedEventArgs e) => MessageBox.Show("Les notifications sont enregistrées dans la base et seront affichées dans cette section.", "Notifications", MessageBoxButton.OK, MessageBoxImage.Information);
    private void Deconnexion_Click(object sender, RoutedEventArgs e)
    {
        LogService.Info($"Déconnexion client : ID={client.IdClient}");
        new MainWindow().Show();
        Close();
    }
}
