namespace HotelReservation.Core.Models
{
    public class BonReservation
    {
        public int IdBon { get; set; }
        public int IdReservation { get; set; }
        public string? CheminPdf { get; set; }
        public string? CodeQr { get; set; }

        public DateTime DateGeneration { get; set; }
            = DateTime.Now;
    }
}