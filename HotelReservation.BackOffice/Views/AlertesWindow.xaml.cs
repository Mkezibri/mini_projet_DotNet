using System.Windows;
using HotelReservation.Data.Services;

namespace HotelReservation.BackOffice.Views;

public partial class AlertesWindow : Window
{
    private readonly AlertService service = new();

    public AlertesWindow()
    {
        InitializeComponent();
        Loaded += async (_, _) => await LoadAsync();
    }

    private async Task LoadAsync() => GridAlertes.ItemsSource = await service.ListerAsync();

    private async void Detecter_Click(object sender, RoutedEventArgs e)
    {
        try { await service.DetecterEtCreerAsync(DateTime.Today); await LoadAsync(); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Alertes", MessageBoxButton.OK, MessageBoxImage.Warning); }
    }
}
