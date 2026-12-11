using HotelReservation.Core.Enums;

namespace HotelReservation.Core.Models
{
    public class Client : Utilisateur
    {
        public int IdClient { get; set; }
        public string? Adresse { get; set; }

        public DateTime DateInscription { get; set; }
            = DateTime.Today;

        public Client()
        {
            Role = Role.Client;
        }
    }
}