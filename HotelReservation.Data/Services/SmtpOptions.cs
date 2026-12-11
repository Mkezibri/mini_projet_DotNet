namespace HotelReservation.Data.Services;

public sealed class SmtpOptions
{
    public string Host { get; init; } = Environment.GetEnvironmentVariable("HOTEL_SMTP_HOST") ?? "";
    public int Port { get; init; } = int.TryParse(Environment.GetEnvironmentVariable("HOTEL_SMTP_PORT"), out int port) ? port : 587;
    public string User { get; init; } = Environment.GetEnvironmentVariable("HOTEL_SMTP_USER") ?? "";
    public string Password { get; init; } = Environment.GetEnvironmentVariable("HOTEL_SMTP_PASSWORD") ?? "";
    public string From { get; init; } = Environment.GetEnvironmentVariable("HOTEL_SMTP_FROM") ?? "";
    public bool UseSsl { get; init; } = !string.Equals(Environment.GetEnvironmentVariable("HOTEL_SMTP_SSL"), "false", StringComparison.OrdinalIgnoreCase);
}
