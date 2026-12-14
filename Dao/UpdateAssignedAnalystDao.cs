using System;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Entity;
using Util;

namespace Dao
{
    public class UpdateAssignedAnalystDao
    {
        public void UpdateAssignedAnalyst(
            int incidentId, int analystId)
        {
            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = @"UPDATE Incident

                             SET AssignedAnalystID = @AnalystId, Status = 'Assigned'

                             WHERE IncidentID = @IncidentId AND Status <> 'Closed'";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@IncidentId", incidentId);

            cmd.Parameters.AddWithValue(
                "@AnalystId", analystId);

            cmd.ExecuteNonQuery();
        }
    }
}
