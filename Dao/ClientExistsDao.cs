using System;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Entity;
using Util;

namespace Dao
{
    public class ClientExistsDao
    {
        public bool ClientExists(int clientId)
        {
            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = @"SELECT COUNT(*)
                             FROM Client
                             WHERE ClientID = @ClientId";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@ClientId", clientId);

            return Convert.ToInt32(
                cmd.ExecuteScalar()) > 0;
        }
    }
}