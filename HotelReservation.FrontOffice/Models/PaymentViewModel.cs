using System.ComponentModel.DataAnnotations;
using HotelReservation.Core.Enums;

namespace HotelReservation.FrontOffice.Models;

public sealed class PaymentViewModel
{
    public int IdReservation { get; set; }
    public decimal Amount { get; set; }
    [Required] public ModePaiement Mode { get; set; } = ModePaiement.CarteBancaire;
}
