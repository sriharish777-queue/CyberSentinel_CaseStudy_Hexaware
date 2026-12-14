using System;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Entity;
using Util;

namespace Dao
{
    public class GetIncidentByIdDao
    {
        public Incident? GetIncidentById(int incidentId)
        {
            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = @"SELECT *
                             FROM Incident
                             WHERE IncidentID = @IncidentId";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@IncidentId", incidentId);

            using SqlDataReader reader =
                cmd.ExecuteReader();

            if (reader.Read())
            {
                return DaoMapper.ReadIncident(reader);
            }

            return null;
        }
    }
}
