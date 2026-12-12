using System.Windows;
using System.Windows.Controls;
using HotelReservation.Core.Models;
using HotelReservation.Data.Services;

namespace HotelReservation.BackOffice.Views;

public partial class AlertesWindow : Window
{
    private readonly AlertService service = new();
    private IReadOnlyList<Alerte> alertes = [];

    public AlertesWindow()
    {
        InitializeComponent();
        Loaded += async (_, _) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        alertes = await service.ListerAsync();
        GridAlertes.ItemsSource = alertes;
    }

    private async void Detecter_Click(object sender, RoutedEventArgs e)
    {
        try { await service.DetecterEtCreerAsync(DateTime.Today); await LoadAsync(); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Alertes", MessageBoxButton.OK, MessageBoxImage.Warning); }
    }

    private async void Actualiser_Click(object sender, RoutedEventArgs e)
    {
        try { await LoadAsync(); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Alertes", MessageBoxButton.OK, MessageBoxImage.Warning); }
    }

    private async void MarquerLues_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (GridAlertes.SelectedItem is Alerte selectionnee)
            {
                await service.MarquerLueAsync(selectionnee.IdAlerte);
            }
            else
            {
                await service.MarquerToutesLuesAsync();
            }
            await LoadAsync();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Alertes", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
    }
}
