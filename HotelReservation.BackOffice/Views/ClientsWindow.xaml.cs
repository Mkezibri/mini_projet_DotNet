using System.Windows;
using System.Windows.Controls;
using HotelReservation.Core.DTOs;
using HotelReservation.Data.Services;

namespace HotelReservation.BackOffice.Views;

public partial class ClientsWindow : Window
{
    private readonly ClientManagementService service = new();
    private List<ClientManagementDto> clients = new();
    private ClientManagementDto? selected;

    public ClientsWindow()
    {
        InitializeComponent();
        Loaded += async (_, _) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        try
        {
            clients = (await service.GetAllAsync()).ToList();
            AfficherClients();
            TxtMessage.Text = "";
        }
        catch (Exception ex)
        {
            TxtMessage.Text = ex.Message;
        }
    }

    private void AfficherClients()
    {
        string recherche = TxtRecherche.Text.Trim();
        GridClients.ItemsSource = clients.Where(client =>
            string.IsNullOrWhiteSpace(recherche)
            || client.Nom.Contains(recherche, StringComparison.OrdinalIgnoreCase)
            || client.Prenom.Contains(recherche, StringComparison.OrdinalIgnoreCase)
            || client.Email.Contains(recherche, StringComparison.OrdinalIgnoreCase)
            || client.Telephone.Contains(recherche, StringComparison.OrdinalIgnoreCase)
            || client.Adresse.Contains(recherche, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    private void Recherche_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (IsInitialized) AfficherClients();
    }

    private async void Actualiser_Click(object sender, RoutedEventArgs e)
    {
        await LoadAsync();
    }

    private void SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        selected = GridClients.SelectedItem as ClientManagementDto;
        BtnSupprimer.IsEnabled = selected is not null;
    }

    private async void Supprimer_Click(object sender, RoutedEventArgs e)
    {
        if (selected is null) return;
        MessageBoxResult confirmation = MessageBox.Show(
            $"Supprimer le client {selected.Prenom} {selected.Nom} ?",
            "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (confirmation != MessageBoxResult.Yes) return;

        try
        {
            await service.DeleteAsync(selected.IdClient);
            selected = null;
            await LoadAsync();
        }
        catch (Exception ex)
        {
            TxtMessage.Text = ex.Message;
        }
    }
}
