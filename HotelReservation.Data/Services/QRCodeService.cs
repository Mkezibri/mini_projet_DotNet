using HotelReservation.Core.Interfaces;
using QRCoder;

namespace HotelReservation.Data.Services;

public sealed class QRCodeService : IQRCodeService
{
    public Task<byte[]> GenererPngAsync(int idReservation, CancellationToken cancellationToken = default)
    {
        if (idReservation <= 0)
            throw new ArgumentOutOfRangeException(nameof(idReservation));

        cancellationToken.ThrowIfCancellationRequested();
        using QRCodeGenerator generator = new();
        using QRCodeData data = generator.CreateQrCode($"hotel-reservation:{idReservation}", QRCodeGenerator.ECCLevel.Q);
        PngByteQRCode qrCode = new(data);
        return Task.FromResult(qrCode.GetGraphic(20));
    }
}
