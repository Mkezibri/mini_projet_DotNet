using System.Security.Claims;
using HotelReservation.Core.Enums;
using HotelReservation.Core.Models;
using HotelReservation.Data.Services;
using HotelReservation.FrontOffice.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelReservation.FrontOffice.Controllers;

[Authorize(Roles = "Client")]
public sealed class PaymentController(ClientAccountService accounts, ClientReservationService reservations, ClientPaymentService payments) : Controller
{
    [HttpGet("/Payment/{idReservation:int}")]
    public async Task<IActionResult> Pay(int idReservation)
    {
        Reservation reservation = (await reservations.GetByClientAsync(await CurrentClientAsync())).FirstOrDefault(r => r.IdReservation == idReservation) ?? throw new InvalidOperationException("Réservation introuvable.");
        if (reservation.Statut != StatutReservation.EnAttentePaiement)
            return RedirectToAction("Index", "Dashboard");
        return View(new PaymentViewModel { IdReservation = reservation.IdReservation, Amount = reservation.MontantTotal });
    }

    [HttpPost("/Payment/{idReservation:int}"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Pay(int idReservation, PaymentViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        Reservation reservation = (await reservations.GetByClientAsync(await CurrentClientAsync())).FirstOrDefault(r => r.IdReservation == idReservation) ?? throw new InvalidOperationException("Réservation introuvable.");
        if (reservation.Statut != StatutReservation.EnAttentePaiement)
        {
            ModelState.AddModelError("", "Cette réservation n'est plus en attente de paiement.");
            return View(model);
        }
        await payments.CreatePendingAsync(reservation.IdReservation, reservation.MontantTotal, model.Mode);
        TempData["PaymentMessage"] = "Votre demande de paiement a été enregistrée et est en attente de validation.";
        return RedirectToAction("Index", "Dashboard");
    }

    private async Task<Client> CurrentClientAsync() => await accounts.GetByIdAsync(int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!)) ?? throw new InvalidOperationException("Client introuvable.");
}
