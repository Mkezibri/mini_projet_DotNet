using System.Security.Claims;
using HotelReservation.Core.Models;
using HotelReservation.Data.Services;
using HotelReservation.FrontOffice.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelReservation.FrontOffice.Controllers;

[Authorize(Roles = "Client")]
public sealed class DashboardController(ClientAccountService accounts, ClientReservationService reservations, NotificationService notifications) : Controller
{
    [HttpGet("/Dashboard")]
    public async Task<IActionResult> Index()
    {
        ViewData["FreeCancellationHours"] = ReservationPolicy.FreeCancellationHours;
        Client client = await CurrentClientAsync();
        var clientNotifications = (await notifications.ListerAsync())
            .Where(n => n.Destinataire.Equals(client.Email, StringComparison.OrdinalIgnoreCase))
            .ToList();
        ViewBag.Notifications = clientNotifications;
        return View(await reservations.GetByClientAsync(client));
    }

    [HttpGet("/Profile")]
    public async Task<IActionResult> Profile()
    {
        Client client = await CurrentClientAsync();
        return View(new ProfileViewModel { Nom = client.Nom, Prenom = client.Prenom, Email = client.Email, Telephone = client.Telephone, Adresse = client.Adresse });
    }

    [HttpPost("/Profile"), ValidateAntiForgeryToken]
    public async Task<IActionResult> Profile(ProfileViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        Client client = await CurrentClientAsync();
        client.Nom = model.Nom; client.Prenom = model.Prenom; client.Email = model.Email; client.Telephone = model.Telephone; client.Adresse = model.Adresse;
        try { await accounts.UpdateAsync(client); }
        catch (Exception ex) { ModelState.AddModelError("", ex.Message); return View(model); }
        return RedirectToAction(nameof(Profile));
    }

    private async Task<Client> CurrentClientAsync() => await accounts.GetByIdAsync(int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!)) ?? throw new InvalidOperationException("Client introuvable.");
}
