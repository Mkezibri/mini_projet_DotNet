using System.Windows;
using System.Windows.Controls;
using HotelReservation.Core.DTOs;
using HotelReservation.Core.Models;
using HotelReservation.Data.Services;

namespace HotelReservation.BackOffice.Views;

public partial class NouvelleReservationWindow : Window
{
    private readonly Utilisateur utilisateur;
    private readonly ReservationService service;
    private readonly List<ClientManagementDto> clients = [];
    private readonly List<ClientRoomDto> chambres = [];

    public NouvelleReservationWindow(Utilisateur utilisateur)
    {
        this.utilisateur = utilisateur;
        service = new ReservationService(utilisateur);
        InitializeComponent();
        Loaded += async (_, _) => await ChargerAsync();
    }

    private async Task ChargerAsync()
    {
        try
        {
            clients.AddRange(await new ClientManagementService().GetAllAsync());
            chambres.AddRange(await new ClientRoomService().GetCatalogAsync());

            CmbClient.ItemsSource = clients.Select(c => new
            {
                IdClient = c.IdClient,
                Display = $"{c.Prenom} {c.Nom} — {c.Email}"
            }).ToList();

            CmbChambre.ItemsSource = chambres.Select(c => new
            {
                IdChambre = c.IdChambre,
                Display = $"N°{c.Numero} — {c.Type} ({c.Capacite} pers., {c.PrixParNuit:0.00} €/nuit)"
            }).ToList();
        }
        catch (Exception ex)
        {
            TxtMessage.Text = $"Erreur de chargement : {ex.Message}";
        }
    }

    private void MajApercu()
    {
        if (DtpArrivee.SelectedDate is not { } arrivee ||
            DtpDepart.SelectedDate is not { } depart)
        {
            TxtApercu.Text = "";
            return;
        }

        int nuits = (depart.Date - arrivee.Date).Days;
        TxtApercu.Text = nuits > 0
            ? $"{nuits} nuit(s) · du {arrivee:dd/MM/yyyy} au {depart:dd/MM/yyyy}"
            : "La date de départ doit être après la date d'arrivée.";
    }

    private async void Creer_Click(object sender, RoutedEventArgs e)
    {
        TxtMessage.Text = "";

        int? idClient = CmbClient.SelectedValue as int?;
        int? idChambre = CmbChambre.SelectedValue as int?;

        if (idClient is null || idChambre is null)
        {
            TxtMessage.Text = "Sélectionnez un client et une chambre.";
            return;
        }

        if (DtpArrivee.SelectedDate is not { } arrivee ||
            DtpDepart.SelectedDate is not { } depart)
        {
            TxtMessage.Text = "Sélectionnez les dates de séjour.";
            return;
        }

        if (!int.TryParse(TxtPersonnes.Text, out int personnes) || personnes <= 0)
        {
            TxtMessage.Text = "Le nombre de personnes est invalide.";
            return;
        }

        var chambre = chambres.FirstOrDefault(c => c.IdChambre == idChambre);
        if (chambre is not null && personnes > chambre.Capacite)
        {
            TxtMessage.Text = $"Cette chambre accueille au maximum {chambre.Capacite} personne(s).";
            return;
        }

        try
        {
            bool disponible = await Task.Run(() =>
                service.VerifierDisponibilite(idChambre.Value, arrivee, depart));

            if (!disponible)
            {
                TxtMessage.Text = "Cette chambre n'est pas disponible pour ces dates.";
                return;
            }

            var reservation = service.CreerReservation(new Reservation
            {
                IdClient = idClient.Value,
                IdChambre = idChambre.Value,
                DateArrivee = arrivee,
                DateDepart = depart,
                NombrePersonnes = personnes
            });

            MessageBox.Show(
                $"Réservation N°{reservation.IdReservation} créée.\nMontant total : {reservation.MontantTotal:0.00} €",
                "Réservation créée",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            DialogResult = true;
            Close();
        }
        catch (Exception ex)
        {
            TxtMessage.Text = ex.Message;
        }
    }

    private void Annuler_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
