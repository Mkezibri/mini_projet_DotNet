using System.Windows;
using System.Windows.Controls;
using HotelReservation.Core.DTOs;
using HotelReservation.Core.Enums;
using HotelReservation.Data.Services;

namespace HotelReservation.BackOffice.Views;

public partial class DisponibilitesWindow : Window
{
    private readonly ClientRoomService roomService = new();
    private readonly RoomManagementService managementService = new();
    private ClientRoomDto? selected;

    public DisponibilitesWindow()
    {
        InitializeComponent();
        DpArrivee.SelectedDate = DateTime.Today;
        DpDepart.SelectedDate = DateTime.Today.AddDays(1);
        CmbType.SelectedIndex = 0;
        TxtPersonnes.Text = "1";
        Loaded += async (_, _) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        try
        {
            GridDisponibilites.ItemsSource = await roomService.GetCatalogAsync();
            UpdateDisponibiliteColumn();
        }
        catch (Exception ex) { TxtMessage.Text = ex.Message; }
    }

    private void UpdateDisponibiliteColumn()
    {
        if (GridDisponibilites.ItemsSource is not System.Collections.Generic.List<ClientRoomDto> rooms) return;

        foreach (var room in rooms)
        {
            room.Disponibilite = room.Statut;
        }
    }

    private void SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        selected = GridDisponibilites.SelectedItem as ClientRoomDto;
        BtnStatut.IsEnabled = selected is not null;
    }

    private async void Rechercher_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (DpArrivee.SelectedDate is null || DpDepart.SelectedDate is null)
            {
                TxtMessage.Text = "Veuillez sélectionner les dates d'arrivée et de départ.";
                return;
            }

            DateTime arrival = DpArrivee.SelectedDate.Value;
            DateTime departure = DpDepart.SelectedDate.Value;

            if (arrival < DateTime.Today)
            {
                TxtMessage.Text = "La date d'arrivée doit être aujourd'hui ou ultérieure.";
                return;
            }

            if (departure <= arrival)
            {
                TxtMessage.Text = "La date de départ doit être postérieure à la date d'arrivée.";
                return;
            }

            int people = 1;
            if (!string.IsNullOrWhiteSpace(TxtPersonnes.Text) && !int.TryParse(TxtPersonnes.Text, out people) || people <= 0)
            {
                TxtMessage.Text = "Le nombre de personnes doit être un nombre positif.";
                return;
            }

            string? type = null;
            if (CmbType.SelectedItem is ComboBoxItem item && item.Content.ToString() != "Tous")
            {
                type = item.Content.ToString();
            }

            var availableRooms = await roomService.SearchAvailableAsync(arrival, departure, people);

            if (!string.IsNullOrWhiteSpace(type))
            {
                availableRooms = availableRooms.Where(r => r.Type.Equals(type, StringComparison.OrdinalIgnoreCase)).ToList();
            }

            GridDisponibilites.ItemsSource = availableRooms;
            TxtMessage.Text = $"{availableRooms.Count} chambre(s) disponible(s).";
        }
        catch (Exception ex) { TxtMessage.Text = ex.Message; }
    }

    private async void ModifierStatut_Click(object sender, RoutedEventArgs e)
    {
        if (selected is null || CmbStatut.SelectedItem is not ComboBoxItem item) return;
        try
        {
            await managementService.UpdateStatusAsync(selected.IdChambre, Enum.Parse<StatutChambre>(item.Content.ToString()!));
            await LoadAsync();
            TxtMessage.Text = "Statut modifié avec succès.";
        }
        catch (Exception ex) { TxtMessage.Text = ex.Message; }
    }

    private async void Rafraichir_Click(object sender, RoutedEventArgs e)
    {
        await LoadAsync();
        TxtMessage.Text = "Liste rafraîchie.";
    }
}
