using HotelReservation.Core.Enums;

namespace HotelReservation.Core.Models
{
    public abstract class Utilisateur
    {
        public int IdUtilisateur { get; set; }
        public string Nom { get; set; } = "";
        public string Prenom { get; set; } = "";
        public string Email { get; set; } = "";
        public string MotDePasseHash { get; set; } = "";
        public string? Telephone { get; set; }
        public Role Role { get; set; }
    }
}