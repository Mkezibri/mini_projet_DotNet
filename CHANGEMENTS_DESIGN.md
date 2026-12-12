# Changements de Design - Back-Office Harmonisé avec Front-Office

## Vue d'ensemble

Le Back-Office (WPF) a été mis à jour pour correspondre au design du Front-Office (Web), en utilisant les mêmes couleurs, styles et ambiance visuelle.

---

## Palette de couleurs (inspirée du Front-Office)

| Nom | Couleur | Hex | Utilisation |
|-----|---------|-----|------------|
| Ink | Texte principal | `#292521` | Titres, texte principal |
| Muted | Texte secondaire | `#77716a` | Sous-titres, descriptions |
| Gold | Couleur principale | `#b89363` | Boutons, accents, navigation |
| Gold Dark | Or foncé (hover) | `#947346` | Boutons au survol |
| Cream | Fond crème | `#f5f2ed` | Fond de page, cartes alternées |
| Paper | Blanc | `#ffffff` | Cartes, contenu |
| Line | Lignes et bordures | `#e8e2d9` | Bordures, séparateurs |
| Danger | Erreur/Danger | `#b56a5a` | Messages d'erreur, boutons de suppression |
| Success | Succès | `#6d9472` | Messages de succès |
| Sidebar | Barre latérale | `#1E293B` | Menu latéral sombre |

---

## Fichiers créés/modifiés

### 1. **Styles/AppStyles.xaml** (NOUVEAU)
Fichier de ressources XAML contenant tous les styles réutilisables :
- Pinceaux de couleurs (SolidColorBrush)
- Styles de boutons (Gold, Outline Gold, Outline Dark, Danger)
- Styles de TextBlock (Header, SubHeader, Label)
- Styles de contrôles (TextBox, PasswordBox)
- Styles de conteneurs (CardBorder, GroupBox, DataGrid)

### 2. **App.xaml** (MODIFIÉ)
Ajout du dictionnaire de ressources :
```xml
<ResourceDictionary.MergedDictionaries>
    <ResourceDictionary Source="Styles/AppStyles.xaml" />
</ResourceDictionary.MergedDictionaries>
```

### 3. **MainWindow.xaml** (MODIFIÉ - Page de connexion)
**Changements :**
- Fond : `#f5f2ed` (Cream) au lieu de `#F1F5F9`
- Carte : Fond blanc avec bordure arrondie
- Texte "HOTEL" : Police plus grande, couleur `#292521`
- Texte "RESERVATION" : Couleur or `#b89363`
- Bouton principal : Fond or `#b89363` avec hover `#947346`
- Bouton secondaire : Contour or avec fond transparent
- TextBox/PasswordBox : Bordure `#e8e2d9`, fond blanc

### 4. **DashboardWindow.xaml** (MODIFIÉ - Tableau de bord)
**Changements :**
- Fond : `#f5f2ed` (Cream)
- Sidebar : `#292521` (Ink - plus foncé que le précédent `#1E293B`)
- Logo "HOTEL" : Police plus grande, blanc
- Logo "RESERVATION" : Couleur or `#b89363`
- Bouton actif (Tableau de bord) : Fond or
- Boutons menu : Fond transparent avec hover or
- Bouton déconnexion : Fond rouge danger
- Cartes statistiques : Fond blanc, bordure `#e8e2d9`, coins arrondis
- Texte : Utilisation des couleurs Ink et Muted

### 5. **DisponibilitesWindow.xaml** (MODIFIÉ - Gestion des disponibilités)
**Changements :**
- Fond : `#f5f2ed` (Cream)
- GroupBox : Bordure `#e8e2d9`, en-tête Ink
- DataGrid : Fond blanc, lignes alternées cream, en-tête cream
- Boutons : Style or/outline or cohérent
- TextBox : Bordure `#e8e2d9`

---

## Styles de boutons disponibles

### ButtonGold
- Fond : `#b89363` (Gold)
- Texte : Blanc
- Hover : `#947346` (Gold Dark)
- Utilisation : Actions principales

### ButtonOutlineGold
- Fond : Transparent
- Texte : `#947346` (Gold Dark)
- Bordure : `#b89363` (Gold)
- Hover : Fond Gold, texte blanc
- Utilisation : Actions secondaires

