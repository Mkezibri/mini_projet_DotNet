using HotelReservation.Core.DTOs;

namespace HotelReservation.Core.Interfaces;

public interface IDashboardService
{
    Task<DashboardDto> ChargerAsync(CancellationToken cancellationToken = default);
}
