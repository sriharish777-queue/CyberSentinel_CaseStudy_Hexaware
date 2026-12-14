using System;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Entity;
using Util;

namespace Dao
{
    public class AnalystExistsDao
    {
        public bool AnalystExists(int analystId)
        {
            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = @"SELECT COUNT(*)
                             FROM Analyst
                             WHERE AnalystID = @AnalystId";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@AnalystId", analystId);

            return Convert.ToInt32(
                cmd.ExecuteScalar()) > 0;
        }
    }
}