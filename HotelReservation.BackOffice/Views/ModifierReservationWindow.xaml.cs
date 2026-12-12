using System.Windows;
using HotelReservation.Core.Models;
using HotelReservation.Data.Services;

namespace HotelReservation.BackOffice.Views;

public partial class ModifierReservationWindow : Window
{
    private readonly int idReservation;
    private readonly ReservationService service;

    public ModifierReservationWindow(Utilisateur utilisateur, Reservation reservation)
    {
        idReservation = reservation.IdReservation;
        service = new ReservationService(utilisateur);
        InitializeComponent();
        TxtTitre.Text = $"Modifier la réservation N°{reservation.IdReservation}";
        DtpArrivee.SelectedDate = reservation.DateArrivee;
        DtpDepart.SelectedDate = reservation.DateDepart;
        TxtPersonnes.Text = reservation.NombrePersonnes.ToString();
        DtpArrivee.SelectedDateChanged += (_, _) => MajApercu();
        DtpDepart.SelectedDateChanged += (_, _) => MajApercu();
        MajApercu();
    }

    private void MajApercu()
    {
        if (DtpArrivee.SelectedDate is { } arrivee && DtpDepart.SelectedDate is { } depart)
        {
            int nuits = (depart.Date - arrivee.Date).Days;
            TxtPersonnes.ToolTip = nuits > 0 ? $"{nuits} nuit(s)" : "Dates invalides";
        }
    }

    private void Enregistrer_Click(object sender, RoutedEventArgs e)
    {
        TxtMessage.Text = "";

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

        try
        {
            service.ModifierReservation(idReservation, arrivee, depart, personnes);
            MessageBox.Show("Réservation modifiée avec succès.", "Modification",
                MessageBoxButton.OK, MessageBoxImage.Information);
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
