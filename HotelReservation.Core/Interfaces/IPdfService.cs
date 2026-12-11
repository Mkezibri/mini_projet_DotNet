using HotelReservation.Core.Models;

namespace HotelReservation.Core.Interfaces;

public interface IPdfService
{
    Task<byte[]> GenererBonAsync(Reservation reservation, Client client, Chambre chambre, byte[] qrCode, CancellationToken cancellationToken = default);
}
