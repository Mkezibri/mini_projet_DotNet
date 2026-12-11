using System.Windows;
using HotelReservation.Core.Models;
using HotelReservation.Data.Services;

namespace HotelReservation.BackOffice.Views;

public partial class ReservationsWindow : Window
{
    private readonly ReservationService service;
    public ReservationsWindow(Utilisateur utilisateur)
    {
        service = new ReservationService(utilisateur);
        InitializeComponent();
        Loaded += async (_, _) => await LoadAsync();
    }

    private async Task LoadAsync() => GridReservations.ItemsSource = await Task.Run(service.GetAll);
    private async void Actualiser_Click(object sender, RoutedEventArgs e)
    {
        try { await LoadAsync(); }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Réservations", MessageBoxButton.OK, MessageBoxImage.Warning); }
    }
}
