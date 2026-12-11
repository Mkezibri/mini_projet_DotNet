using System.Windows;
using HotelReservation.Core.DTOs;
using HotelReservation.Core.Enums;
using HotelReservation.Data.Services;

namespace HotelReservation.BackOffice.Views;

public partial class ChambresWindow : Window
{
    private readonly RoomManagementService service = new();
    private ClientRoomDto? selected;

    public ChambresWindow()
    {
        InitializeComponent();
        Loaded += async (_, _) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        try { GridChambres.ItemsSource = await service.GetAllAsync(); }
        catch (Exception ex) { TxtMessage.Text = ex.Message; }
    }

    private void SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        selected = GridChambres.SelectedItem as ClientRoomDto;
        BtnStatut.IsEnabled = selected is not null;
    }

    private async void Ajouter_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            if (!int.TryParse(TxtIdType.Text, out int type) || !int.TryParse(TxtEtage.Text, out int floor)) throw new ArgumentException("Id type et étage doivent être numériques.");
            await service.AddAsync(type, TxtNumero.Text, floor);
            TxtNumero.Clear(); TxtIdType.Clear(); TxtEtage.Clear();
            await LoadAsync();
        }
        catch (Exception ex) { TxtMessage.Text = ex.Message; }
    }

    private async void ModifierStatut_Click(object sender, RoutedEventArgs e)
    {
        if (selected is null || CmbStatut.SelectedItem is not System.Windows.Controls.ComboBoxItem item) return;
        try { await service.UpdateStatusAsync(selected.IdChambre, Enum.Parse<StatutChambre>(item.Content.ToString()!)); await LoadAsync(); }
        catch (Exception ex) { TxtMessage.Text = ex.Message; }
    }
}
