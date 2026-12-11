using System.Windows;
using HotelReservation.Core.Models;
using HotelReservation.Data.Services;

namespace HotelReservation.BackOffice.Views;

public partial class ClientReservationsWindow : Window
{
    private readonly Client client;
    private readonly ClientReservationService service = new();
    private Reservation? selected;

    public ClientReservationsWindow(Client client)
    {
        this.client = client;
        InitializeComponent();
        Loaded += async (_, _) => await LoadAsync();
    }

    private async Task LoadAsync() => GridReservations.ItemsSource = await service.GetByClientAsync(client);
    private void SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e) { selected = GridReservations.SelectedItem as Reservation; BtnModifier.IsEnabled = selected is not null && selected.DateArrivee.Date > DateTime.Today; }
    private async void Modifier_Click(object sender, RoutedEventArgs e)
    {
        if (selected is null) return;
        ClientEditReservationWindow window = new(client, selected) { Owner = this };
        window.ShowDialog();
        await LoadAsync();
    }
}
