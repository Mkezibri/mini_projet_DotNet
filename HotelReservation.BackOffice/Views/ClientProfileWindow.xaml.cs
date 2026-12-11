using System.Windows;
using HotelReservation.Core.Models;
using HotelReservation.Data.Services;

namespace HotelReservation.BackOffice.Views;

public partial class ClientProfileWindow : Window
{
    private readonly Client client;
    private readonly ClientAccountService service = new();

    public ClientProfileWindow(Client client)
    {
        this.client = client;
        InitializeComponent();
        TxtPrenom.Text = client.Prenom; TxtNom.Text = client.Nom; TxtEmail.Text = client.Email; TxtTelephone.Text = client.Telephone; TxtAdresse.Text = client.Adresse;
    }

    private async void Enregistrer_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            client.Prenom = TxtPrenom.Text.Trim(); client.Nom = TxtNom.Text.Trim(); client.Email = TxtEmail.Text.Trim(); client.Telephone = TxtTelephone.Text.Trim(); client.Adresse = TxtAdresse.Text.Trim();
            await service.UpdateAsync(client);
            MessageBox.Show("Profil enregistré.", "Profil", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex) { TxtMessage.Text = ex.Message; }
    }
}
