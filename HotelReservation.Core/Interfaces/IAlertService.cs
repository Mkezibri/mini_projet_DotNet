using HotelReservation.Core.Models;

namespace HotelReservation.Core.Interfaces;

public interface IAlertService
{
    Task<IReadOnlyList<Alerte>> DetecterEtCreerAsync(DateTime date, CancellationToken cancellationToken = default);
}
