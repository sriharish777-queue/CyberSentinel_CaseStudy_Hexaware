using Microsoft.Data.SqlClient;

namespace Util
{
    public class DBConnection
    {
        public static SqlConnection GetConnection()
        {
            string connectionString =
                PropertyUtil.GetPropertyString();

            SqlConnection con =
                new SqlConnection(connectionString);

            return con;
        }
    }
}