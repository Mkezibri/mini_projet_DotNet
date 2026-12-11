using System.Windows;
using HotelReservation.Core.DTOs;
using HotelReservation.Core.Models;
using HotelReservation.Core.Enums;
using HotelReservation.Data.Services;

namespace HotelReservation.BackOffice.Views;

public partial class ClientBookingWindow : Window
{
    private readonly Client client;
    private readonly ClientRoomDto room;
    private readonly DateTime arrival;
    private readonly DateTime departure;
    private readonly ClientReservationService reservations = new();
    private readonly ClientPaymentService payments = new();

    public ClientBookingWindow(Client client, ClientRoomDto room, DateTime arrival, DateTime departure)
    {
        this.client = client; this.room = room; this.arrival = arrival; this.departure = departure;
        InitializeComponent();
        TxtChambre.Text = $"Chambre {room.Numero} - {room.Type}\nDu {arrival:dd/MM/yyyy} au {departure:dd/MM/yyyy}\nPrix : {room.PrixParNuit:0.00} € / nuit";
    }

    private async void Confirmer_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (!int.TryParse(TxtPersonnes.Text, out int people) || people <= 0) throw new ArgumentException("Le nombre de personnes est invalide.");
            Reservation reservation = await reservations.CreateAsync(client, room.IdChambre, arrival, departure, people);
            await payments.CreatePendingAsync(reservation.IdReservation, reservation.MontantTotal, ModePaiement.CarteBancaire);
            MessageBox.Show("Réservation créée. Le paiement est enregistré en attente de validation.", "Réservation", MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        }
        catch (Exception ex) { TxtMessage.Text = ex.Message; }
    }
}
