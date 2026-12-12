using System.Windows;
using System.Windows.Controls;
using HotelReservation.Core.Enums;

namespace HotelReservation.BackOffice.Views;

public partial class ModifyStatutDialog : Window
{
    public StatutPaiement Statut { get; private set; }

    public ModifyStatutDialog(StatutPaiement currentStatut)
    {
        InitializeComponent();

        // Sélectionner le statut actuel
        foreach (ComboBoxItem item in CmbStatut.Items)
        {
            if (item.Tag?.ToString() == currentStatut.ToString())
            {
                CmbStatut.SelectedItem = item;
                break;
            }
        }
    }

    private void Valider_Click(object sender, RoutedEventArgs e)
    {
        if (CmbStatut.SelectedItem is ComboBoxItem item)
        {
            Statut = Enum.Parse<StatutPaiement>(item.Tag?.ToString() ?? "EnAttente");
            DialogResult = true;
            Close();
        }
    }

    private void Annuler_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
