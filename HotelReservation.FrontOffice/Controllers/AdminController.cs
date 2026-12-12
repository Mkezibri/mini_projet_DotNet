using HotelReservation.Core.DTOs;
using HotelReservation.Core.Interfaces;
using HotelReservation.Data.Services;
using HotelReservation.FrontOffice.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelReservation.FrontOffice.Controllers;

[Authorize(AuthenticationSchemes = "AdminCookie", Roles = "Administrateur")]
public sealed class AdminController(
    IDashboardService dashboard,
    AlertService alerts,
    RoomManagementService rooms) : Controller
{
    [HttpGet]
    public IActionResult Index() => RedirectToAction(nameof(Dashboard));

    [HttpGet]
    public async Task<IActionResult> Dashboard()
    {
        await alerts.DetecterEtCreerAsync(DateTime.Today, HttpContext.RequestAborted);
        return View(new AdminDashboardViewModel
        {
            Statistiques = await dashboard.ChargerAsync(HttpContext.RequestAborted),
            Alertes = await alerts.ListerAsync(HttpContext.RequestAborted)
        });
    }

    [HttpGet]
    public async Task<IActionResult> Statistics()
    {
        return Json(await dashboard.ChargerAsync(HttpContext.RequestAborted));
    }

    [HttpGet]
    public async Task<IActionResult> Rooms()
    {
        return View(new AdminRoomsViewModel
        {
            Chambres = await rooms.GetAllAsync(HttpContext.RequestAborted)
        });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateRoom(AdminRoomInputModel model)
    {
        if (!ModelState.IsValid)
            return RoomError("Vérifiez les informations saisies pour la chambre.");

        try
        {
            await rooms.AddAsync(ToInput(model), HttpContext.RequestAborted);
            TempData["AdminMessage"] = "La chambre a été ajoutée.";
        }
        catch (ArgumentException ex)
        {
            TempData["AdminError"] = ex.Message;
        }
        catch (InvalidOperationException ex)
        {
            TempData["AdminError"] = ex.Message;
        }
        return RedirectToAction(nameof(Rooms));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> UpdateRoom(AdminRoomInputModel model)
    {
        if (!ModelState.IsValid || model.IdChambre <= 0)
            return RoomError("Vérifiez les informations saisies pour la chambre.");

        try
        {
            await rooms.UpdateAsync(ToInput(model), HttpContext.RequestAborted);
            TempData["AdminMessage"] = "Les informations de la chambre ont été mises à jour.";
        }
        catch (ArgumentException ex)
        {
            TempData["AdminError"] = ex.Message;
        }
        catch (InvalidOperationException ex)
        {
            TempData["AdminError"] = ex.Message;
        }
        return RedirectToAction(nameof(Rooms));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteRoom(int id)
    {
        try
        {
            await rooms.DeleteAsync(id, HttpContext.RequestAborted);
            TempData["AdminMessage"] = "La chambre a été supprimée.";
        }
        catch (InvalidOperationException ex)
        {
            TempData["AdminError"] = ex.Message;
        }
        return RedirectToAction(nameof(Rooms));
    }

    private IActionResult RoomError(string message)
    {
        TempData["AdminError"] = message;
        return RedirectToAction(nameof(Rooms));
    }

    private static RoomManagementInput ToInput(AdminRoomInputModel model) => new()
    {
        IdChambre = model.IdChambre,
        Numero = model.Numero,
        Type = model.Type,
        Etage = model.Etage,
        Capacite = model.Capacite,
        PrixParNuit = model.PrixParNuit,
        Description = model.Description,
        Equipements = model.Equipements,
        EnMaintenance = model.EnMaintenance
    };
}
