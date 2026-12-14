using System;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Entity;
using Util;

namespace Dao
{
    public class UpdateLogSourceStatusDao
    {
        public void UpdateLogSourceStatus(
            int sourceId, string status)
        {
            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = @"UPDATE LogSource
                             SET Status = @Status
                             WHERE SourceID = @SourceId";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@Status", status);

            cmd.Parameters.AddWithValue(
                "@SourceId", sourceId);

            cmd.ExecuteNonQuery();
        }
    }
}