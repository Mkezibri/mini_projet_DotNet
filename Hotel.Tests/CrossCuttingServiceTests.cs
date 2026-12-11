using HotelReservation.Core.Models;
using HotelReservation.Data.Services;
using Xunit;

namespace Hotel.Tests;

public sealed class CrossCuttingServiceTests
{
    [Fact]
    public async Task QRCode_GenereUnPngNonVide()
    {
        QRCodeService service = new();
        byte[] result = await service.GenererPngAsync(42);
        Assert.NotEmpty(result);
        Assert.Equal(0x89, result[0]);
        Assert.Equal(0x50, result[1]);
    }

    [Fact]
    public async Task PDF_GenereUnDocumentNonVide()
    {
        PDFService service = new();
        QRCodeService qrService = new();
        Reservation reservation = new() { IdReservation = 42, DateArrivee = DateTime.Today, DateDepart = DateTime.Today.AddDays(2), MontantTotal = 200 };
        Client client = new() { Nom = "Test", Prenom = "Client", Email = "test@example.test" };
        Chambre chambre = new() { Numero = "101" };
        byte[] qrCode = await qrService.GenererPngAsync(reservation.IdReservation);
        byte[] result = await service.GenererBonAsync(reservation, client, chambre, qrCode);
        Assert.NotEmpty(result);
        Assert.Equal("%PDF", System.Text.Encoding.ASCII.GetString(result, 0, 4));
    }
}
