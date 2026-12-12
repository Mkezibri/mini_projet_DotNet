using System.Windows;
using System.Windows.Media.Imaging;
using HotelReservation.Data.Services;

namespace HotelReservation.BackOffice.Views;

public partial class QRCodeWindow : Window
{
    private readonly QRCodeService qrCodeService;
    private byte[]? currentQRCode;

    public QRCodeWindow()
    {
        qrCodeService = new QRCodeService();
        InitializeComponent();
    }

    private async void Generer_Click(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(TxtIdReservation.Text, out int idReservation) || idReservation <= 0)
        {
            MessageBox.Show("ID de réservation invalide.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        try
        {
            currentQRCode = await qrCodeService.GenererPngAsync(idReservation);
            if (currentQRCode != null)
            {
                var bitmap = new BitmapImage();
                using (var stream = new System.IO.MemoryStream(currentQRCode))
                {
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.StreamSource = stream;
                    bitmap.EndInit();
                }
                ImgQRCode.Source = bitmap;
            }
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors de la génération : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Sauvegarder_Click(object sender, RoutedEventArgs e)
    {
        if (currentQRCode == null)
        {
            MessageBox.Show("Générez d'abord un QR Code.", "Information", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var saveFileDialog = new Microsoft.Win32.SaveFileDialog
        {
            Filter = "PNG Files (*.png)|*.png|All Files (*.*)|*.*",
            FileName = $"QRCode_{TxtIdReservation.Text}.png"
        };

        if (saveFileDialog.ShowDialog() == true)
        {
            try
            {
                System.IO.File.WriteAllBytes(saveFileDialog.FileName, currentQRCode);
                MessageBox.Show("QR Code sauvegardé avec succès.", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erreur lors de la sauvegarde : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }

    private void Fermer_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
