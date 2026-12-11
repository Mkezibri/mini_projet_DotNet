namespace HotelReservation.Core.Models
{
    public class ImageChambre
    {
        public int IdImage { get; set; }
        public int IdChambre { get; set; }
        public string CheminImage { get; set; } = "";
    }
}