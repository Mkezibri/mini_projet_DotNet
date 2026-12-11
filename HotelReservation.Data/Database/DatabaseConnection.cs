using Microsoft.Data.SqlClient;

namespace HotelReservation.Data.Database
{
    public static class DatabaseConnection
    {
        private static readonly string connectionString =
            @"Server=(localdb)\MSSQLLocalDB;
              Database=HotelReservationDB;
              Integrated Security=True;
              TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}