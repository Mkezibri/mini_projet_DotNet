using System.Windows;
using System.Windows.Controls;
using HotelReservation.Core.DTOs;
using HotelReservation.Data.Services;

namespace HotelReservation.BackOffice.Views;

public partial class TypesChambresWindow : Window
{
    private readonly RoomTypeManagementService service = new();
    private RoomTypeManagementDto? selected;

    public TypesChambresWindow()
    {
        InitializeComponent();
        Loaded += async (_, _) => await LoadAsync();
    }

    private async Task LoadAsync()
    {
        try
        {
            GridTypes.ItemsSource = await service.GetAllAsync();
            TxtMessage.Text = "";
        }
        catch (Exception ex) { TxtMessage.Text = ex.Message; }
    }

    private void SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        selected = GridTypes.SelectedItem as RoomTypeManagementDto;
        if (selected is null) return;
        TxtNom.Text = selected.Nom;
        TxtDescription.Text = selected.Description;
        TxtCapacite.Text = selected.Capacite.ToString();
    }

    private bool ReadForm(out string nom, out string description, out int capacite)
    {
        nom = TxtNom.Text.Trim();
        description = TxtDescription.Text.Trim();
        if (!int.TryParse(TxtCapacite.Text, out capacite))
        {
            TxtMessage.Text = "La capacité doit être numérique.";
            return false;
        }
        return true;
    }

    private async void Ajouter_Click(object sender, RoutedEventArgs e)
    {
        if (!ReadForm(out string nom, out string description, out int capacite)) return;
        try { await service.AddAsync(nom, description, capacite); ViderFormulaire(); await LoadAsync(); }
        catch (Exception ex) { TxtMessage.Text = ex.Message; }
    }

    private async void Modifier_Click(object sender, RoutedEventArgs e)
    {
        if (selected is null) { TxtMessage.Text = "Sélectionnez un type à modifier."; return; }
        if (!ReadForm(out string nom, out string description, out int capacite)) return;
        try { await service.UpdateAsync(selected.IdType, nom, description, capacite); ViderFormulaire(); await LoadAsync(); }
        catch (Exception ex) { TxtMessage.Text = ex.Message; }
    }

    private async void Supprimer_Click(object sender, RoutedEventArgs e)
    {
        if (selected is null) { TxtMessage.Text = "Sélectionnez un type à supprimer."; return; }
        if (MessageBox.Show($"Supprimer le type « {selected.Nom} » ?", "Confirmation", MessageBoxButton.YesNo, MessageBoxImage.Warning) != MessageBoxResult.Yes) return;
        try { await service.DeleteAsync(selected.IdType); ViderFormulaire(); await LoadAsync(); }
        catch (Exception ex) { TxtMessage.Text = ex.Message; }
    }

    private async void Actualiser_Click(object sender, RoutedEventArgs e) => await LoadAsync();

    private void Vider_Click(object sender, RoutedEventArgs e) => ViderFormulaire();

    private void ViderFormulaire()
    {
        selected = null;
        GridTypes.SelectedItem = null;
        TxtNom.Clear();
        TxtDescription.Clear();
        TxtCapacite.Clear();
    }
}
