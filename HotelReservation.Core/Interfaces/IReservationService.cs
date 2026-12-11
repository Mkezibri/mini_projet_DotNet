using HotelReservation.Core.Models;

namespace HotelReservation.Core.Interfaces
{
    public interface IReservationService
    {
        bool VerifierDisponibilite(
            int idChambre,
            DateTime dateArrivee,
            DateTime dateDepart);

        Reservation CreerReservation(
            Reservation reservation);

        List<Reservation> GetAll();

        List<Reservation> GetByClient(int idClient);
    }
}