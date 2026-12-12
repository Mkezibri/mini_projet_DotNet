using System.Security.Claims;
using HotelReservation.Core.Models;
using HotelReservation.Core.Interfaces;
using HotelReservation.Data.Services;
using HotelReservation.FrontOffice.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HotelReservation.FrontOffice.Controllers;

public sealed class AccountController(ClientAccountService accounts, IEmailQueue emailQueue) : Controller
{
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid) return View(model);
        Client? client = await accounts.AuthenticateAsync(model.Email, model.Password);
        if (client is null) { ModelState.AddModelError("", "Email ou mot de passe incorrect."); return View(model); }
        await SignInAsync(client, model.RememberMe);
        return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl! : "/Dashboard");
    }

    [HttpGet]
    public IActionResult Register(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new RegisterViewModel());
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        if (!ModelState.IsValid) return View(model);
        try
        {
            Client client = await accounts.RegisterAsync(new Client { Nom = model.Nom, Prenom = model.Prenom, Email = model.Email, Telephone = model.Telephone, Adresse = model.Adresse }, model.Password);
            await SignInAsync(client, false);
            return Url.IsLocalUrl(returnUrl) ? LocalRedirect(returnUrl!) : RedirectToAction("Index", "Home");
        }
        catch (Exception ex) { ModelState.AddModelError("", ex.Message); return View(model); }
    }

    [HttpGet] public IActionResult ForgotPassword() => View(new ForgotPasswordViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        string? token = await accounts.CreatePasswordResetTokenAsync(model.Email);
        if (token is not null)
        {
            string link = Url.Action(nameof(ResetPassword), "Account", new { token }, Request.Scheme)!;
            await emailQueue.EnqueueAsync(new EmailMessage(model.Email, "Réinitialisation de votre mot de passe", $"Utilisez ce lien pour réinitialiser votre mot de passe : {link}"));
        }
        TempData["ResetMessage"] = "Si le compte existe, un lien de réinitialisation sera envoyé à son adresse e-mail.";
        return RedirectToAction(nameof(ForgotPassword));
    }

    [HttpGet] public IActionResult ResetPassword(string token) => View(new ResetPasswordViewModel { Token = token });

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid) return View(model);
        try { await accounts.ResetPasswordAsync(model.Token, model.Password); return RedirectToAction(nameof(Login)); }
        catch (Exception ex) { ModelState.AddModelError("", ex.Message); return View(model); }
    }

    [Authorize, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout() { await HttpContext.SignOutAsync("ClientCookie"); return RedirectToAction("Index", "Home"); }

    private async Task SignInAsync(Client client, bool persistent)
    {
        ClaimsIdentity identity = new(new[] { new Claim(ClaimTypes.NameIdentifier, client.IdClient.ToString()), new Claim(ClaimTypes.Name, $"{client.Prenom} {client.Nom}"), new Claim(ClaimTypes.Email, client.Email), new Claim(ClaimTypes.Role, "Client") }, "ClientCookie");
        await HttpContext.SignInAsync("ClientCookie", new ClaimsPrincipal(identity), new AuthenticationProperties { IsPersistent = persistent });
    }
}
