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
    public async Task<IActionResult> Create(DateTime? arrival, DateTime? departure, int? roomId, int people = 1)
    {
        BookingViewModel model = new()
        {
            Arrival = arrival ?? DateTime.Today.AddDays(1),
            Departure = departure ?? DateTime.Today.AddDays(2),
            IdChambre = roomId ?? 0,
            People = Math.Clamp(people, 1, 20)
        };
        if (model.IdChambre <= 0)
            return BadRequest();

        model.Room = await rooms.GetByIdAsync(model.IdChambre);
        if (model.Room is null)
            return NotFound();

        if (model.Arrival.Date < DateTime.Today)
        {
            ModelState.AddModelError("", "La date d’arrivée doit être aujourd’hui ou ultérieure.");
        }
        else if (model.Departure.Date <= model.Arrival.Date)
        {
            ModelState.AddModelError("", "La date de départ doit être postérieure à la date d’arrivée.");
        }
        else
        {
            HotelReservation.Core.DTOs.ClientRoomDto? availableRoom =
                (await rooms.SearchAvailableAsync(model.Arrival, model.Departure, model.People))
                .FirstOrDefault(room => room.IdChambre == model.IdChambre);
            if (availableRoom is not null)
            {
                model.Room = availableRoom;
                model.Nights = (model.Departure.Date - model.Arrival.Date).Days;
                model.TotalPrice = model.Nights * availableRoom.PrixParNuit;
                model.IsAvailable = true;
            }
            else
            {
                ModelState.AddModelError("", "Cette chambre n’est plus disponible pour les dates et le nombre de personnes choisis.");
            }
        }
        return View(model);
    }

    [HttpPost("/Booking"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(BookingViewModel model)
    {
        if (ModelState.IsValid)
        {
            try
            {
                Reservation reservation = await reservations.CreateAsync(await CurrentClientAsync(), model.IdChambre, model.Arrival, model.Departure, model.People);
                return RedirectToAction("Pay", "Payment", new { idReservation = reservation.IdReservation });
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
        }

        model.Room = await rooms.GetByIdAsync(model.IdChambre);
        if (model.Room is not null && model.Arrival.Date >= DateTime.Today && model.Departure.Date > model.Arrival.Date)
        {
            HotelReservation.Core.DTOs.ClientRoomDto? availableRoom =
                (await rooms.SearchAvailableAsync(model.Arrival, model.Departure, model.People))
                .FirstOrDefault(room => room.IdChambre == model.IdChambre);
            if (availableRoom is not null)
            {
                model.Room = availableRoom;
                model.Nights = (model.Departure.Date - model.Arrival.Date).Days;
                model.TotalPrice = model.Nights * availableRoom.PrixParNuit;
                model.IsAvailable = true;
            }
        }
        return View(model);
    }

    [HttpGet("/Booking/Edit/{id:int}")]
    public async Task<IActionResult> Edit(int id)
    {
        Reservation? reservation = (await reservations.GetByClientAsync(await CurrentClientAsync())).FirstOrDefault(r => r.IdReservation == id);
        if (reservation is null) return NotFound();
        return View(new EditBookingViewModel { IdReservation = reservation.IdReservation, Arrival = reservation.DateArrivee, Departure = reservation.DateDepart });
    }
    public async Task<IActionResult> Edit(int id)
    {
        Reservation? reservation = (await reservations.GetByClientAsync(await CurrentClientAsync()))
            .FirstOrDefault(item => item.IdReservation == id);
        if (reservation is null)
            return NotFound();

        return View(new EditBookingViewModel
        {
            IdReservation = reservation.IdReservation,
            Arrival = reservation.DateArrivee,
            Departure = reservation.DateDepart,
            People = reservation.NombrePersonnes,
            RoomSummary = $"{reservation.TypeChambre} · chambre {reservation.NumeroChambre}",
            PrixParNuit = reservation.PrixParNuit
        });
    }

    [HttpPost("/Booking/Edit/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EditBookingViewModel model)
    {
        model.IdReservation = id;
        if (ModelState.IsValid)
        {
            try
            {
                await reservations.ModifyAsync(await CurrentClientAsync(), id, model.Arrival, model.Departure, model.People);
                TempData["BookingMessage"] = "Votre réservation a été mise à jour.";
                return RedirectToAction("Index", "Dashboard");
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                ModelState.AddModelError("", ex.Message);
            }
        }

        Reservation? reservation = (await reservations.GetByClientAsync(await CurrentClientAsync()))
            .FirstOrDefault(item => item.IdReservation == id);
        if (reservation is null)
            return NotFound();
        model.RoomSummary = $"{reservation.TypeChambre} · chambre {reservation.NumeroChambre}";
        model.PrixParNuit = reservation.PrixParNuit;
        return View(model);
    }

    [HttpPost("/Booking/Cancel/{id:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Cancel(int id)
    {
        try
        {
            decimal penalty = await reservations.CancelAsync(await CurrentClientAsync(), id);
            TempData["BookingMessage"] = penalty > 0
                ? $"Réservation annulée. Une pénalité de {penalty:0.00} € (prix de la première nuit) est due selon les conditions de l’hôtel."
                : "Réservation annulée sans frais.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["BookingMessage"] = ex.Message;
        }

        return RedirectToAction("Index", "Dashboard");
    }

    private async Task<Client> CurrentClientAsync() => await accounts.GetByIdAsync(int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!)) ?? throw new InvalidOperationException("Client introuvable.");
}
