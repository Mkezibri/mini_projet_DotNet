using HotelReservation.Core.Interfaces;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace HotelReservation.Data.Services;

public sealed class EmailBackgroundService : BackgroundService
{
    private const int MaxTentatives = 3;
    private readonly IEmailQueue queue;
    private readonly IEmailService emailService;
    private readonly ILogger<EmailBackgroundService> logger;

    public EmailBackgroundService(IEmailQueue queue, IEmailService emailService, ILogger<EmailBackgroundService> logger)
    {
        this.queue = queue;
        this.emailService = emailService;
        this.logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (EmailMessage message in queue.ReadAllAsync(stoppingToken))
        {
            try
            {
                await emailService.EnvoyerAsync(message.Destinataire, message.Sujet, message.Contenu, message.PieceJointe, message.NomPieceJointe, stoppingToken);
            }
            catch (Exception ex) when (message.NombreTentatives < MaxTentatives && !stoppingToken.IsCancellationRequested)
            {
                logger.LogWarning(ex, "Échec de l’envoi vers {Destinataire}, tentative {Tentative}/{Maximum}.", message.Destinataire, message.NombreTentatives + 1, MaxTentatives);
                await Task.Delay(TimeSpan.FromSeconds(Math.Pow(2, message.NombreTentatives)), stoppingToken);
                await queue.EnqueueAsync(message with { NombreTentatives = message.NombreTentatives + 1 }, stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Échec définitif de l’envoi vers {Destinataire}.", message.Destinataire);
            }
        }
    }
}
