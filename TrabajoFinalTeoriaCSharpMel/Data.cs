using System.Configuration;
using System.Data.SqlClient;

namespace NominaConsole.Data
{
    public static class Database
    {
        public static string ConnectionString => ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}

