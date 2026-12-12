using System.Windows;
using HotelReservation.Core.Models;
using HotelReservation.Data.Services;

namespace HotelReservation.BackOffice.Views;

public partial class PDFVoucherWindow : Window
{
    private readonly ClientReservationService reservationService = new();
    private readonly ClientManagementService clientService = new();
    private readonly ClientRoomService roomService = new();
    private readonly QRCodeService qrCodeService = new();
    private readonly PDFService pdfService = new();
    private readonly GeneratedFileService fileService = new();

    public PDFVoucherWindow()
    {
        InitializeComponent();
    }

    private async void Generer_Click(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(TxtIdReservation.Text.Trim(), out int idReservation) || idReservation <= 0)
        {
            MessageBox.Show("ID de réservation invalide.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        try
        {
            TxtStatus.Text = "Récupération des données de la réservation...";

            Reservation? reservation = await reservationService.GetByIdAsync(idReservation);
            if (reservation is null)
            {
                TxtStatus.Text = "Réservation introuvable.";
                MessageBox.Show("Réservation introuvable.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            TxtStatus.Text = "Récupération des informations client et chambre...";

            var clients = await clientService.GetAllAsync();
            var clientDto = clients.FirstOrDefault(c => c.IdClient == reservation.IdClient);
            if (clientDto is null)
            {
                TxtStatus.Text = "Client introuvable.";
                MessageBox.Show("Client associé à cette réservation introuvable.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var client = new Client
            {
                IdClient = clientDto.IdClient,
                Nom = clientDto.Nom,
                Prenom = clientDto.Prenom,
                Email = clientDto.Email
            };

            var roomDto = await roomService.GetByIdAsync(reservation.IdChambre);
            if (roomDto is null)
            {
                TxtStatus.Text = "Chambre introuvable.";
                MessageBox.Show("Chambre associée à cette réservation introuvable.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var chambre = new Chambre
            {
                IdChambre = roomDto.IdChambre,
                Numero = roomDto.Numero
            };

            TxtStatus.Text = "Génération du QR Code...";
            byte[] qrCode = await qrCodeService.GenererPngAsync(idReservation);

            TxtStatus.Text = "Génération du PDF...";
            byte[] pdf = await pdfService.GenererBonAsync(reservation, client, chambre, qrCode);

            var saveDialog = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "Fichiers PDF (*.pdf)|*.pdf",
                FileName = $"Bon_Reservation_{idReservation}.pdf"
            };

            if (saveDialog.ShowDialog() != true)
            {
                TxtStatus.Text = "Génération annulée.";
                return;
            }

            await System.IO.File.WriteAllBytesAsync(saveDialog.FileName, pdf);
            string dossier = await fileService.EnregistrerAsync($"Bon_Reservation_{idReservation}.pdf", pdf);

            TxtStatus.Text = $"PDF généré : {saveDialog.FileName}";
            MessageBox.Show(
                $"Le bon de réservation a été généré avec succès.\n\nEmplacement : {saveDialog.FileName}",
                "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            TxtStatus.Text = $"Erreur : {ex.Message}";
            MessageBox.Show($"Erreur lors de la génération : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Fermer_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
