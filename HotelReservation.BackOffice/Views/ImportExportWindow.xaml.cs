using System.Windows;
using Microsoft.Win32;
using HotelReservation.Core.Models;
using HotelReservation.Core.DTOs;
using HotelReservation.Data.Services;

namespace HotelReservation.BackOffice.Views;

public partial class ImportExportWindow : Window
{
    private readonly ImportExportService service;
    private readonly ClientManagementService clientService;
    private readonly RoomManagementService roomService;

    public ImportExportWindow()
    {
        service = new ImportExportService();
        clientService = new ClientManagementService();
        roomService = new RoomManagementService();
        InitializeComponent();
    }

    private async void ExportClientsExcel_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            TxtStatus.Text = "Exportation des clients en cours...";
            var clientDtos = await Task.Run(() => clientService.GetAllAsync());
            var clients = clientDtos.Select(d => new Client
            {
                IdClient = d.IdClient,
                Nom = d.Nom,
                Prenom = d.Prenom,
                Email = d.Email,
                Telephone = d.Telephone,
                Adresse = d.Adresse,
                DateInscription = d.DateInscription
            }).ToList();
            string filePath = await service.ExportClientsToExcelAsync(clients);
            TxtStatus.Text = $"Export terminé : {filePath}";
            MessageBox.Show($"Export terminé avec succès.\nFichier : {filePath}", "Export", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            TxtStatus.Text = $"Erreur : {ex.Message}";
            MessageBox.Show(ex.Message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void ExportClientsCsv_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            TxtStatus.Text = "Exportation des clients en cours...";
            var clientDtos = await Task.Run(() => clientService.GetAllAsync());
            var clients = clientDtos.Select(d => new Client
            {
                IdClient = d.IdClient,
                Nom = d.Nom,
                Prenom = d.Prenom,
                Email = d.Email,
                Telephone = d.Telephone,
                Adresse = d.Adresse,
                DateInscription = d.DateInscription
            }).ToList();
            string filePath = await service.ExportToCsvAsync(clients, "Clients");
            TxtStatus.Text = $"Export terminé : {filePath}";
            MessageBox.Show($"Export terminé avec succès.\nFichier : {filePath}", "Export", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            TxtStatus.Text = $"Erreur : {ex.Message}";
            MessageBox.Show(ex.Message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void ExportChambresExcel_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            TxtStatus.Text = "Exportation des chambres en cours...";
            var chambreDtos = await Task.Run(() => roomService.GetAllAsync());
            var chambres = chambreDtos.Select(d => new Chambre
            {
                IdChambre = d.IdChambre,
                IdType = 0, // ClientRoomDto n'a pas IdType
                Numero = d.Numero,
                Etage = d.Etage,
                Statut = Core.Enums.StatutChambre.Disponible // Statut est string dans DTO
            }).ToList();
            string filePath = await service.ExportChambresToExcelAsync(chambres);
            TxtStatus.Text = $"Export terminé : {filePath}";
            MessageBox.Show($"Export terminé avec succès.\nFichier : {filePath}", "Export", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            TxtStatus.Text = $"Erreur : {ex.Message}";
            MessageBox.Show(ex.Message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void ExportChambresCsv_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            TxtStatus.Text = "Exportation des chambres en cours...";
            var chambreDtos = await Task.Run(() => roomService.GetAllAsync());
            var chambres = chambreDtos.Select(d => new Chambre
            {
                IdChambre = d.IdChambre,
                IdType = 0,
                Numero = d.Numero,
                Etage = d.Etage,
                Statut = Core.Enums.StatutChambre.Disponible
            }).ToList();
            string filePath = await service.ExportToCsvAsync(chambres, "Chambres");
            TxtStatus.Text = $"Export terminé : {filePath}";
            MessageBox.Show($"Export terminé avec succès.\nFichier : {filePath}", "Export", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            TxtStatus.Text = $"Erreur : {ex.Message}";
            MessageBox.Show(ex.Message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void ExportReservationsExcel_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            TxtStatus.Text = "Exportation des réservations en cours...";
            // Utiliser ReservationService pour obtenir les réservations
            // Pour l'instant, nous allons créer une liste vide comme placeholder
            var reservations = new List<Reservation>();
            string filePath = await service.ExportReservationsToExcelAsync(reservations);
            TxtStatus.Text = $"Export terminé : {filePath}";
            MessageBox.Show($"Export terminé avec succès.\nFichier : {filePath}", "Export", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            TxtStatus.Text = $"Erreur : {ex.Message}";
            MessageBox.Show(ex.Message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void ExportReservationsCsv_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            TxtStatus.Text = "Exportation des réservations en cours...";
            var reservations = new List<Reservation>();
            string filePath = await service.ExportToCsvAsync(reservations, "Reservations");
            TxtStatus.Text = $"Export terminé : {filePath}";
            MessageBox.Show($"Export terminé avec succès.\nFichier : {filePath}", "Export", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            TxtStatus.Text = $"Erreur : {ex.Message}";
            MessageBox.Show(ex.Message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private async void ImportClientsCsv_Click(object sender, RoutedEventArgs e)
    {
        var openFileDialog = new OpenFileDialog
        {
            Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*",
            Title = "Sélectionner un fichier CSV"
        };

        if (openFileDialog.ShowDialog() == true)
        {
            try
            {
                TxtStatus.Text = "Importation des clients en cours...";
                var clients = await service.ImportClientsFromCsvAsync(openFileDialog.FileName);
                TxtStatus.Text = $"{clients.Count} clients importés.";
                MessageBox.Show($"{clients.Count} clients importés avec succès.", "Import", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                TxtStatus.Text = $"Erreur : {ex.Message}";
                MessageBox.Show(ex.Message, "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void ImportChambresCsv_Click(object sender, RoutedEventArgs e)
    {
        MessageBox.Show("Import de chambres à implémenter.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void OpenExports_Click(object sender, RoutedEventArgs e)
    {
        service.OpenExportDirectory();
    }

    private void Fermer_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
