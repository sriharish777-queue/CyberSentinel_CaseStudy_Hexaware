using System;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Entity;
using Util;

namespace Dao
{
    public class InsertIncidentDao
    {
        public int InsertIncident(Incident incident)
        {
            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = @"INSERT INTO Incident
                (
                    ClientID,
                    RuleID,
                    Severity,
                    RaisedAt,
                    Status,
                    AssignedAnalystID
                )

                OUTPUT INSERTED.IncidentID

                VALUES
                (
                    @ClientId,
                    @RuleId,
                    @Severity,
                    @RaisedAt,
                    @Status,
                    @AssignedAnalystId
                )";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@ClientId", incident.ClientId);

            cmd.Parameters.AddWithValue(
                "@RuleId", incident.RuleId);

            cmd.Parameters.AddWithValue(
                "@Severity", incident.Severity);

            cmd.Parameters.AddWithValue(
                "@RaisedAt", incident.RaisedAt);

            cmd.Parameters.AddWithValue(
                "@Status", incident.Status);

            cmd.Parameters.AddWithValue(
                "@AssignedAnalystId",
                (object?)incident.AssignedAnalystId
                ?? DBNull.Value);

            int incidentId =
                Convert.ToInt32(cmd.ExecuteScalar());

            incident.IncidentId = incidentId;

            return incidentId;
        }
    }
}