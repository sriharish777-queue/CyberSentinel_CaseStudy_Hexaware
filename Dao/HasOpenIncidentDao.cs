using System;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Entity;
using Util;

namespace Dao
{
    public class HasOpenIncidentDao
    {
        public bool HasOpenIncident(
            int clientId, int ruleId)
        {
            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = @"SELECT COUNT(*)
                             FROM Incident

                             WHERE ClientID = @ClientId

                             AND RuleID = @RuleId

                             AND Status = 'Open'";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@ClientId", clientId);

            cmd.Parameters.AddWithValue(
                "@RuleId", ruleId);

            return Convert.ToInt32(
                cmd.ExecuteScalar()) > 0;
        }
    }
}
