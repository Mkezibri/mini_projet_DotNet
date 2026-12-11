using HotelReservation.Core.Enums;

namespace HotelReservation.Core.Models
{
    public class Employe : Utilisateur
    {
        public int IdEmploye { get; set; }
        public string Matricule { get; set; } = "";
        public string Poste { get; set; } = "";

        public Employe()
        {
            Role = Role.Employe;
        }
    }
}