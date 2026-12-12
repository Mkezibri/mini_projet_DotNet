using System.Windows;
using HotelReservation.Core.Enums;
using HotelReservation.Core.Models;
using HotelReservation.Data.Services;

namespace HotelReservation.BackOffice.Views;

public partial class EnvoyerNotificationWindow : Window
{
    private readonly NotificationService service = new();

    public EnvoyerNotificationWindow()
    {
        InitializeComponent();
    }

    private async void Envoyer_Click(object sender, RoutedEventArgs e)
    {
        TxtMessage.Text = "";

        string destinataire = TxtDestinataire.Text.Trim();
        string sujet = TxtSujet.Text.Trim();
        string contenu = TxtContenu.Text.Trim();

        if (string.IsNullOrWhiteSpace(destinataire) ||
            string.IsNullOrWhiteSpace(sujet) ||
            string.IsNullOrWhiteSpace(contenu))
        {
            TxtMessage.Text = "Remplissez le destinataire, le sujet et le contenu.";
            return;
        }

        int idReservation = 0;
        if (!string.IsNullOrWhiteSpace(TxtIdReservation.Text) &&
            !int.TryParse(TxtIdReservation.Text.Trim(), out idReservation))
        {
            TxtMessage.Text = "L'ID de réservation est invalide.";
            return;
        }

        try
        {
            await service.CreerAsync(new Notification
            {
                IdReservation = idReservation,
                Destinataire = destinataire,
                Sujet = sujet,
                Contenu = contenu,
                DateEnvoi = DateTime.Now,
                Statut = StatutNotification.Envoyee
            });

            MessageBox.Show("Notification enregistrée avec succès.", "Notification",
                MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
            Close();
        }
        catch (Exception ex)
        {
            TxtMessage.Text = ex.Message;
        }
    }

    private void Annuler_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
