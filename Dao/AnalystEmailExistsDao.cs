using System;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Entity;
using Util;

namespace Dao
{
    public class AnalystEmailExistsDao
    {
        public bool AnalystEmailExists(string email)
        {
            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = @"SELECT COUNT(*)
                             FROM Analyst
                             WHERE Email = @Email";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@Email", email);

            return Convert.ToInt32(
                cmd.ExecuteScalar()) > 0;
        }
    }
}