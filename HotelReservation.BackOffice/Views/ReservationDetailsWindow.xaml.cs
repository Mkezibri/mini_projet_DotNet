using System.Windows;
using HotelReservation.Core.Models;
using HotelReservation.Data.Services;

namespace HotelReservation.BackOffice.Views;

public partial class ReservationDetailsWindow : Window
{
    public ReservationDetailsWindow(Reservation reservation)
    {
        InitializeComponent();
        ChargerDetails(reservation);
    }

    private async void ChargerDetails(Reservation reservation)
    {
        TxtTitre.Text = $"Réservation N°{reservation.IdReservation}";
        TxtClient.Text = $"Client ID {reservation.IdClient}";
        TxtChambre.Text = string.IsNullOrEmpty(reservation.NumeroChambre)
            ? $"Chambre ID {reservation.IdChambre}"
            : $"N° {reservation.NumeroChambre}";
        TxtTypeChambre.Text = string.IsNullOrEmpty(reservation.TypeChambre)
            ? "-"
            : reservation.TypeChambre;
        TxtArrivee.Text = reservation.DateArrivee.ToString("dd/MM/yyyy");
        TxtDepart.Text = reservation.DateDepart.ToString("dd/MM/yyyy");
        TxtPersonnes.Text = reservation.NombrePersonnes.ToString();
        TxtNuits.Text = (reservation.DateDepart.Date - reservation.DateArrivee.Date).Days.ToString();
        TxtPrixNuit.Text = $"{reservation.PrixParNuit:0.00} €";
        TxtMontant.Text = $"{reservation.MontantTotal:0.00} €";
        TxtStatut.Text = reservation.Statut.ToString();
        TxtDateReservation.Text = reservation.DateReservation.ToString("dd/MM/yyyy HH:mm");
        TxtPenalite.Text = $"{reservation.MontantPenalite:0.00} €";

        try
        {
            var clients = await new ClientManagementService().GetAllAsync();
            var client = clients.FirstOrDefault(c => c.IdClient == reservation.IdClient);
            if (client is not null)
            {
                TxtClient.Text = $"{client.Prenom} {client.Nom} — {client.Email}";
                TxtSousTitre.Text = $"Client : {client.Prenom} {client.Nom}";
            }
        }
        catch
        {
            // Les informations client restent sur l'ID si la récupération échoue
        }
    }

    private void Fermer_Click(object sender, RoutedEventArgs e) => Close();
}
