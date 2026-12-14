using System;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Entity;
using Util;

namespace Dao
{
    public class UpdateIncidentStatusDao
    {
        public void UpdateIncidentStatus(
            int incidentId, string status)
        {
            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = @"UPDATE Incident

                             SET Status = @Status

                             WHERE IncidentID = @IncidentId";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@Status", status);

            cmd.Parameters.AddWithValue(
                "@IncidentId", incidentId);

            cmd.ExecuteNonQuery();
        }
    }
}