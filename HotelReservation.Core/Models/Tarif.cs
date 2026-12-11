namespace HotelReservation.Core.Models
{
    public class Tarif
    {
        public int IdTarif { get; set; }
        public int IdChambre { get; set; }
        public decimal PrixParNuit { get; set; }
        public DateTime DateDebut { get; set; }
        public DateTime DateFin { get; set; }
    }
}