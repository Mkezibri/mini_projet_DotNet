using HotelReservation.Core.Models;
using Xunit;

namespace Hotel.Tests;

public sealed class ReservationPolicyTests
{
    [Fact]
    public void AnnulationAvantLeDelaiDe48HeuresEstGratuite()
    {
        DateTime now = new(2026, 12, 1, 10, 0, 0);

        decimal penalty = ReservationPolicy.CalculateCancellationPenalty(now.AddHours(49), 149m, now);

        Assert.Equal(0m, penalty);
        Assert.True(ReservationPolicy.IsModificationAllowed(now.AddHours(49), now));
    }

    [Fact]
    public void AnnulationA48HeuresOuMoinsCouteLaPremiereNuit()
    {
        DateTime now = new(2026, 12, 1, 10, 0, 0);

        decimal penalty = ReservationPolicy.CalculateCancellationPenalty(now.AddHours(48), 149m, now);

        Assert.Equal(149m, penalty);
        Assert.False(ReservationPolicy.IsModificationAllowed(now.AddHours(48), now));
    }
}
