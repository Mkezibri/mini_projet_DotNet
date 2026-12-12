using HotelReservation.Data.Services;
using HotelReservation.FrontOffice.Models;
using Microsoft.AspNetCore.Mvc;

namespace HotelReservation.FrontOffice.Controllers;

public sealed class RoomsController(ClientRoomService rooms) : Controller
{
    [HttpGet("/Rooms/Search")]
    public IActionResult Search()
    {
        return View(new SearchRoomsViewModel());
    }

    [HttpPost("/Rooms/Search"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Search(SearchRoomsViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        if (model.Arrival.Date < DateTime.Today)
        {
            ModelState.AddModelError("", "La date d'arrivée doit être aujourd'hui ou ultérieure.");
            return View(model);
        }

        if (model.Departure.Date <= model.Arrival.Date)
        {
            ModelState.AddModelError("", "La date de départ doit être postérieure à la date d'arrivée.");
            return View(model);
        }

        int totalPeople = model.Adults + model.Children;
        if (totalPeople <= 0)
        {
            ModelState.AddModelError("", "Le nombre total de personnes doit être supérieur à zéro.");
            return View(model);
        }

        IReadOnlyList<HotelReservation.Core.DTOs.ClientRoomDto> availableRooms =
            await rooms.SearchAvailableAsync(model.Arrival, model.Departure, totalPeople);

        if (!string.IsNullOrWhiteSpace(model.TypeChambre))
        {
            availableRooms = availableRooms.Where(r => r.Type.Equals(model.TypeChambre, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        if (model.MaxBudget.HasValue && model.MaxBudget.Value > 0)
        {
            availableRooms = availableRooms.Where(r => r.PrixParNuit <= model.MaxBudget.Value).ToList();
        }

        model.AvailableRooms = availableRooms;
        model.Searched = true;

        return View(model);
    }

    [HttpGet("/Rooms/{id:int}")]
    public async Task<IActionResult> Details(int id, DateTime? arrival, DateTime? departure, int people = 1, bool checkAvailability = false)
    {
        HotelReservation.Core.DTOs.ClientRoomDto? room = await rooms.GetByIdAsync(id);
        if (room is null)
            return NotFound();

        RoomDetailsViewModel model = new()
        {
            Room = room,
            Arrival = arrival ?? DateTime.Today.AddDays(1),
            Departure = departure ?? DateTime.Today.AddDays(2),
            People = Math.Clamp(people, 1, 20),
            AvailabilityChecked = checkAvailability
        };

        if (checkAvailability)
        {
            if (model.Arrival.Date < DateTime.Today)
                model.AvailabilityMessage = "La date d’arrivée doit être aujourd’hui ou ultérieure.";
            else if (model.Departure.Date <= model.Arrival.Date)
                model.AvailabilityMessage = "La date de départ doit être postérieure à la date d’arrivée.";
            else if (model.People > room.Capacite)
                model.AvailabilityMessage = $"Cette chambre peut accueillir au maximum {room.Capacite} personne(s).";
            else
            {
                IReadOnlyList<HotelReservation.Core.DTOs.ClientRoomDto> availableRooms =
                    await rooms.SearchAvailableAsync(model.Arrival, model.Departure, model.People);
                HotelReservation.Core.DTOs.ClientRoomDto? availableRoom =
                    availableRooms.FirstOrDefault(available => available.IdChambre == room.IdChambre);
                model.IsAvailable = availableRoom is not null;
                if (availableRoom is null)
                {
                    model.AvailabilityMessage = "Cette chambre n’est pas disponible pour les dates sélectionnées.";
                }
                else
                {
                    model.Room = availableRoom;
                    model.Nights = (model.Departure.Date - model.Arrival.Date).Days;
                    model.TotalPrice = model.Nights * availableRoom.PrixParNuit;
                }
            }
        }

        return View(model);
    }
}
