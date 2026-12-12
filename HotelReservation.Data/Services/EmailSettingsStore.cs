using System.Text.Json;

namespace HotelReservation.Data.Services;

public static class EmailSettingsStore
{
    private static readonly string FilePath =
        Path.Combine(AppContext.BaseDirectory, "email-settings.json");

    public static SmtpOptions Load()
    {
        SmtpOptions options = new();

        if (!File.Exists(FilePath))
            return options;

        try
        {
            EmailSettingsDto? dto = JsonSerializer.Deserialize<EmailSettingsDto>(
                File.ReadAllText(FilePath));

            if (dto is null)
                return options;

            return new SmtpOptions
            {
                Host = string.IsNullOrWhiteSpace(dto.Host) ? options.Host : dto.Host,
                Port = dto.Port > 0 ? dto.Port : options.Port,
                User = string.IsNullOrWhiteSpace(dto.User) ? options.User : dto.User,
                Password = string.IsNullOrWhiteSpace(dto.Password) ? options.Password : dto.Password,
                From = string.IsNullOrWhiteSpace(dto.From) ? options.From : dto.From,
                UseSsl = dto.UseSsl ?? options.UseSsl
            };
        }
        catch
        {
            return options;
        }
    }

    public static void Save(SmtpOptions options)
    {
        EmailSettingsDto dto = new()
        {
            Host = options.Host,
            Port = options.Port,
            User = options.User,
            Password = options.Password,
            From = options.From,
            UseSsl = options.UseSsl
        };

        File.WriteAllText(FilePath, JsonSerializer.Serialize(dto, new JsonSerializerOptions { WriteIndented = true }));
    }

    private sealed class EmailSettingsDto
    {
        public string Host { get; set; } = "";
        public int Port { get; set; }
        public string User { get; set; } = "";
        public string Password { get; set; } = "";
        public string From { get; set; } = "";
        public bool? UseSsl { get; set; }
    }
}
