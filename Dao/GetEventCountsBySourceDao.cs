using System;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Entity;
using Util;

namespace Dao
{
    public class GetEventCountsBySourceDao
    {
        public Dictionary<int, long> GetEventCountsBySource(DateTime? since = null)
        {
            using SqlConnection con = DBConnection.GetConnection();
            con.Open();
            using SqlCommand cmd = new SqlCommand("SELECT SourceID, COUNT_BIG(*) FROM SecurityEvent WHERE (@since IS NULL OR OccurredAt >= @since) GROUP BY SourceID", con);
            cmd.Parameters.Add("@since", System.Data.SqlDbType.DateTime2).Value = (object?)since ?? DBNull.Value;
            using var reader = cmd.ExecuteReader();
            var result = new Dictionary<int, long>();
            while (reader.Read()) result.Add(reader.GetInt32(0), reader.GetInt64(1));
            return result;
        }
    }
}