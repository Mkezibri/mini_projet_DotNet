using System.Windows;
using HotelReservation.Core.Models;
using HotelReservation.Core.DTOs;
using HotelReservation.Data.Services;

namespace HotelReservation.BackOffice.Views;

public partial class ClientRoomsWindow : Window
{
    private readonly Client client;
    private readonly ClientRoomService service = new();
    private ClientRoomDto? selected;

    public ClientRoomsWindow(Client client)
    {
        this.client = client;
        InitializeComponent();
        DateArrivee.SelectedDate = DateTime.Today;
        DateDepart.SelectedDate = DateTime.Today.AddDays(1);
    }

    private async void Rechercher_Click(object sender, RoutedEventArgs e)
    {
        TxtMessage.Text = "";
        try
        {
            GridChambres.ItemsSource = await service.SearchAvailableAsync(DateArrivee.SelectedDate ?? DateTime.Today, DateDepart.SelectedDate ?? DateTime.Today.AddDays(1));
        }
        catch (Exception ex) { TxtMessage.Text = ex.Message; }
    }

    private void Chambre_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        selected = GridChambres.SelectedItem as ClientRoomDto;
        BtnReserver.IsEnabled = selected is not null;
    }

    private void Reserver_Click(object sender, RoutedEventArgs e)
    {
        if (selected is null) return;
        new ClientBookingWindow(client, selected, DateArrivee.SelectedDate!.Value, DateDepart.SelectedDate!.Value) { Owner = this }.ShowDialog();
    }
}
