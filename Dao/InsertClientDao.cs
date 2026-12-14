using System;
using Microsoft.Data.SqlClient;
using Entity;
using Util;

namespace Dao
{
    public class InsertClientDao
    {
        public int InsertClient(Client client)
        {
            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = @"INSERT INTO Client (CompanyName)
                             OUTPUT INSERTED.ClientID
                             VALUES (@CompanyName)";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@CompanyName", client.CompanyName);

            return Convert.ToInt32(cmd.ExecuteScalar());
        }
    }
}