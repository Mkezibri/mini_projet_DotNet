# Hotel Reservation

## Lancer le FrontOffice

Le projet nécessite une instance SQL Server locale accessible avec l’authentification Windows. Au premier démarrage, l’application crée la base `HotelReservationDB`, les tables nécessaires au parcours client et un catalogue de démonstration de quatre chambres.

La chaîne de connexion par défaut est définie dans `HotelReservation.FrontOffice/appsettings.json`. Lancez l’application avec :

```powershell
dotnet run --project .\HotelReservation.FrontOffice\HotelReservation.FrontOffice.csproj
```

Les tarifs initiaux du catalogue sont des exemples modifiables dans la table `Tarif`. Le client peut modifier ou annuler sans frais plus de 48 heures avant son arrivée. À 48 heures ou moins, l’annulation reste possible avec une pénalité égale au prix de la première nuit; celle-ci est enregistrée comme montant dû et n’est pas débitée automatiquement par un prestataire de paiement.

## Espace administrateur

Depuis la page de connexion client, le bouton « Connexion Admin » ouvre l’espace réservé aux comptes dont le rôle en base est `Administrateur` et dont l’adresse se termine par `@admin.com`. Pour cette version de démonstration, un compte est créé au démarrage : `admin@admin.com` / `AdminTest2026!`. Remplacez ce mot de passe et retirez les comptes de démonstration avant tout déploiement réel.

Le tableau de bord présente un cercle de progression du taux d’occupation, la répartition des chambres et une comparaison visuelle des revenus. La valeur des séjours est calculée en additionnant les montants des réservations non annulées; les paiements effectivement encaissés sont présentés séparément. Ces indicateurs sont actualisés automatiquement toutes les 60 secondes. L’administration des chambres permet de gérer leur code, type, capacité, tarif, description et équipements. L’état occupé est calculé d’après les réservations actives du jour; les chevauchements restent contrôlés lors de toute réservation.