namespace HotelReservation.Core.Models;

public static class ReservationPolicy
{
    public const int FreeCancellationHours = 48;

    public static bool IsModificationAllowed(DateTime arrival, DateTime now) =>
        arrival > now.AddHours(FreeCancellationHours);

    public static decimal CalculateCancellationPenalty(DateTime arrival, decimal firstNightPrice, DateTime now) =>
        IsModificationAllowed(arrival, now) ? 0 : firstNightPrice;
}
