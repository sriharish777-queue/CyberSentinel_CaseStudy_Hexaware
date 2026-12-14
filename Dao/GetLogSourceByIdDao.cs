using System;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Entity;
using Util;

namespace Dao
{
    public class GetLogSourceByIdDao
    {
        public LogSource? GetLogSourceById(int sourceId)
        {
            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = @"SELECT *
                             FROM LogSource
                             WHERE SourceID = @SourceId";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@SourceId", sourceId);

            using SqlDataReader reader =
                cmd.ExecuteReader();

            if (reader.Read())
            {
                return DaoMapper.ReadLogSource(reader);
            }

            return null;
        }
    }
}