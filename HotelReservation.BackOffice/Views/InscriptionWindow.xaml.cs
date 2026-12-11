using System.Windows;
using HotelReservation.Core.Models;
using HotelReservation.Data.Services;

namespace HotelReservation.BackOffice.Views;

public partial class InscriptionWindow : Window
{
    private readonly ClientAccountService accountService = new();

    public InscriptionWindow()
    {
        InitializeComponent();
    }

    private async void Inscription_Click(object sender, RoutedEventArgs e)
    {
        TxtMessage.Text = "";
        if (string.IsNullOrWhiteSpace(TxtPrenom.Text) || string.IsNullOrWhiteSpace(TxtNom.Text) || string.IsNullOrWhiteSpace(TxtEmail.Text) || string.IsNullOrWhiteSpace(TxtMotDePasse.Password))
        {
            TxtMessage.Text = "Veuillez remplir tous les champs obligatoires.";
            return;
        }
        if (TxtMotDePasse.Password != TxtConfirmation.Password)
        {
            TxtMessage.Text = "Les mots de passe ne correspondent pas.";
            return;
        }

        BtnInscription.IsEnabled = false;
        try
        {
            await accountService.RegisterAsync(new Client
            {
                Prenom = TxtPrenom.Text.Trim(),
                Nom = TxtNom.Text.Trim(),
                Email = TxtEmail.Text.Trim(),
                Telephone = string.IsNullOrWhiteSpace(TxtTelephone.Text) ? null : TxtTelephone.Text.Trim(),
                Adresse = string.IsNullOrWhiteSpace(TxtAdresse.Text) ? null : TxtAdresse.Text.Trim()
            }, TxtMotDePasse.Password);

            MessageBox.Show("Compte client créé avec succès. Vous pouvez maintenant vous connecter.", "Inscription", MessageBoxButton.OK, MessageBoxImage.Information);
            Close();
        }
        catch (Exception ex)
        {
            TxtMessage.Text = ex.Message;
        }
        finally
        {
            BtnInscription.IsEnabled = true;
        }
    }
}
