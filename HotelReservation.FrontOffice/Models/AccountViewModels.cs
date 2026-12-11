using System.ComponentModel.DataAnnotations;

namespace HotelReservation.FrontOffice.Models;

public sealed class LoginViewModel
{
    [Required, EmailAddress] public string Email { get; set; } = "";
    [Required, DataType(DataType.Password)] public string Password { get; set; } = "";
    public bool RememberMe { get; set; }
}

public sealed class RegisterViewModel
{
    [Required] public string Nom { get; set; } = "";
    [Required] public string Prenom { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    public string? Telephone { get; set; }
    public string? Adresse { get; set; }
    [Required, DataType(DataType.Password), MinLength(8)] public string Password { get; set; } = "";
    [Required, DataType(DataType.Password), Compare(nameof(Password))] public string ConfirmPassword { get; set; } = "";
}

public sealed class ForgotPasswordViewModel
{
    [Required, EmailAddress] public string Email { get; set; } = "";
}

public sealed class ResetPasswordViewModel
{
    [Required] public string Token { get; set; } = "";
    [Required, MinLength(8), DataType(DataType.Password)] public string Password { get; set; } = "";
    [Required, Compare(nameof(Password)), DataType(DataType.Password)] public string ConfirmPassword { get; set; } = "";
}
