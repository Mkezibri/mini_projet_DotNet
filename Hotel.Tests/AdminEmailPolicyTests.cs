using HotelReservation.Data.Services;
using Xunit;

namespace Hotel.Tests;

public sealed class AdminEmailPolicyTests
{
    [Theory]
    [InlineData("directeur@admin.com", true)]
    [InlineData("DIRECTEUR@ADMIN.COM", true)]
    [InlineData("admin@hotel.com", false)]
    [InlineData("admin@notadmin.com", false)]
    [InlineData("admin@admin.com.example.org", false)]
    [InlineData("", false)]
    public void LeDomaineAdministrateurEstVerifieSansRespecterLaCasse(string email, bool expected)
    {
        Assert.Equal(expected, AdminAccountService.IsAdminEmail(email));
    }
}
