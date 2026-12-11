namespace HotelReservation.Core.Models
{
    public class TypeChambre
    {
        public int IdType { get; set; }
        public string Nom { get; set; } = "";
        public string? Description { get; set; }
        public int Capacite { get; set; }
    }
}