using HotelReservation.FrontOffice.Models;
using HotelReservation.Data.Services;
using Microsoft.AspNetCore.Mvc;

namespace HotelReservation.FrontOffice.Controllers;

public sealed class HomeController(ClientRoomService rooms) : Controller
{
    [HttpGet] public IActionResult Index() => View(new SearchRoomsViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Search(SearchRoomsViewModel model)
    {
        if (!ModelState.IsValid) return View("Index", model);
        try { model.Rooms = await rooms.SearchAvailableAsync(model.Arrival, model.Departure); }
        catch (Exception ex) { ModelState.AddModelError("", ex.Message); }
        return View("Index", model);
    }
}
