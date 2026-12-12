using System.Security.Claims;
using HotelReservation.Core.Models;
using HotelReservation.FrontOffice.Models;
using HotelReservation.Data.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelReservation.FrontOffice.Controllers;

public sealed class AdminAuthController(AdminAccountService accounts) : Controller
{
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login() => View(new LoginViewModel());

    [AllowAnonymous]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        Administrateur? admin = await accounts.AuthenticateAsync(model.Email, model.Password, HttpContext.RequestAborted);
        if (admin is null)
        {
            ModelState.AddModelError("", "Adresse e-mail ou mot de passe administrateur incorrect.");
            return View(model);
        }

        ClaimsIdentity identity = new(
        [
            new Claim(ClaimTypes.NameIdentifier, admin.IdUtilisateur.ToString()),
            new Claim(ClaimTypes.Name, $"{admin.Prenom} {admin.Nom}"),
            new Claim(ClaimTypes.Email, admin.Email),
            new Claim(ClaimTypes.Role, admin.Role.ToString())
        ], "AdminCookie");
        await HttpContext.SignInAsync("AdminCookie", new ClaimsPrincipal(identity), new AuthenticationProperties
        {
            IsPersistent = model.RememberMe
        });
        return RedirectToAction("Dashboard", "Admin");
    }

    [Authorize(AuthenticationSchemes = "AdminCookie", Roles = "Administrateur")]
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync("AdminCookie");
        return RedirectToAction(nameof(Login));
    }
}
