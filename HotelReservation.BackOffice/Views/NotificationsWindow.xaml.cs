using System.Windows;
using System.Windows.Controls;
using HotelReservation.Core.Models;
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

    private void GridNotifications_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        TxtContenuApercu.Text = GridNotifications.SelectedItem is Notification notification
            ? notification.Contenu
            : "Sélectionnez une notification pour afficher son contenu.";
    }
    private async void Actualiser_Click(object sender, RoutedEventArgs e) { try { await LoadAsync(); } catch (Exception ex) { MessageBox.Show(ex.Message, "Notifications", MessageBoxButton.OK, MessageBoxImage.Warning); } }

    private async void Envoyer_Click(object sender, RoutedEventArgs e)
    {
        EnvoyerNotificationWindow fenetre = new() { Owner = this };
        if (fenetre.ShowDialog() == true)
        {
            try { await LoadAsync(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Notifications", MessageBoxButton.OK, MessageBoxImage.Warning); }
        }
    }
}
