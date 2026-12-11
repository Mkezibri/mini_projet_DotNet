using System.Windows;
using HotelReservation.Core.Models;
using HotelReservation.Data.Services;

namespace HotelReservation.BackOffice.Views;

public partial class ClientEditReservationWindow : Window
{
    private readonly Client client;
    private readonly Reservation reservation;
    private readonly ClientReservationService service = new();

    public ClientEditReservationWindow(Client client, Reservation reservation)
    {
        this.client = client; this.reservation = reservation;
        InitializeComponent();
        DateArrivee.SelectedDate = reservation.DateArrivee;
        DateDepart.SelectedDate = reservation.DateDepart;
    }

    private async void Enregistrer_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (DateArrivee.SelectedDate is null || DateDepart.SelectedDate is null)
                throw new ArgumentException("Veuillez sélectionner les deux dates.");
            await service.ModifyAsync(client, reservation.IdReservation, DateArrivee.SelectedDate.Value, DateDepart.SelectedDate.Value);
            MessageBox.Show("Réservation modifiée.", "Réservation", MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        }
        catch (Exception ex) { TxtMessage.Text = ex.Message; }
    }
}
