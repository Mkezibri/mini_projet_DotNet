using HotelReservation.BackOffice.Views;
using HotelReservation.Core.Models;

namespace HotelReservation.BackOffice.Controllers;

public static class DashboardController
{
    public static DashboardWindow Ouvrir(Utilisateur utilisateur)
    {
        return new DashboardWindow(utilisateur);
    }
}