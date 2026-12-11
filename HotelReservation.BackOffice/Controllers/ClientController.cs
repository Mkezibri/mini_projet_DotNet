using HotelReservation.BackOffice.Views;
using HotelReservation.Core.Models;

namespace HotelReservation.BackOffice.Controllers;

public static class ClientController
{
    public static ClientDashboardWindow Ouvrir(Client client) => new(client);
}
