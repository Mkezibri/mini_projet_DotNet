using System.Windows;
using System.Windows.Controls;
using HotelReservation.Core.Enums;
using HotelReservation.Data.Services;

namespace HotelReservation.BackOffice.Views;

public partial class PaiementsWindow : Window
{
    private readonly PaiementService service;
    private List<Core.Models.Paiement> allPaiements = [];

    public PaiementsWindow()
    {
        service = new PaiementService();
        InitializeComponent();
        Loaded += PaiementsWindow_Loaded;
    }

    private async void PaiementsWindow_Loaded(object sender, RoutedEventArgs e)
    {
        await LoadAsync();
    }

    private async Task LoadAsync()
    {
        try
        {
            allPaiements = await Task.Run(() => service.GetAllAsync());
            GridPaiements.ItemsSource = allPaiements;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Paiements", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }

    private async void Actualiser_Click(object sender, RoutedEventArgs e)
    {
        await LoadAsync();
    }

    private async void Ajouter_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new AddPaiementDialog();
        if (dialog.ShowDialog() == true)
        {
            var paiement = new Core.Models.Paiement
            {
                IdReservation = dialog.IdReservation,
                DatePaiement = dialog.DatePaiement,
                Montant = dialog.Montant,
                ModePaiement = dialog.ModePaiement,
                Statut = dialog.Statut
            };
            try
            {
                await Task.Run(() => service.AddAsync(paiement));
                await LoadAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private async void ModifierStatut_Click(object sender, RoutedEventArgs e)
    {
        if (GridPaiements.SelectedItem is not Core.Models.Paiement selected)
        {
            MessageBox.Show("Sélectionnez un paiement.", "Paiements", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var dialog = new ModifyStatutDialog(selected.Statut);
        if (dialog.ShowDialog() == true)
        {
            try
            {
                await Task.Run(() => service.UpdateStatusAsync(selected.IdPaiement, dialog.Statut));
                await LoadAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private async void Supprimer_Click(object sender, RoutedEventArgs e)
    {
        if (GridPaiements.SelectedItem is not Core.Models.Paiement selected)
        {
            MessageBox.Show("Sélectionnez un paiement.", "Paiements", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var result = MessageBox.Show($"Supprimer le paiement N°{selected.IdPaiement} ?", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (result == MessageBoxResult.Yes)
        {
            try
            {
                await Task.Run(() => service.DeleteAsync(selected.IdPaiement));
                await LoadAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void Facture_Click(object sender, RoutedEventArgs e)
    {
        if (GridPaiements.SelectedItem is not Core.Models.Paiement selected)
        {
            MessageBox.Show("Sélectionnez un paiement.", "Paiements", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        MessageBox.Show("Génération de facture à implémenter avec PDFService.", "Facture", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void Filtrer_Click(object sender, RoutedEventArgs e)
    {
        var statutFilter = FilterStatut.SelectedItem is ComboBoxItem item ? item.Tag?.ToString() : "";
        var reservationFilter = FilterReservation.Text.Trim();

        var filtered = allPaiements;
        if (!string.IsNullOrEmpty(statutFilter))
        {
            filtered = filtered.Where(p => p.Statut.ToString() == statutFilter).ToList();
        }
        if (!string.IsNullOrEmpty(reservationFilter) && int.TryParse(reservationFilter, out int resId))
        {
            filtered = filtered.Where(p => p.IdReservation == resId).ToList();
        }

        GridPaiements.ItemsSource = filtered;
    }
}
