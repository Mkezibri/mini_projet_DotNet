using HotelReservation.Core.Enums;

namespace HotelReservation.Core.Models
{
    public class Reservation
    {
        public int IdReservation { get; set; }
        public int IdClient { get; set; }
        public int? IdEmploye { get; set; }
        public int IdChambre { get; set; }

        public DateTime DateReservation { get; set; }
            = DateTime.Now;

        public DateTime DateArrivee { get; set; }
        public DateTime DateDepart { get; set; }
        public int NombrePersonnes { get; set; }

        public StatutReservation Statut { get; set; }
            = StatutReservation.EnAttentePaiement;

        public decimal MontantTotal { get; set; }
        public decimal PrixParNuit { get; set; }
        public decimal MontantPenalite { get; set; }
        public string NumeroChambre { get; set; } = "";
        public string TypeChambre { get; set; } = "";

        public decimal CalculerMontant(decimal prixParNuit)
        {
            int nombreNuits =
                (DateDepart.Date - DateArrivee.Date).Days;

            if (nombreNuits <= 0)
            {
                throw new ArgumentException(
                    "Les dates sont invalides.");
            }

            if (prixParNuit < 0)
            {
                throw new ArgumentException(
                    "Le prix est invalide.");
            }

            MontantTotal = nombreNuits * prixParNuit;

            return MontantTotal;
        }

        public bool Chevauche(Reservation autre)
        {
            return IdChambre == autre.IdChambre
                && DateArrivee.Date < autre.DateDepart.Date
                && DateDepart.Date > autre.DateArrivee.Date;
        }
    }
}