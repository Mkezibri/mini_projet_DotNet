using System.Windows;

namespace HotelReservation.BackOffice.Views;

public partial class SettingsWindow : Window
{
    public SettingsWindow()
    {
        InitializeComponent();
        Loaded += SettingsWindow_Loaded;
    }

    private void SettingsWindow_Loaded(object sender, RoutedEventArgs e)
    {
        // Charger les informations actuelles
        TxtNom.Text = "Utilisateur Connecté";
        TxtEmail.Text = "user@hotel.com";
        TxtNomHotel.Text = "YowStay Hotel";
        TxtAdresseHotel.Text = "123 Rue de l'Hôtel, Paris";
        TxtTelephoneHotel.Text = "+33 1 23 45 67 89";
        TxtEmailHotel.Text = "contact@yowstay.com";
    }

    private void Enregistrer_Click(object sender, RoutedEventArgs e)
    {
        // TODO: Implémenter la sauvegarde des paramètres
        MessageBox.Show("Paramètres enregistrés avec succès !", "Succès", MessageBoxButton.OK, MessageBoxImage.Information);
        Close();
    }

    private void Fermer_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
