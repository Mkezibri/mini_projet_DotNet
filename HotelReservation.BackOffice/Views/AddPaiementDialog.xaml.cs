using System.Windows;
using System.Windows.Controls;
using HotelReservation.Core.Enums;

namespace HotelReservation.BackOffice.Views;

public partial class AddPaiementDialog : Window
{
    public int IdReservation { get; private set; }
    public DateTime DatePaiement { get; private set; }
    public decimal Montant { get; private set; }
    public ModePaiement ModePaiement { get; private set; }
    public StatutPaiement Statut { get; private set; }

    public AddPaiementDialog()
    {
        InitializeComponent();
        DtpDatePaiement.SelectedDate = DateTime.Now;
        CmbModePaiement.SelectedIndex = 0;
        CmbStatut.SelectedIndex = 0;
    }

    private void Valider_Click(object sender, RoutedEventArgs e)
    {
        if (!int.TryParse(TxtIdReservation.Text, out int idReservation) || idReservation <= 0)
        {
            MessageBox.Show("Référence de réservation invalide.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        if (!decimal.TryParse(TxtMontant.Text, out decimal montant) || montant <= 0)
        {
            MessageBox.Show("Montant invalide.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        if (DtpDatePaiement.SelectedDate is null)
        {
            MessageBox.Show("Sélectionnez une date.", "Erreur", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        IdReservation = idReservation;
        DatePaiement = DtpDatePaiement.SelectedDate.Value;
        Montant = montant;
        ModePaiement = Enum.Parse<ModePaiement>(((ComboBoxItem)CmbModePaiement.SelectedItem).Tag?.ToString() ?? "Espece");
        Statut = Enum.Parse<StatutPaiement>(((ComboBoxItem)CmbStatut.SelectedItem).Tag?.ToString() ?? "EnAttente");

        DialogResult = true;
        Close();
    }

    private void Annuler_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
