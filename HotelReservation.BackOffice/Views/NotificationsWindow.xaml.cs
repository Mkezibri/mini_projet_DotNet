using System.Windows;
using HotelReservation.Data.Services;

namespace HotelReservation.BackOffice.Views;

public partial class NotificationsWindow : Window
{
    private readonly NotificationService service = new();

    public NotificationsWindow()
    {
        InitializeComponent();
        Loaded += async (_, _) => await LoadAsync();
    }

    private async Task LoadAsync() => GridNotifications.ItemsSource = await service.ListerAsync();
    private async void Actualiser_Click(object sender, RoutedEventArgs e) { try { await LoadAsync(); } catch (Exception ex) { MessageBox.Show(ex.Message, "Notifications", MessageBoxButton.OK, MessageBoxImage.Warning); } }
}
