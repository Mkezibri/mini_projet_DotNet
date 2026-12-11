using HotelReservation.Core.Models;
using Xunit;

namespace Hotel.Tests;

public sealed class ReservationTests
{
    [Fact]
    public void CalculerMontant_RefuseDesDatesInvalides()
    {
        Reservation reservation = new() { DateArrivee = new DateTime(2026, 1, 2), DateDepart = new DateTime(2026, 1, 2) };
        Assert.Throws<ArgumentException>(() => reservation.CalculerMontant(100));
    }

    [Fact]
    public void CalculerMontant_RefuseUnPrixNegatif()
    {
        Reservation reservation = new() { DateArrivee = new DateTime(2026, 1, 1), DateDepart = new DateTime(2026, 1, 3) };
        Assert.Throws<ArgumentException>(() => reservation.CalculerMontant(-1));
    }

    [Fact]
    public void Chevauche_AccepteDeuxReservationsConsecutives()
    {
        Reservation premier = new() { IdChambre = 1, DateArrivee = new DateTime(2026, 1, 1), DateDepart = new DateTime(2026, 1, 3) };
        Reservation suivant = new() { IdChambre = 1, DateArrivee = new DateTime(2026, 1, 3), DateDepart = new DateTime(2026, 1, 5) };
        Assert.False(premier.Chevauche(suivant));
    }

    [Fact]
    public void Chevauche_RefuseUnChevauchement()
    {
        Reservation premier = new() { IdChambre = 1, DateArrivee = new DateTime(2026, 1, 1), DateDepart = new DateTime(2026, 1, 3) };
        Reservation suivant = new() { IdChambre = 1, DateArrivee = new DateTime(2026, 1, 2), DateDepart = new DateTime(2026, 1, 4) };
        Assert.True(premier.Chevauche(suivant));
    }
}
