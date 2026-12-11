using HotelReservation.Core.Interfaces;
using HotelReservation.Core.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace HotelReservation.Data.Services;

public sealed class PDFService : IPdfService
{
    private static int licenceConfiguree;

    public PDFService()
    {
        if (Interlocked.Exchange(ref licenceConfiguree, 1) == 0)
            QuestPDF.Settings.License = LicenseType.Community;
    }

    public Task<byte[]> GenererBonAsync(Reservation reservation, Client client, Chambre chambre, byte[] qrCode, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(reservation);
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(chambre);
        ArgumentNullException.ThrowIfNull(qrCode);
        cancellationToken.ThrowIfCancellationRequested();

        byte[] pdf = Document.Create(document => document.Page(page =>
        {
            page.Margin(40);
            page.Header().Column(column =>
            {
                column.Item().Text("HOTEL RESERVATION").FontSize(24).Bold().FontColor(Colors.Blue.Darken2);
                column.Item().Text("Bon de réservation").FontSize(16);
            });
            page.Content().PaddingVertical(20).Column(column =>
            {
                column.Spacing(8);
                column.Item().Text($"Réservation n° {reservation.IdReservation}").FontSize(18).Bold();
                column.Item().Text($"Client : {client.Prenom} {client.Nom}");
                column.Item().Text($"Email : {client.Email}");
                column.Item().Text($"Chambre : {chambre.Numero}");
                column.Item().Text($"Arrivée : {reservation.DateArrivee:dd/MM/yyyy}");
                column.Item().Text($"Départ : {reservation.DateDepart:dd/MM/yyyy}");
                column.Item().Text($"Nombre de nuits : {(reservation.DateDepart.Date - reservation.DateArrivee.Date).Days}");
                column.Item().Text($"Montant total : {reservation.MontantTotal:0.00} €");
                column.Item().Text($"Statut : {reservation.Statut}");
                column.Item().PaddingTop(15).Image(qrCode).FitWidth();
            });
            page.Footer().AlignCenter().Text("Document généré automatiquement");
        })).GeneratePdf();

        return Task.FromResult(pdf);
    }
}
