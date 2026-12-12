using HotelReservation.Core.Interfaces;
using QRCoder;

namespace HotelReservation.Data.Services;

public sealed class QRCodeService : IQRCodeService
{
    private static readonly string BaseUrl =
        Environment.GetEnvironmentVariable("HOTEL_FRONTEND_URL")
        ?? "http://192.168.100.113:5000";

    public Task<byte[]> GenererPngAsync(int idReservation, CancellationToken cancellationToken = default)
    {
        if (idReservation <= 0)
            throw new ArgumentOutOfRangeException(nameof(idReservation));

        cancellationToken.ThrowIfCancellationRequested();
        string url = $"{BaseUrl.TrimEnd('/')}/Voucher/{idReservation}";
        using QRCodeGenerator generator = new();
        using QRCodeData data = generator.CreateQrCode(url, QRCodeGenerator.ECCLevel.Q);
        PngByteQRCode qrCode = new(data);
        return Task.FromResult(qrCode.GetGraphic(20));
    }
}
