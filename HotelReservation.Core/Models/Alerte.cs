using HotelReservation.Core.Enums;

namespace HotelReservation.Core.Models
{
    public class Alerte
    {
        public int IdAlerte { get; set; }
        public string Message { get; set; } = "";

        public DateTime DateAlerte { get; set; }
            = DateTime.Now;

        public TypeAlerte Type { get; set; }
        public bool EstLue { get; set; } = false;
    }
}