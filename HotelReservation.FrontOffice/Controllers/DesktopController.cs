using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace HotelReservation.FrontOffice.Controllers;

[Authorize(Roles = "Administrateur")]
public sealed class DesktopController : Controller
{
    [HttpGet("/Desktop/Launch")]
    public IActionResult Launch()
    {
        try
        {
            // Chemin vers l'exécutable du Back-Office
            string backOfficePath = Path.Combine(
                Directory.GetCurrentDirectory(),
                "..",
                "HotelReservation.BackOffice",
                "bin",
                "Debug",
                "net10.0-windows",
                "HotelReservation.BackOffice.exe");

            // Si le fichier n'existe pas, essayer dans le répertoire de build Release
            if (!System.IO.File.Exists(backOfficePath))
            {
                backOfficePath = Path.Combine(
                    Directory.GetCurrentDirectory(),
                    "..",
                    "HotelReservation.BackOffice",
                    "bin",
                    "Release",
                    "net10.0-windows",
                    "HotelReservation.BackOffice.exe");
            }

            // Si toujours pas trouvé, essayer le chemin absolu
            if (!System.IO.File.Exists(backOfficePath))
            {
                var solutionDir = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", ".."));
                backOfficePath = Path.Combine(solutionDir, "HotelReservation.BackOffice", "bin", "Debug", "net10.0-windows", "HotelReservation.BackOffice.exe");
            }

            if (!System.IO.File.Exists(backOfficePath))
            {
                TempData["DesktopMessage"] = "L'application Back-Office n'a pas été trouvée. Assurez-vous qu'elle est compilée.";
                return RedirectToAction("Index", "Admin");
            }

            // Lancer l'application
            ProcessStartInfo startInfo = new()
            {
                FileName = backOfficePath,
                UseShellExecute = true
            };

            Process.Start(startInfo);

            TempData["DesktopMessage"] = "L'application Back-Office a été lancée avec succès.";
            return RedirectToAction("Index", "Admin");
        }
        catch (Exception ex)
        {
            TempData["DesktopError"] = $"Erreur lors du lancement : {ex.Message}";
            return RedirectToAction("Index", "Admin");
        }
    }
}
