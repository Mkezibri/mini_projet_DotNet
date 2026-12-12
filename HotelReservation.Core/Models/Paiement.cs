using HotelReservation.Core.Enums;

namespace HotelReservation.Core.Models
{
    public class Paiement
    {
        public int IdPaiement { get; set; }
        public int IdReservation { get; set; }

        public DateTime DatePaiement { get; set; }
            = DateTime.Now;

        public decimal Montant { get; set; }
        public ModePaiement ModePaiement { get; set; }

        public StatutPaiement Statut { get; set; }
            = StatutPaiement.EnAttente;

    // Propriétés pour l'affichage (non stockées en base)
    public string NumeroChambre { get; set; } = "";
    public string TypeChambre { get; set; } = "";
    }
}