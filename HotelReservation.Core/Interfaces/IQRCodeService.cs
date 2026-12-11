namespace HotelReservation.Core.Interfaces;

public interface IQRCodeService
{
    Task<byte[]> GenererPngAsync(int idReservation, CancellationToken cancellationToken = default);
}
