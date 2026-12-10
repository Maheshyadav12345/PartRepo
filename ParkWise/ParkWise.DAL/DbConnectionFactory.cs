using System.Configuration;
using System.Data.SqlClient;

namespace ParkWise.DAL
{
    /// <summary>Creates SqlConnection objects from the "ParkWiseDB" connection string in Web.config.</summary>
    public class DbConnectionFactory
    {
        private readonly string connectionString;

        public DbConnectionFactory()
        {
            connectionString = ConfigurationManager.ConnectionStrings["ParkWiseDB"].ConnectionString;
        }

        public SqlConnection CreateConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
