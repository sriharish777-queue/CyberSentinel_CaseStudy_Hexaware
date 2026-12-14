using System;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Entity;
using Util;

namespace Dao
{
    public class InsertLogSourceDao
    {
        public int InsertLogSource(LogSource source)
        {
            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = @"INSERT INTO LogSource
                (ClientID, SourceName, SourceType, Status)

                OUTPUT INSERTED.SourceID

                VALUES
                (@ClientId, @SourceName,
                 @SourceType, @Status)";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@ClientId", source.ClientId);

            cmd.Parameters.AddWithValue(
                "@SourceName", source.SourceName);

            cmd.Parameters.AddWithValue(
                "@SourceType", source.SourceType);

            cmd.Parameters.AddWithValue(
                "@Status", source.Status);

            int sourceId =
                Convert.ToInt32(cmd.ExecuteScalar());

            source.SourceId = sourceId;

            return sourceId;
        }
    }
}
