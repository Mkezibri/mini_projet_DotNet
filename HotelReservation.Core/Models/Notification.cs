using HotelReservation.Core.Enums;

namespace HotelReservation.Core.Models
{
    public class Notification
    {
        public int IdNotification { get; set; }
        public int IdReservation { get; set; }
        public string Destinataire { get; set; } = "";
        public string Sujet { get; set; } = "";
        public string Contenu { get; set; } = "";
        public DateTime? DateEnvoi { get; set; }

        public StatutNotification Statut { get; set; }
            = StatutNotification.EnAttente;
    }
}