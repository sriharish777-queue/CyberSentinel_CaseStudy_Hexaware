using System;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Entity;
using Util;

namespace Dao
{
    public class GetAllIncidentsDao
    {
        public List<Incident> GetAllIncidents()
        {
            List<Incident> incidents =
                new List<Incident>();

            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = "SELECT * FROM Incident";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            using SqlDataReader reader =
                cmd.ExecuteReader();

            while (reader.Read())
            {
                incidents.Add(DaoMapper.ReadIncident(reader));
            }

            return incidents;
        }
    }
}
