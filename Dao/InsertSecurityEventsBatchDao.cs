using System;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Entity;
using Util;

namespace Dao
{
    public class InsertSecurityEventsBatchDao
    {
        public void InsertSecurityEventsBatch(List<SecurityEvent> events)
        {
            if (events.Count == 0) return;
            if (events.Count > 100) throw new ArgumentException("Maximum batch size is 100");
            using SqlConnection con = DBConnection.GetConnection();
            con.Open();
            using SqlTransaction tx = con.BeginTransaction();
            using SqlCommand cmd = new SqlCommand("", con, tx);
            var sql = new System.Text.StringBuilder();
            for (int i = 0; i < events.Count; i++)
            {
                var e = events[i];
                sql.Append($"INSERT INTO SecurityEvent (SourceID, EventType, Severity, RawMessage, OccurredAt) OUTPUT INSERTED.EventID VALUES (@s{i}, @t{i}, @v{i}, @m{i}, @d{i});");
                cmd.Parameters.AddWithValue($"@s{i}", e.SourceId);
                cmd.Parameters.AddWithValue($"@t{i}", e.EventType);
                cmd.Parameters.AddWithValue($"@v{i}", e.Severity);
                cmd.Parameters.AddWithValue($"@m{i}", e.RawMessage);
                cmd.Parameters.Add($"@d{i}", System.Data.SqlDbType.DateTime2).Value = e.OccurredAt;
            }
            cmd.CommandText = sql.ToString();
            var ids = new List<long>();
            using (var reader = cmd.ExecuteReader())
            {
                do { while (reader.Read()) ids.Add(Convert.ToInt64(reader.GetValue(0))); }
                while (reader.NextResult());
            }
            if (ids.Count != events.Count) throw new InvalidOperationException("Unexpected batch result");
            tx.Commit();
            for (int i = 0; i < events.Count; i++) events[i].EventId = ids[i];
        }
    }
}
