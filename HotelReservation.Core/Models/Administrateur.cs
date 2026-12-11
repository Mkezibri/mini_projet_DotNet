using HotelReservation.Core.Enums;

namespace HotelReservation.Core.Models
{
    public class Administrateur : Employe
    {
        public Administrateur()
        {
            Role = Role.Administrateur;
        }
    }
}