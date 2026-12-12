using HotelReservation.FrontOffice.Models;
using HotelReservation.Data.Services;
using Microsoft.AspNetCore.Mvc;

namespace HotelReservation.FrontOffice.Controllers;

public sealed class HomeController(ClientRoomService rooms) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index() => View(await rooms.GetCatalogAsync());
}
