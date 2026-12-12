using HotelReservation.Core.Interfaces;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace HotelReservation.Data.Services;

public sealed class EmailService : IEmailService
{
    private readonly SmtpOptions options;

    public EmailService(SmtpOptions? options = null)
    {
        this.options = options ?? EmailSettingsStore.Load();
    }

    public async Task EnvoyerAsync(string destinataire, string sujet, string contenu, byte[]? pieceJointe = null, string? nomPieceJointe = null, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(destinataire))
            throw new ArgumentException("Le destinataire est obligatoire.", nameof(destinataire));
        if (string.IsNullOrWhiteSpace(options.Host) || string.IsNullOrWhiteSpace(options.From))
            throw new InvalidOperationException("La configuration SMTP est incomplète.");

        MimeMessage message = new();
        message.From.Add(MailboxAddress.Parse(options.From));
        message.To.Add(MailboxAddress.Parse(destinataire));
        message.Subject = sujet;

        BodyBuilder body = new() { TextBody = contenu };
        if (pieceJointe is not null)
            body.Attachments.Add(nomPieceJointe ?? "document.pdf", pieceJointe, ContentType.Parse("application/pdf"));
        message.Body = body.ToMessageBody();

        using SmtpClient client = new();

        // Désactiver la validation SSL pour les tests locaux
        client.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;

        SecureSocketOptions security = options.UseSsl ? SecureSocketOptions.StartTls : SecureSocketOptions.Auto;
        await client.ConnectAsync(options.Host, options.Port, security, cancellationToken);
        if (!string.IsNullOrWhiteSpace(options.User))
            await client.AuthenticateAsync(options.User, options.Password, cancellationToken);

        await client.SendAsync(message, cancellationToken);
        await client.DisconnectAsync(true, cancellationToken);
    }
}
