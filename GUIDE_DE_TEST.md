# Guide de Test Complet - Hotel Reservation

Ce guide détaille comment tester toutes les fonctionnalités du projet Hotel Reservation.

---

## PRÉREQUIS

1. **SQL Server** doit être installé et accessible avec authentification Windows
2. Lancer le **Front-Office** : `dotnet run --project HotelReservation.FrontOffice`
3. Lancer le **Back-Office** : `dotnet run --project HotelReservation.BackOffice`

---

## FRONT-OFFICE (ASP.NET Core MVC)
**URL : http://localhost:5000**

### 1. Page d'Accueil (`/`)
**Objectif :** Présenter l'hôtel aux visiteurs

**Test :**
- [ ] Ouvrir http://localhost:5000
- [ ] Vérifier la page d'accueil avec l'image d'en-tête
- [ ] Vérifier le menu de navigation (Accueil, Rechercher, Chambres & suites, Connexion/Réserver)
- [ ] Vérifier le bouton "Rechercher par dates"
- [ ] Vérifier la section "Chambres & suites" avec le catalogue des chambres
- [ ] Cliquer sur une chambre pour voir les détails

---

### 2. Page de Recherche de Chambres (`/Rooms/Search`)
**Objectif :** Rechercher des chambres disponibles par critères

**Test :**
- [ ] Cliquer sur "Rechercher" dans le menu
- [ ] Saisir les dates d'arrivée et de départ
- [ ] Saisir le nombre d'adultes et d'enfants
- [ ] Sélectionner un type de chambre (Standard, Deluxe, Suite, Familiale)
- [ ] Saisir un budget maximum (optionnel)
- [ ] Cliquer sur "Rechercher"
- [ ] Vérifier que les chambres disponibles s'affichent
- [ ] Vérifier le nombre de chambres trouvées
- [ ] Cliquer sur "Découvrir" pour voir les détails d'une chambre

---

### 3. Page de Détails de Chambre (`/Rooms/{id}`)
**Objectif :** Consulter les informations complètes d'une chambre

**Test :**
- [ ] Accéder à une page de détails depuis l'accueil ou la recherche
- [ ] Vérifier les informations : numéro, étage, type, description
- [ ] Vérifier la capacité et les équipements
- [ ] Vérifier le prix par nuit
- [ ] Saisir des dates d'arrivée et de départ
- [ ] Saisir le nombre de voyageurs
- [ ] Cliquer sur "Vérifier"
- [ ] Vérifier le message de disponibilité
- [ ] Si disponible, vérifier le nombre de nuits et le prix total
- [ ] Cliquer sur "Continuer" pour réserver

---

### 4. Page d'Inscription (`/Account/Register`)
**Objectif :** Créer un compte client

**Test :**
- [ ] Cliquer sur "Connexion" puis "Créer un compte"
- [ ] Saisir un nom (ex: Dupont)
- [ ] Saisir un prénom (ex: Jean)
- [ ] Saisir un email (ex: jean.dupont@test.com)
- [ ] Saisir un téléphone (ex: 0612345678)
- [ ] Saisir une adresse (ex: 123 Rue de Paris, 75001 Paris)
- [ ] Saisir un mot de passe (min 8 caractères, ex: Password123!)
- [ ] Confirmer le mot de passe
- [ ] Cliquer sur "Créer un compte"
- [ ] Vérifier que le compte est créé et redirigé vers la connexion

---

### 5. Page de Connexion (`/Account/Login`)
**Objectif :** Se connecter à son espace client

**Test :**
- [ ] Cliquer sur "Connexion"
- [ ] Saisir l'email du compte créé
- [ ] Saisir le mot de passe
- [ ] Cliquer sur "Se connecter"
- [ ] Vérifier la redirection vers "Mon espace"

---

### 6. Page de Réinitialisation de Mot de Passe (`/Account/ForgotPassword`)
**Objectif :** Réinitialiser un mot de passe oublié

**Test :**
- [ ] Cliquer sur "Mot de passe oublié"
- [ ] Saisir l'email du compte
- [ ] Cliquer sur "Envoyer"
- [ ] Vérifier le message de confirmation
- [ ] (Simulation) Utiliser le lien de réinitialisation
- [ ] Saisir le nouveau mot de passe
- [ ] Confirmer le mot de passe
- [ ] Cliquer sur "Réinitialiser"

---

### 7. Formulaire de Réservation (`/Booking`)
**Objectif :** Créer une réservation

**Test :**
- [ ] Être connecté en tant que client
- [ ] Depuis les détails d'une chambre, cliquer sur "Continuer"
- [ ] Vérifier les informations de la chambre
- [ ] Vérifier les dates et le nombre de personnes
- [ ] Vérifier le prix total
- [ ] Cliquer sur "Confirmer ma réservation"
- [ ] Vérifier la redirection vers la page de confirmation

