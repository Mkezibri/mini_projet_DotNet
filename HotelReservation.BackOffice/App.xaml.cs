using System.Windows;
using HotelReservation.Core.Interfaces;
using HotelReservation.Data.Services;
using HotelReservation.Data.Database;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using HotelReservation.BackOffice.Views;

namespace HotelReservation.BackOffice
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private IHost? host;

        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            host = Host.CreateDefaultBuilder()
                .ConfigureLogging(logging => logging.AddDebug())
                .ConfigureServices(services =>
                {
                    services.AddSingleton<IQRCodeService, QRCodeService>();
                    services.AddSingleton<IPdfService, PDFService>();
                    services.AddSingleton<IEmailQueue, EmailQueue>();
                    services.AddSingleton<IEmailService, EmailService>();
                    services.AddScoped<INotificationService, NotificationService>();
                    services.AddScoped<IAlertService, AlertService>();
                    services.AddSingleton<IDashboardService, DashboardService>();
                    services.AddHostedService<EmailBackgroundService>();
                    services.AddHostedService<ArrivalAlertBackgroundService>();
                })
                .Build();

            await host.StartAsync();
            try
            {
                await DatabaseConnection.InitializeAsync();
                await Task.Run(SeedData.Initialiser);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"La base de données n'a pas pu être initialisée : {ex.Message}",
                    "Initialisation impossible",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }

            MainWindow window = new();
            MainWindow = window;
            window.Show();
        }

        protected override async void OnExit(ExitEventArgs e)
        {
            if (host is not null)
            {
                await host.StopAsync(TimeSpan.FromSeconds(5));
                host.Dispose();
            }

            base.OnExit(e);
        }
    }

}
