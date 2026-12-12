using System.Windows;
using HotelReservation.Data.Services;

namespace HotelReservation.BackOffice.Views;

public partial class EmailManagementWindow : Window
{
    public EmailManagementWindow()
    {
        InitializeComponent();
        LoadSettings();
    }

    private void LoadSettings()
    {
        SmtpOptions options = EmailSettingsStore.Load();
        TxtSmtpServer.Text = string.IsNullOrWhiteSpace(options.Host) ? "smtp.gmail.com" : options.Host;
        TxtSmtpPort.Text = options.Port > 0 ? options.Port.ToString() : "587";
        TxtHotelEmail.Text = string.IsNullOrWhiteSpace(options.From) ? "" : options.From;
        TxtSmtpPassword.Password = options.Password;
    }

    private SmtpOptions GetOptions()
    {
        return new SmtpOptions
        {
            Host = TxtSmtpServer.Text.Trim(),
            Port = int.TryParse(TxtSmtpPort.Text.Trim(), out int port) ? port : 587,
            From = TxtHotelEmail.Text.Trim(),
            User = TxtHotelEmail.Text.Trim(),
            Password = TxtSmtpPassword.Password,
            UseSsl = true
        };
    }

    private async void Tester_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            TxtStatus.Text = "Test d'envoi en cours...";

            var testService = new EmailService(GetOptions());
            await testService.EnvoyerAsync(TxtHotelEmail.Text.Trim(), "Test Email", "Ceci est un email de test de l'application Hotel Reservation.");

            TxtStatus.Text = "Email de test envoyé avec succès.";
            MessageBox.Show("Email de test envoyé avec succès.", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            TxtStatus.Text = $"Erreur : {ex.Message}";
            MessageBox.Show($"Erreur lors du test : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Sauvegarder_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            EmailSettingsStore.Save(GetOptions());
            TxtStatus.Text = "Paramètres sauvegardés.";
            MessageBox.Show("Paramètres sauvegardés avec succès.", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            TxtStatus.Text = $"Erreur : {ex.Message}";
            MessageBox.Show($"Erreur lors de la sauvegarde : {ex.Message}", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void Fermer_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