### ButtonOutlineDark
- Fond : Transparent
- Texte : `#292521` (Ink)
- Bordure : `#292521` (Ink)
- Hover : Fond Gold Dark, texte blanc
- Utilisation : Actions neutres

### ButtonDanger
- Fond : Transparent
- Texte : `#b56a5a` (Danger)
- Bordure : `#b56a5a` (Danger)
- Hover : Fond Danger, texte blanc
- Utilisation : Actions de suppression/annulation

---

## Comment appliquer le style aux autres fenêtres

Pour appliquer le style cohérent aux autres fenêtres du Back-Office, suivre ces étapes :

### 1. Définir le fond de la fenêtre
```xml
<Window Background="#f5f2ed" FontFamily="Segoe UI">
```

### 2. Utiliser les styles de boutons
```xml
<Button Style="{StaticResource ButtonGold}" Content="Action principale" />
<Button Style="{StaticResource ButtonOutlineGold}" Content="Action secondaire" />
<Button Style="{StaticResource ButtonDanger}" Content="Supprimer" />
```

### 3. Utiliser les couleurs
```xml
<TextBlock Foreground="{StaticResource BrushInk}" />
<TextBlock Foreground="{StaticResource BrushMuted}" />
<TextBlock Foreground="{StaticResource BrushGold}" />
```

### 4. Utiliser les styles de TextBox
```xml
<TextBox Style="{StaticResource ModernTextBox}" />
<PasswordBox Style="{StaticResource ModernPasswordBox}" />
```

### 5. Utiliser les styles de conteneurs
```xml
<Border Style="{StaticResource CardBorder}">
    <!-- Contenu -->
</Border>

<GroupBox Style="{StaticResource ModernGroupBox}" Header="Titre">
    <!-- Contenu -->
</GroupBox>
```

### 6. Utiliser le style DataGrid
```xml
<DataGrid Style="{StaticResource ModernDataGrid}"
          ColumnHeaderStyle="{StaticResource DataGridColumnHeaderStyle}">
    <!-- Colonnes -->
</DataGrid>
```

---

## Fenêtres restantes à mettre à jour

Pour avoir un design 100% cohérent, les fenêtres suivantes devraient être mises à jour avec le nouveau style :

- [ ] ChambresWindow.xaml
- [ ] ClientsWindow.xaml
- [ ] EmployesWindow.xaml
- [ ] TypesChambresWindow.xaml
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

---

## Comparaison Avant/Après

### Avant
- Couleurs : Bleu `#2563EB`, Gris `#F1F5F9`, Sidebar `#1E293B`
- Design : Style Windows standard, plat
- Boutons : Bleu primaire

### Après
- Couleurs : Or `#b89363`, Cream `#f5f2ed`, Ink `#292521`
- Design : Élégant, luxueux, cohérent avec Front-Office
- Boutons : Or avec variants (Gold, Outline Gold, Outline Dark, Danger)

---

## Instructions pour les développeurs

1. **Utiliser les ressources du dictionnaire** : Toujours préférer les styles définis dans `AppStyles.xaml` plutôt que de définir les styles localement.

2. **Cohérence des couleurs** : Utiliser uniquement les pinceaux définis (`BrushInk`, `BrushGold`, etc.) pour garantir la cohérence.

3. **Bordures arrondies** : Utiliser `CornerRadius="4"` pour les boutons et `CornerRadius="8"` pour les cartes.

4. **Padding/Margin** : Utiliser des valeurs cohérentes (multiples de 5) pour l'espacement.

5. **Police** : Utiliser `Segoe UI` comme police par défaut pour le Back-Office (Windows standard).

---

## Test du nouveau design

Pour tester le nouveau design :

```bash
# Lancer le Back-Office
dotnet run --project HotelReservation.BackOffice
```

1. Vérifier la page de connexion (nouveau design)
2. Se connecter avec `admin@admin.com` / `AdminTest2026!`
3. Vérifier le tableau de bord (nouveau design)
4. Cliquer sur "Disponibilités" pour vérifier la nouvelle fenêtre

Le design devrait maintenant être visuellement cohérent avec le Front-Office web.
