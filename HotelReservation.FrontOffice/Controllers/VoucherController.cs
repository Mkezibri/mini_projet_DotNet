using HotelReservation.Core.Models;
using HotelReservation.Data.Services;
using HotelReservation.FrontOffice.Models;
using Microsoft.AspNetCore.Mvc;

namespace HotelReservation.FrontOffice.Controllers;

public sealed class VoucherController(ClientReservationService reservations) : Controller
{
    [HttpGet("/Voucher/{idReservation:int}")]
    public async Task<IActionResult> Index(int idReservation)
    {
        Reservation? reservation = await reservations.GetByIdAsync(idReservation);
        if (reservation is null)
            return NotFound();

        int nights = (reservation.DateDepart.Date - reservation.DateArrivee.Date).Days;
        return View(new VoucherViewModel
        {
            IdReservation = reservation.IdReservation,
            Reference = $"#{reservation.IdReservation}",
            Chambre = $"Chambre {reservation.NumeroChambre}",
            TypeChambre = reservation.TypeChambre,
            DateArrivee = reservation.DateArrivee,
            DateDepart = reservation.DateDepart,
            NombrePersonnes = reservation.NombrePersonnes,
            NombreNuits = nights,
            PrixParNuit = reservation.PrixParNuit,
            PrixTotal = reservation.MontantTotal,
            Statut = reservation.Statut.ToString()
        });
    }
}
