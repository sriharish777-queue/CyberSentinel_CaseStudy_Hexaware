using System;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Entity;
using Util;

namespace Dao
{
    public class InsertAnalystDao
    {
        public int InsertAnalyst(Analyst analyst)
        {
            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = @"INSERT INTO Analyst
                (FirstName, LastName, Email)

                OUTPUT INSERTED.AnalystID

                VALUES
                (@FirstName, @LastName, @Email)";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@FirstName", analyst.FirstName);

            cmd.Parameters.AddWithValue(
                "@LastName", analyst.LastName);

            cmd.Parameters.AddWithValue(
                "@Email", analyst.Email);

            int analystId =
                Convert.ToInt32(cmd.ExecuteScalar());

            analyst.AnalystId = analystId;

            return analystId;
        }
    }
}
