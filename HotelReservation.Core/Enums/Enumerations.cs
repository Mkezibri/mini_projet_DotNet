namespace HotelReservation.Core.Enums
{
    public enum Role
    {
        Client,
        Employe,
        Administrateur
    }

    public enum StatutChambre
    {
        Disponible,
        Occupee,
        Maintenance
    }

    public enum StatutReservation
    {
        EnAttentePaiement,
        Confirmee,
        Annulee,
        Terminee
    }

    public enum ModePaiement
    {
        CarteBancaire,
        Especes,
        Virement
    }

    public enum StatutPaiement
    {
        EnAttente,
        Paye,
        Refuse,
        Rembourse
    }

    public enum StatutNotification
    {
        EnAttente,
        Envoyee,
        Echec
    }

    public enum TypeAlerte
    {
        Disponibilite,
        Paiement,
        Reservation
    }
}