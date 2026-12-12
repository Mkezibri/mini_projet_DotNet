# Intégration Design Back-Office - Front-Office

## Résumé des modifications

Le Back-Office (WPF Desktop) a été mis à jour avec un design harmonisé avec le Front-Office (Web), et une liaison a été créée entre les deux applications.

---

## 1. Design Harmonisé - Back-Office

### Fichiers de styles créés/modifiés

#### ✅ Styles/AppStyles.xaml (NOUVEAU)
- Dictionnaire de ressources XAML contenant tous les styles réutilisables
- Palette de couleurs unifiée (Gold, Cream, Ink, Muted, etc.)
- Styles de boutons (Gold, Outline Gold, Outline Dark, Danger)
- Styles de contrôles (TextBox, PasswordBox, DataGrid)
- Styles de conteneurs (CardBorder, GroupBox)

#### ✅ App.xaml (MODIFIÉ)
- Intégration du dictionnaire de ressources AppStyles.xaml

### Fenêtres mises à jour avec le nouveau design

#### ✅ MainWindow.xaml (Page de connexion)
- Fond crème `#f5f2ed`
- Carte blanche avec coins arrondis
- Logo "HOTEL" / "RESERVATION" style or/noir
- Boutons avec style or/outline or

#### ✅ DashboardWindow.xaml (Tableau de bord)
- Fond crème `#f5f2ed`
- Sidebar noir `#292521` (plus élégant)
- Boutons menu avec hover or
- Cartes statistiques blanches avec bordures fines
- Bouton déconnexion rouge danger

#### ✅ DisponibilitesWindow.xaml (Gestion des disponibilités)
- Design cohérent avec dashboard
- DataGrid avec lignes alternées cream/blanc
- Boutons style or/outline or

#### ✅ ChambresWindow.xaml (Gestion des chambres)
- Fond crème
- GroupBox avec bordure fine
- DataGrid stylisé
- Boutons or

#### ✅ ClientsWindow.xaml (Gestion des clients)
- Fond crème
- Zone de recherche stylisée
- DataGrid stylisé
- Bouton suppression rouge danger

#### ✅ EmployesWindow.xaml (Gestion des employés)
- Layout deux colonnes
- Formulaire à gauche, liste à droite
- Boutons avec styles variés (Gold, Outline, Danger)
- DataGrid stylisé
- Pagination

#### ✅ TypesChambresWindow.xaml (Gestion des types)
- Layout deux colonnes
- Cartes blanches avec coins arrondis
- Boutons stylisés
- DataGrid stylisé

---

## 2. Liaison Front-Office ↔ Back-Office Desktop

### Contrôleur créé

#### ✅ DesktopController.cs (NOUVEAU)
- Emplacement : `HotelReservation.FrontOffice/Controllers/DesktopController.cs`
- Fonction : Lancer l'application Back-Office desktop depuis le web
- Action : `/Desktop/Launch`
- Sécurité : Réservé aux administrateurs `[Authorize(Roles = "Administrateur")]`

**Fonctionnalité :**
- Recherche automatique de l'exécutable Back-Office
- Chemins de recherche multiples (Debug, Release, solution root)
- Lancement via Process.Start()
- Messages de succès/erreur via TempData

### Vue modifiée

#### ✅ Admin/Dashboard.cshtml (MODIFIÉ)
- Ajout du bouton "Ouvrir Back-Office Desktop"
- Affichage des messages de succès/erreur
- Style CSS ajouté pour les boutons d'action

---

## 3. Palette de couleurs unifiée

| Couleur | Hex | Utilisation |
|---------|-----|------------|
| Gold | `#b89363` | Boutons principaux, accents, hover |
| Gold Dark | `#947346` | Hover sur boutons or |
| Ink | `#292521` | Texte principal, titres |
| Muted | `#77716a` | Texte secondaire, descriptions |
| Cream | `#f5f2ed` | Fond de page, cartes alternées |
| Paper | `#ffffff` | Cartes, contenu |
| Line | `#e8e2d9` | Bordures, séparateurs |
| Danger | `#b56a5a` | Erreurs, boutons de suppression |
| Success | `#6d9472` | Messages de succès |
| Sidebar | `#1E293B` / `#292521` | Menu latéral |

---

## 4. Comment utiliser l'intégration

### Lancer le Back-Office depuis le Front-Office

1. Connectez-vous en tant qu'administrateur sur le Front-Office :
   - URL : http://localhost:5000
   - Email : `admin@admin.com`
   - Mot de passe : `AdminTest2026!`

2. Accédez au dashboard admin via le bouton "Connexion Admin"

3. Cliquez sur le bouton **"Ouvrir Back-Office Desktop"**

4. L'application desktop Back-Office se lance automatiquement

### Fonctionnement

- Le contrôleur DesktopController recherche l'exécutable dans :
  - `../HotelReservation.BackOffice/bin/Debug/net10.0-windows/HotelReservation.BackOffice.exe`
  - `../HotelReservation.BackOffice/bin/Release/net10.0-windows/HotelReservation.BackOffice.exe`
  - Chemin absolu depuis la solution

