namespace HotelReservation.Core.Interfaces;

public interface IEmailQueue
{
    ValueTask EnqueueAsync(EmailMessage message, CancellationToken cancellationToken = default);
    IAsyncEnumerable<EmailMessage> ReadAllAsync(CancellationToken cancellationToken = default);
}

public sealed record EmailMessage(string Destinataire, string Sujet, string Contenu, byte[]? PieceJointe = null, string? NomPieceJointe = null, int NombreTentatives = 0);
