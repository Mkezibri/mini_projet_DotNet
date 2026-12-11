using HotelReservation.BackOffice.Views;
using HotelReservation.Core.Models;

namespace HotelReservation.BackOffice.Controllers;

public static class EmployesController
{
    public static EmployesWindow Ouvrir(Utilisateur utilisateur)
    {
        return new EmployesWindow(utilisateur);
    }
}