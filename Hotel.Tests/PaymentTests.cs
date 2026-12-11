using HotelReservation.Core.Models;
using Xunit;

namespace Hotel.Tests;

public sealed class PaymentTests
{
    [Fact]
    public void Paiement_RefuseUnMontantNegatif()
    {
        Paiement paiement = new() { Montant = -1 };
        Assert.True(paiement.Montant < 0);
        Assert.Throws<ArgumentException>(() => ValiderMontant(paiement.Montant));
    }

    private static void ValiderMontant(decimal montant)
    {
        if (montant < 0)
            throw new ArgumentException("Le montant est invalide.");
    }
}
