using System.Security.Claims;
using HotelReservation.Core.Models;
using HotelReservation.Data.Services;
using HotelReservation.FrontOffice.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelReservation.FrontOffice.Controllers;

[Authorize(Roles = "Client")]
public sealed class BookingController(ClientAccountService accounts, ClientRoomService rooms, ClientReservationService reservations) : Controller
{
    [HttpGet("/Booking")]
    public async Task<IActionResult> Create(DateTime? arrival, DateTime? departure, int? roomId)
    {
        BookingViewModel model = new() { Arrival = arrival ?? DateTime.Today, Departure = departure ?? DateTime.Today.AddDays(1), IdChambre = roomId ?? 0 };
        if (model.IdChambre > 0) model.Room = (await rooms.SearchAvailableAsync(model.Arrival, model.Departure)).FirstOrDefault(r => r.IdChambre == model.IdChambre);
        return View(model);
    }

    [HttpPost("/Booking"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookingViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        try { Reservation reservation = await reservations.CreateAsync(await CurrentClientAsync(), model.IdChambre, model.Arrival, model.Departure, model.People); return RedirectToAction("Pay", "Payment", new { idReservation = reservation.IdReservation }); }
        catch (Exception ex) { ModelState.AddModelError("", ex.Message); return View(model); }
    }

    [HttpGet("/Booking/Edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        Reservation? reservation = (await reservations.GetByClientAsync(await CurrentClientAsync())).FirstOrDefault(r => r.IdReservation == id);
        if (reservation is null) return NotFound();
        return View(new EditBookingViewModel { IdReservation = reservation.IdReservation, Arrival = reservation.DateArrivee, Departure = reservation.DateDepart });
    }

    [HttpPost("/Booking/Edit/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EditBookingViewModel model)
    {
        model.IdReservation = id;
        if (!ModelState.IsValid) return View(model);
        try { await reservations.ModifyAsync(await CurrentClientAsync(), id, model.Arrival, model.Departure); return RedirectToAction("Index", "Dashboard"); }
        catch (Exception ex) { ModelState.AddModelError("", ex.Message); return View(model); }
    }

    private async Task<Client> CurrentClientAsync() => await accounts.GetByIdAsync(int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!)) ?? throw new InvalidOperationException("Client introuvable.");
}
