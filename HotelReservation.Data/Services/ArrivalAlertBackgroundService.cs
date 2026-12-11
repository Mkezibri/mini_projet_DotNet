using HotelReservation.Core.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace HotelReservation.Data.Services;

public sealed class ArrivalAlertBackgroundService : BackgroundService
{
    private readonly IServiceScopeFactory scopeFactory;
    private readonly ILogger<ArrivalAlertBackgroundService> logger;
    private readonly TimeSpan interval;

    public ArrivalAlertBackgroundService(IServiceScopeFactory scopeFactory, ILogger<ArrivalAlertBackgroundService> logger, TimeSpan? interval = null)
    {
        this.scopeFactory = scopeFactory;
        this.logger = logger;
        this.interval = interval ?? TimeSpan.FromHours(1);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using IServiceScope scope = scopeFactory.CreateScope();
                IAlertService service = scope.ServiceProvider.GetRequiredService<IAlertService>();
                await service.DetecterEtCreerAsync(DateTime.Today, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { }
            catch (Exception ex) { logger.LogError(ex, "Erreur pendant la détection des alertes."); }
            await Task.Delay(interval, stoppingToken);
        }
    }
}
