using System.ComponentModel.DataAnnotations;

namespace HotelReservation.FrontOffice.Models;

public sealed class ProfileViewModel
{
    [Required] public string Nom { get; set; } = "";
    [Required] public string Prenom { get; set; } = "";
    [Required, EmailAddress] public string Email { get; set; } = "";
    public string? Telephone { get; set; }
    public string? Adresse { get; set; }
}
