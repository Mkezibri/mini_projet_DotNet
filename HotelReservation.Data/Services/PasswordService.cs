namespace HotelReservation.Data.Services
{
    public static class PasswordService
    {
        public static string HacherMotDePasse(
            string motDePasse)
        {
            return BCrypt.Net.BCrypt.HashPassword(
                motDePasse, workFactor: 12);
        }

        public static bool VerifierMotDePasse(
            string motDePasse, string hash)
        {
            return BCrypt.Net.BCrypt.Verify(
                motDePasse, hash);
        }
    }
}