using HotelReservation.Core.Models;

namespace HotelReservation.Core.Interfaces;

public interface INotificationService
{
    Task CreerAsync(Notification notification, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Notification>> ListerAsync(CancellationToken cancellationToken = default);
    Task MarquerLueAsync(int idNotification, CancellationToken cancellationToken = default);
}
