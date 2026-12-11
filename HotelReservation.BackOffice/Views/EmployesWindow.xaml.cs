using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Windows;
using System.Windows.Controls;
using HotelReservation.Core.Models;
using HotelReservation.Data.Repositories;
using Microsoft.Data.SqlClient;

namespace HotelReservation.BackOffice.Views
{
    public partial class EmployesWindow : Window
    {
        private readonly EmployeRepository repository;

        private List<Employe> employes =
            new List<Employe>();

        private Employe? employeSelectionne;

        private int pageActuelle = 1;
        private int nombrePages = 1;

        private const int TaillePage = 10;

        private bool interfacePrete = false;

        public EmployesWindow(Utilisateur utilisateur)
        {
            repository = new EmployeRepository(utilisateur);

            InitializeComponent();

            interfacePrete = true;

            ChargerEmployes();
        }

        // Charger les employés depuis SQL Server
        private void ChargerEmployes()
        {
            try
            {
                employes = repository.GetAll();

                pageActuelle = 1;

                AfficherPage();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Recherche, filtrage, tri et pagination
        private void AfficherPage()
        {
            if (!interfacePrete)
                return;

            string recherche =
                TxtRecherche.Text.Trim();

            IEnumerable<Employe> resultat = employes;

            if (!string.IsNullOrWhiteSpace(recherche))
            {
                resultat = resultat.Where(e =>
                    e.Nom.Contains(recherche,
                        StringComparison.OrdinalIgnoreCase)

                    || e.Prenom.Contains(recherche,
                        StringComparison.OrdinalIgnoreCase)

                    || e.Email.Contains(recherche,
                        StringComparison.OrdinalIgnoreCase)

                    || e.Matricule.Contains(recherche,
                        StringComparison.OrdinalIgnoreCase));
            }

            // Filtrage par poste
            if (CmbFiltre.SelectedIndex > 0)
            {
                string poste =
                    (CmbFiltre.SelectedItem as ComboBoxItem)?
                    .Content.ToString() ?? "";

                resultat = resultat.Where(e =>
                    e.Poste.Equals(poste,
                        StringComparison.OrdinalIgnoreCase));
            }

            // Tri
            switch (CmbTri.SelectedIndex)
            {
                case 1:
                    resultat = resultat
                        .OrderByDescending(e => e.Nom);
                    break;

                case 2:
                    resultat = resultat
                        .OrderBy(e => e.Matricule);
                    break;

                default:
                    resultat = resultat
                        .OrderBy(e => e.Nom);
                    break;
            }

            List<Employe> liste = resultat.ToList();

            nombrePages = Math.Max(1,
                (int)Math.Ceiling(
                    liste.Count / (double)TaillePage));

            if (pageActuelle > nombrePages)
                pageActuelle = nombrePages;

            ViderFormulaire();

            GridEmployes.ItemsSource = liste
                .Skip((pageActuelle - 1) * TaillePage)
                .Take(TaillePage)
                .ToList();

            TxtPage.Text =
                $"Page {pageActuelle} / {nombrePages}";
        }

        // Vérifier les champs du formulaire
        private bool ValiderFormulaire(bool ajout)
        {
            if (string.IsNullOrWhiteSpace(TxtNom.Text)
                || string.IsNullOrWhiteSpace(TxtPrenom.Text)
                || string.IsNullOrWhiteSpace(TxtEmail.Text)
                || string.IsNullOrWhiteSpace(TxtMatricule.Text)
                || string.IsNullOrWhiteSpace(CmbPoste.Text))
            {
                MessageBox.Show(
                    "Veuillez remplir les champs obligatoires.");

                return false;
            }

            if (!MailAddress.TryCreate(
                TxtEmail.Text.Trim(), out _))
            {
                MessageBox.Show("Adresse email invalide.");

                return false;
            }

            if (ajout &&
                (TxtMotDePasse.Password.Length < 12 ||
                 System.Text.Encoding.UTF8.GetByteCount(
                     TxtMotDePasse.Password) > 72))
            {
                MessageBox.Show(
                    "Le mot de passe doit contenir au moins " +
                    "12 caractères et au maximum 72 octets.");

                return false;
            }

            return true;
        }

        private Employe LireFormulaire()
        {
            return new Employe
            {
                IdEmploye =
                    employeSelectionne?.IdEmploye ?? 0,

                IdUtilisateur =
                    employeSelectionne?.IdUtilisateur ?? 0,

                Nom = TxtNom.Text.Trim(),

                Prenom = TxtPrenom.Text.Trim(),

                Email = TxtEmail.Text.Trim(),

                Telephone = TxtTelephone.Text.Trim(),

                Matricule = TxtMatricule.Text.Trim(),

                Poste = CmbPoste.Text.Trim()
            };
        }

        // AJOUTER
        private void Ajouter_Click(
            object sender, RoutedEventArgs e)
        {
            if (!ValiderFormulaire(true))
                return;

            try
            {
                Employe employe = LireFormulaire();

                repository.Ajouter(
                    employe,
                    TxtMotDePasse.Password);

                MessageBox.Show(
                    "Employé ajouté avec succès.");

                ViderFormulaire();

                ChargerEmployes();
            }
            catch (SqlException ex)
                when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show(
                    "Cet email ou ce matricule existe déjà.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // MODIFIER
        private void Modifier_Click(
            object sender, RoutedEventArgs e)
        {
            if (employeSelectionne == null)
            {
                MessageBox.Show(
                    "Sélectionnez un employé.");

                return;
            }

            if (!ValiderFormulaire(false))
                return;

            try
            {
                Employe employe = LireFormulaire();

                repository.Modifier(employe);

                MessageBox.Show(
                    "Employé modifié avec succès.");

                ViderFormulaire();

                ChargerEmployes();
            }
            catch (SqlException ex)
                when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show(
                    "Cet email ou ce matricule existe déjà.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // SUPPRIMER
        private void Supprimer_Click(
            object sender, RoutedEventArgs e)
        {
            if (employeSelectionne == null)
            {
                MessageBox.Show(
                    "Sélectionnez un employé.");

                return;
            }

            MessageBoxResult confirmation = MessageBox.Show(
                "Voulez-vous supprimer cet employé ?",
                "Confirmation",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (confirmation != MessageBoxResult.Yes)
                return;

            try
            {
                repository.Supprimer(
                    employeSelectionne.IdEmploye);

                MessageBox.Show(
                    "Employé supprimé avec succès.");

                ViderFormulaire();

                ChargerEmployes();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Sélectionner un employé dans le tableau
        private void GridEmployes_SelectionChanged(
            object sender, SelectionChangedEventArgs e)
        {
            if (GridEmployes.SelectedItem is Employe employe)
            {
                employeSelectionne = employe;

                TxtNom.Text = employe.Nom;
                TxtPrenom.Text = employe.Prenom;
                TxtEmail.Text = employe.Email;
                TxtTelephone.Text = employe.Telephone ?? "";
                TxtMatricule.Text = employe.Matricule;
                CmbPoste.Text = employe.Poste;

                TxtMotDePasse.Clear();
            }
            else
            {
                employeSelectionne = null;
            }
        }

        private void ViderFormulaire()
        {
            employeSelectionne = null;

            GridEmployes.SelectedItem = null;

            TxtNom.Clear();
            TxtPrenom.Clear();
            TxtEmail.Clear();
            TxtTelephone.Clear();
            TxtMatricule.Clear();
            TxtMotDePasse.Clear();

            CmbPoste.SelectedIndex = -1;
            CmbPoste.Text = "";
        }

        private void Vider_Click(
            object sender, RoutedEventArgs e)
        {
            ViderFormulaire();
        }

        private void Recherche_TextChanged(
            object sender, TextChangedEventArgs e)
        {
            pageActuelle = 1;

            AfficherPage();
        }

        private void Filtre_Changed(
            object sender, SelectionChangedEventArgs e)
        {
            pageActuelle = 1;

            AfficherPage();
        }

        private void Precedent_Click(
            object sender, RoutedEventArgs e)
        {
            if (pageActuelle > 1)
            {
                pageActuelle--;

                AfficherPage();
            }
        }

        private void Suivant_Click(
            object sender, RoutedEventArgs e)
        {
            if (pageActuelle < nombrePages)
            {
                pageActuelle++;

                AfficherPage();
            }
        }

        private void Actualiser_Click(
            object sender, RoutedEventArgs e)
        {
            ChargerEmployes();
        }
    }
}