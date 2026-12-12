using System.Windows;
using System.Windows.Controls;
using HotelReservation.Core.Enums;
using HotelReservation.Core.Models;
using HotelReservation.Data.Services;

namespace HotelReservation.BackOffice.Views;

public partial class ReservationsWindow : Window
{
    private readonly Utilisateur utilisateur;
    private readonly ReservationService service;
    private List<Reservation> allReservations = [];

    public ReservationsWindow(Utilisateur utilisateur)
    {
        this.utilisateur = utilisateur;
        service = new ReservationService(utilisateur);
        InitializeComponent();
        Loaded += async (_, _) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        try
        {
            allReservations = await Task.Run(service.GetAll);
            GridReservations.ItemsSource = allReservations;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Réservations", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private async void Actualiser_Click(object sender, RoutedEventArgs e)
    {
        try { await LoadAsync(); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Réservations", MessageBoxButton.OK, MessageBoxImage.Warning); }
    }

    private async void Ajouter_Click(object sender, RoutedEventArgs e)
    {
        NouvelleReservationWindow fenetre = new(utilisateur) { Owner = this };
        if (fenetre.ShowDialog() == true)
            await LoadAsync();
    }

    private async void Modifier_Click(object sender, RoutedEventArgs e)
    {
        if (GridReservations.SelectedItem is not Reservation selected)
        {
            MessageBox.Show("Sélectionnez une réservation à modifier.", "Modification", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        ModifierReservationWindow fenetre = new(utilisateur, selected) { Owner = this };
        if (fenetre.ShowDialog() == true)
            await LoadAsync();
    }

    private async void Confirmer_Click(object sender, RoutedEventArgs e)
    {
        if (GridReservations.SelectedItem is not Reservation selected)
        {
            MessageBox.Show("Sélectionnez une réservation à confirmer.", "Confirmation", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var reponse = MessageBox.Show(
            $"Confirmer la réservation N°{selected.IdReservation} ?",
            "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (reponse != MessageBoxResult.Yes)
            return;

        try
        {
            await Task.Run(() => service.ModifierStatut(selected.IdReservation, StatutReservation.Confirmee));
            await LoadAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Confirmation", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private async void Annuler_Click(object sender, RoutedEventArgs e)
    {
        if (GridReservations.SelectedItem is not Reservation selected)
        {
            MessageBox.Show("Sélectionnez une réservation à annuler.", "Annulation", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var reponse = MessageBox.Show(
            $"Annuler la réservation N°{selected.IdReservation} ?",
            "Annulation", MessageBoxButton.YesNo, MessageBoxImage.Warning);
        if (reponse != MessageBoxResult.Yes)
            return;

        try
        {
            await Task.Run(() => service.ModifierStatut(selected.IdReservation, StatutReservation.Annulee));
            await LoadAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Annulation", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private void Details_Click(object sender, RoutedEventArgs e)
    {
        if (GridReservations.SelectedItem is not Reservation selected)
        {
            MessageBox.Show("Sélectionnez une réservation pour voir les détails.", "Détails", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        new ReservationDetailsWindow(selected) { Owner = this }.ShowDialog();
    }

    private void Filtrer_Click(object sender, RoutedEventArgs e)
    {
        var statutFilter = CmbStatut.SelectedItem is ComboBoxItem item ? item.Tag?.ToString() : "";
        var recherche = TxtRecherche.Text.Trim().ToLower();
        var dateArrivee = DtpDateArrivee.SelectedDate;

        var filtered = allReservations;

        if (!string.IsNullOrEmpty(statutFilter))
        {
            filtered = filtered.Where(r => r.Statut.ToString() == statutFilter).ToList();
        }

        if (!string.IsNullOrEmpty(recherche))
        {
            filtered = filtered.Where(r =>
                r.IdReservation.ToString().Contains(recherche) ||
                (r.IdClient.ToString().Contains(recherche))
            ).ToList();
        }

        if (dateArrivee.HasValue)
        {
            filtered = filtered.Where(r => r.DateArrivee.Date == dateArrivee.Value.Date).ToList();
        }

        GridReservations.ItemsSource = filtered;
    }
}
