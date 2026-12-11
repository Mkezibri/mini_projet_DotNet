namespace HotelReservation.Core.Interfaces;

public interface IEmailService
{
    Task EnvoyerAsync(string destinataire, string sujet, string contenu, byte[]? pieceJointe = null, string? nomPieceJointe = null, CancellationToken cancellationToken = default);
}
