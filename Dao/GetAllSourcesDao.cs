using System;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Entity;
using Util;

namespace Dao
{
    public class GetAllLogSourcesDao
    {
        public List<LogSource> GetAllLogSources()
        {
            List<LogSource> sources =
                new List<LogSource>();

            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = "SELECT * FROM LogSource";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            using SqlDataReader reader =
                cmd.ExecuteReader();

            while (reader.Read())
            {
                sources.Add(DaoMapper.ReadLogSource(reader));
            }

            return sources;
        }
    }
}