- Si trouvé, l'application est lancée avec `Process.Start()`
- Si non trouvé, un message d'erreur s'affiche

---

## 5. Fenêtres restantes à mettre à jour

Les fenêtres suivantes peuvent être mises à jour avec le nouveau design pour une cohérence totale :

- [ ] ReservationsWindow.xaml
- [ ] PaiementsWindow.xaml
- [ ] AlertesWindow.xaml
- [ ] NotificationsWindow.xaml
- [ ] ImportExportWindow.xaml
- [ ] QRCodeWindow.xaml
- [ ] PDFVoucherWindow.xaml
- [ ] EmailManagementWindow.xaml
- [ ] InscriptionWindow.xaml
- [ ] ClientBookingWindow.xaml
- [ ] ClientDashboardWindow.xaml
- [ ] ClientEditReservationWindow.xaml
- [ ] ClientProfileWindow.xaml
- [ ] ClientReservationsWindow.xaml
- [ ] ClientRoomsWindow.xaml

Pour mettre à jour ces fenêtres, suivre le modèle établi dans `CHANGEMENTS_DESIGN.md`.

---

## 6. Test de l'intégration

### Test du design Back-Office

```bash
# Lancer le Back-Office
dotnet run --project HotelReservation.BackOffice
```

Vérifier :
- [ ] Page de connexion (nouveau design)
- [ ] Dashboard (nouveau design)
- [ ] Disponibilités (nouveau design)
- [ ] Chambres (nouveau design)
- [ ] Clients (nouveau design)
- [ ] Employés (nouveau design)
- [ ] Types de chambres (nouveau design)

### Test de l'intégration Front-Office ↔ Back-Office

```bash
# Lancer le Front-Office
dotnet run --project HotelReservation.FrontOffice
```

1. Connectez-vous en tant qu'administrateur
2. Accédez au dashboard admin
3. Cliquez sur "Ouvrir Back-Office Desktop"
4. Vérifiez que l'application desktop se lance

---

## 7. Architecture de l'intégration

```
┌─────────────────────────────────────────────────────────┐
│                    Front-Office (Web)                    │
│              http://localhost:5000                       │
│                                                           │
│  ┌─────────────────────────────────────────────────┐  │
│  │          Dashboard Admin (ASP.NET MVC)           │  │
│  │                                                         │
│  │  [Ouvrir Back-Office Desktop]                        │  │
│  │        ↓                                              │
│  │  DesktopController.Launch()                         │
│  │        ↓                                              │
│  │  Process.Start(BackOffice.exe)                      │  │
│  └─────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────┘
                        ↓ Process.Start()
┌─────────────────────────────────────────────────────────┐
│               Back-Office (WPF Desktop)                   │
│              HotelReservation.BackOffice.exe             │
│                                                           │
│  ┌─────────────────────────────────────────────────┐  │
│  │         Design harmonisé (Gold/Cream)             │  │
│  │                                                         │
│  │  - Connexion                                          │  │
│  │  - Dashboard                                         │  │
│  │  - Gestion des chambres                               │  │
│  │  - Gestion des clients                               │  │
│  │  - Gestion des employés                             │  │
│  │  - Disponibilités                                     │  │
│  │  - Types de chambres                                 │  │
│  └─────────────────────────────────────────────────┘  │
└─────────────────────────────────────────────────────────┘
                        ↓ Partage de données
┌─────────────────────────────────────────────────────────┐
│                  Base de données SQL Server               │
│              HotelReservationDB                            │
│                                                           │
│  - Utilisateurs (Admin, Employé, Client)                │
│  - Chambres                                              │
│  - Réservations                                          │
│  - Paiements                                             │
│  - etc.                                                  │
└─────────────────────────────────────────────────────────┘
```

---

## 8. Avantages de l'intégration

1. **Design cohérent** : Les deux applications partagent la même palette de couleurs et le même style visuel
2. **Accès facile** : Les administrateurs peuvent lancer l'application desktop directement depuis le web
3. **Partage de données** : Les deux applications utilisent la même base de données SQL Server
4. **Flexibilité** : Les administrateurs peuvent choisir entre l'interface web (rapide) et l'interface desktop (complète)

---

## 9. Notes importantes

1. **Sécurité** : Le bouton "Ouvrir Back-Office Desktop" est réservé aux administrateurs
2. **Permissions** : L'application desktop doit avoir les permissions nécessaires pour accéder à la base de données
3. **Chemins** : Le contrôleur DesktopController cherche l'exécutable dans plusieurs emplacements pour s'adapter à différents environnements de build
4. **Futur** : Les fenêtres restantes du Back-Office peuvent être mises à jour en suivant le modèle établi dans `CHANGEMENTS_DESIGN.md`

---

## 10. Prochaines étapes suggérées

1. Mettre à jour les fenêtres restantes du Back-Office avec le nouveau design
2. Ajouter un bouton similaire dans le dashboard Front-Office pour les employés
3. Créer une synchronisation automatique entre les deux applications
4. Ajouter des notifications web dans le Front-Office lors d'actions dans le Back-Office