---

### 8. Page de Confirmation de Réservation (`/Booking/Confirmation/{id}`)
**Objectif :** Confirmer la création d'une réservation

**Test :**
- [ ] Vérifier le message de confirmation
- [ ] Vérifier la référence de réservation (#XXX)
- [ ] Vérifier les détails : chambre, type, dates, prix total, statut
- [ ] Cliquer sur "Effectuer le paiement"
- [ ] Ou cliquer sur "Consulter mes réservations"
- [ ] Ou cliquer sur "Retour à l'accueil"

---

### 9. Page de Paiement (`/Payment/{idReservation}`)
**Objectif :** Effectuer un paiement pour une réservation

**Test :**
- [ ] Depuis la confirmation ou le dashboard, cliquer sur "Effectuer le paiement"
- [ ] Vérifier le montant à payer
- [ ] Sélectionner le mode de paiement (Espèces, Carte bancaire, Virement)
- [ ] Cliquer sur "Payer"
- [ ] Vérifier le message de confirmation
- [ ] Vérifier la redirection vers le dashboard

---

### 10. Espace Personnel - Dashboard (`/Dashboard`)
**Objectif :** Voir l'historique des réservations

**Test :**
- [ ] Être connecté en tant que client
- [ ] Cliquer sur "Mon espace"
- [ ] Vérifier les statistiques : nombre de réservations, confirmées, montant
- [ ] Vérifier la liste des réservations
- [ ] Vérifier les détails de chaque réservation : référence, chambre, dates, prix, statut
- [ ] Cliquer sur "Voir les détails" d'une réservation
- [ ] Cliquer sur "Modifier dates & voyageurs" (si autorisé)
- [ ] Cliquer sur "Annuler la réservation" (si autorisé)

---

### 11. Page de Détails de Réservation (`/Booking/Details/{id}`)
**Objectif :** Consulter tous les détails d'une réservation

**Test :**
- [ ] Depuis le dashboard, cliquer sur "Voir les détails"
- [ ] Vérifier les informations du séjour : chambre, type, dates, nuits, personnes
- [ ] Vérifier les informations financières : prix/nuit, total, payé, reste à payer
- [ ] Vérifier le statut de la réservation
- [ ] Cliquer sur "Effectuer le paiement" (si reste à payer)
- [ ] Cliquer sur "Modifier la réservation" (si autorisé)
- [ ] Cliquer sur "Annuler la réservation" (si autorisé)

---

### 12. Page de Mon Profil (`/Profile`)
**Objectif :** Gérer les informations personnelles

**Test :**
- [ ] Cliquer sur "Mon profil" depuis le dashboard
- [ ] Vérifier les informations actuelles
- [ ] Modifier le nom, prénom, email, téléphone, adresse
- [ ] Cliquer sur "Enregistrer"
- [ ] Vérifier que les modifications sont sauvegardées

---

### 13. Modification de Réservation (`/Booking/Edit/{id}`)
**Objectif :** Modifier les dates et le nombre de personnes

**Test :**
- [ ] Depuis le dashboard, cliquer sur "Modifier dates & voyageurs"
- [ ] Modifier la date d'arrivée
- [ ] Modifier la date de départ
- [ ] Modifier le nombre de personnes
- [ ] Cliquer sur "Enregistrer"
- [ ] Vérifier que la réservation est modifiée

---

### 14. Annulation de Réservation
**Objectif :** Annuler une réservation

**Test :**
- [ ] Depuis le dashboard ou les détails, cliquer sur "Annuler la réservation"
- [ ] Confirmer l'annulation
- [ ] Vérifier le message de confirmation (avec ou sans pénalité)
- [ ] Vérifier que le statut passe à "Annulée"

---

## BACK-OFFICE (WPF Desktop)

### 1. Page de Connexion (Login)
**Objectif :** Se connecter en tant qu'administrateur ou employé

**Test :**
- [ ] Lancer l'application Back-Office
- [ ] Saisir l'email admin : `admin@admin.com`
- [ ] Saisir le mot de passe : `AdminTest2026!`
- [ ] Cliquer sur "Se connecter"
- [ ] Vérifier la redirection vers le tableau de bord

---

### 2. Tableau de Bord (Dashboard)
**Objectif :** Afficher une vue générale de l'activité

**Test :**
- [ ] Vérifier le message de bienvenue
- [ ] Vérifier le rôle de l'utilisateur
- [ ] Vérifier les statistiques : Réservations, Arrivées du jour, Départs du jour, Paiements en attente
- [ ] Vérifier les informations supplémentaires : chambres disponibles/occupées, chiffre d'affaires, réservations du jour
- [ ] Attendre 1 minute et vérifier que les statistiques s'actualisent automatiquement

---

### 3. Gestion des Employés
**Objectif :** Gérer les comptes des employés

**Test :**
- [ ] Cliquer sur "Gestion des employés"
- [ ] Vérifier la liste des employés
- [ ] Ajouter un employé : saisir nom, prénom, email, téléphone, rôle
- [ ] Cliquer sur "Ajouter"
- [ ] Vérifier que l'employé apparaît dans la liste
- [ ] Modifier un employé existant
- [ ] Désactiver un compte
- [ ] Rechercher un employé par nom ou email

---

### 4. Gestion des Clients
**Objectif :** Gérer les informations des clients

**Test :**
- [ ] Cliquer sur "Gestion des clients"
- [ ] Vérifier la liste des clients
- [ ] Rechercher un client par nom ou email
- [ ] Consulter l'historique d'un client
- [ ] Consulter les réservations d'un client
- [ ] Consulter les paiements d'un client

---

### 5. Gestion des Types de Chambres
**Objectif :** Gérer les catégories de chambres

**Test :**
- [ ] Cliquer sur "Types de chambres"
- [ ] Vérifier la liste des types (Standard, Deluxe, Suite, Familiale)
- [ ] Ajouter un nouveau type : nom, description, capacité, prix, équipements
- [ ] Modifier un type existant
- [ ] Supprimer un type

---

### 6. Gestion des Chambres
**Objectif :** Gérer toutes les chambres de l'hôtel

**Test :**
- [ ] Cliquer sur "Gestion des chambres"
- [ ] Vérifier la liste des chambres avec leurs informations
- [ ] Ajouter une chambre : ID type, numéro, étage
- [ ] Sélectionner une chambre et modifier son statut (Disponible/Maintenance)
- [ ] Vérifier que le statut est mis à jour

---

### 7. Gestion des Disponibilités (NOUVEAU)
**Objectif :** Vérifier les chambres disponibles selon les dates

**Test :**
- [ ] Cliquer sur "Disponibilités"
- [ ] Saisir une date d'arrivée
- [ ] Saisir une date de départ
- [ ] Sélectionner un type de chambre (optionnel)
- [ ] Saisir le nombre de personnes
- [ ] Cliquer sur "Rechercher"
- [ ] Vérifier les chambres disponibles avec leur statut
- [ ] Sélectionner une chambre et modifier son statut
- [ ] Cliquer sur "Rafraîchir" pour mettre à jour la liste

---

### 8. Gestion des Réservations
**Objectif :** Gérer toutes les réservations

**Test :**
- [ ] Cliquer sur "Réservations"
- [ ] Vérifier la liste des réservations
- [ ] Filtrer par statut
- [ ] Filtrer par client
- [ ] Filtrer par dates
- [ ] Créer une réservation manuelle
- [ ] Confirmer une réservation
- [ ] Annuler une réservation
- [ ] Voir les détails d'une réservation

---

### 9. Gestion des Paiements
**Objectif :** Suivre les transactions financières

**Test :**
- [ ] Cliquer sur "Paiements"
- [ ] Vérifier la liste des paiements
- [ ] Ajouter un paiement pour une réservation
- [ ] Consulter l'historique des paiements
- [ ] Générer une facture

---

### 10. Alertes
**Objectif :** Informer des événements importants

**Test :**
- [ ] Cliquer sur "Alertes"
- [ ] Vérifier les alertes : arrivées du jour, départs du jour, réservations en attente, paiements en attente
- [ ] Marquer une alerte comme lue
- [ ] Consulter les détails d'une alerte

---

### 11. Notifications
**Objectif :** Gérer les notifications

**Test :**
- [ ] Cliquer sur "Notifications"
- [ ] Vérifier la liste des notifications
- [ ] Filtrer par type
- [ ] Marquer comme lue

---

### 12. Import/Export Excel/CSV
**Objectif :** Faciliter le transfert des données

**Test :**
- [ ] Cliquer sur "Import / Export"
- [ ] Exporter les clients en CSV
- [ ] Exporter les chambres en CSV
- [ ] Exporter les réservations en CSV
- [ ] Exporter les paiements en CSV
- [ ] Importer des clients depuis un fichier CSV
- [ ] Vérifier la détection des doublons
- [ ] Vérifier les erreurs d'importation

---

### 13. Génération QR Code
**Objectif :** Générer un QR Code pour une réservation

**Test :**
- [ ] Cliquer sur "QR Code"
- [ ] Saisir l'ID d'une réservation
- [ ] Cliquer sur "Générer"
- [ ] Vérifier que le QR Code s'affiche
- [ ] Cliquer sur "Sauvegarder"
- [ ] Sélectionner un emplacement et enregistrer le fichier PNG
- [ ] Vérifier que le fichier est créé

---

### 14. Génération PDF Bon de Réservation
**Objectif :** Créer un document officiel pour le client

**Test :**
- [ ] Cliquer sur "Bon PDF"
- [ ] Saisir l'ID d'une réservation
- [ ] Cliquer sur "Générer"
- [ ] Vérifier que le PDF est généré avec toutes les informations
- [ ] Télécharger le fichier PDF
- [ ] Vérifier le contenu : logo, référence, client, chambre, dates, prix, QR Code

---

### 15. Gestion des Emails
**Objectif :** Configurer et envoyer des emails

**Test :**
- [ ] Cliquer sur "Emails"
- [ ] Configurer le serveur SMTP (ex: smtp.gmail.com, port 587)
- [ ] Saisir l'email de l'hôtel
- [ ] Saisir le mot de passe SMTP
- [ ] Cliquer sur "Tester" pour envoyer un email de test
- [ ] Vérifier la réception de l'email
- [ ] Cliquer sur "Sauvegarder" pour enregistrer les paramètres

---

### 16. Gestion du Profil et Paramètres
**Objectif :** Gérer le profil et les paramètres de l'hôtel

**Test :**
- [ ] Cliquer sur "Mon profil" (si disponible)
- [ ] Modifier le nom de l'utilisateur
- [ ] Modifier le mot de passe
- [ ] Sauvegarder les modifications

---

## ADMINISTRATEUR (Web Front-Office)

### Connexion Admin
**Test :**
- [ ] Accéder à http://localhost:5000
- [ ] Cliquer sur "Connexion Admin"
- [ ] Saisir l'email : `admin@admin.com`
- [ ] Saisir le mot de passe : `AdminTest2026!`
- [ ] Cliquer sur "Se connecter"
- [ ] Vérifier la redirection vers le dashboard admin

---

### Dashboard Admin
**Test :**
- [ ] Vérifier le cercle de progression du taux d'occupation
- [ ] Vérifier la répartition des chambres par type
- [ ] Vérifier la comparaison visuelle des revenus
- [ ] Vérifier les indicateurs : valeur des séjours, paiements encaissés
- [ ] Attendre 60 secondes et vérifier l'actualisation automatique

---

### Administration des Chambres (Admin)
**Test :**
- [ ] Cliquer sur "Chambres" dans le menu admin
- [ ] Vérifier la liste des chambres
- [ ] Modifier le code, type, capacité, tarif, description, équipements
- [ ] Vérifier l'état occupé calculé d'après les réservations actives
- [ ] Sauvegarder les modifications

---

## RÉSUMÉ DES TESTS

### Front-Office (12 pages)
- [ ] Accueil
- [ ] Recherche de chambres
- [ ] Détails de chambre
- [ ] Inscription
- [ ] Connexion
- [ ] Mot de passe oublié
- [ ] Formulaire de réservation
- [ ] Confirmation de réservation
- [ ] Paiement
- [ ] Dashboard client
- [ ] Détails de réservation
- [ ] Mon profil

### Back-Office (16 pages)
- [ ] Connexion
- [ ] Tableau de bord
- [ ] Gestion des employés
- [ ] Gestion des clients
- [ ] Gestion des types de chambres
- [ ] Gestion des chambres
- [ ] Gestion des disponibilités
- [ ] Gestion des réservations
- [ ] Gestion des paiements
- [ ] Alertes
- [ ] Notifications
- [ ] Import/Export
- [ ] QR Code
- [ ] PDF
- [ ] Emails
- [ ] Profil/Paramètres

---

## NOTES IMPORTANTES

1. **Base de données :** Au premier démarrage, l'application crée automatiquement la base `HotelReservationDB` et les tables nécessaires
2. **Compte admin par défaut :** `admin@admin.com` / `AdminTest2026!` (à modifier en production)
3. **Politique d'annulation :** Sans frais plus de 48h avant l'arrivée, pénalité égale au prix de la première nuit à 48h ou moins
4. **Configuration SMTP :** Les emails nécessitent une configuration SMTP réelle pour fonctionner
5. **Tests PDF/QR Code :** Nécessitent des réservations existantes dans la base de données

---

## DÉPANNAGE

### Problème de connexion SQL
- Vérifier que SQL Server est en cours d'exécution
- Vérifier la chaîne de connexion dans `appsettings.json`

### Erreur de build
- Arrêter le serveur Front-Office avant de rebuild
- Exécuter `dotnet clean` puis `dotnet build`

### Emails non envoyés
- Vérifier la configuration SMTP
- Vérifier que le port n'est pas bloqué par le firewall
- Utiliser un compte Gmail avec "Mot de passe d'application" si 2FA activé
