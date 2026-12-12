namespace HotelReservation.FrontOffice.Models;

public sealed class VoucherViewModel
{
    public int IdReservation { get; set; }
    public string Reference { get; set; } = "";
    public string Chambre { get; set; } = "";
    public string TypeChambre { get; set; } = "";
    public DateTime DateArrivee { get; set; }
    public DateTime DateDepart { get; set; }
    public int NombrePersonnes { get; set; }
    public int NombreNuits { get; set; }
    public decimal PrixParNuit { get; set; }
    public decimal PrixTotal { get; set; }
    public string Statut { get; set; } = "";
}
