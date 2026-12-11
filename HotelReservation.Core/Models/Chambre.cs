using HotelReservation.Core.Enums;

namespace HotelReservation.Core.Models
{
    public class Chambre
    {
        public int IdChambre { get; set; }
        public int IdType { get; set; }
        public string Numero { get; set; } = "";
        public int Etage { get; set; }

        public StatutChambre Statut { get; set; }
            = StatutChambre.Disponible;

        public TypeChambre? TypeChambre { get; set; }
    }
}