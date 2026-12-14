using System;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Entity;
using Util;

namespace Dao
{
    public class GetEventsBySourceDao
    {
        public List<SecurityEvent> GetEventsBySource(
            int sourceId)
        {
            List<SecurityEvent> events =
                new List<SecurityEvent>();

            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = @"SELECT *
                             FROM SecurityEvent
                             WHERE SourceID = @SourceId
                             ORDER BY OccurredAt, EventID";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@SourceId", sourceId);

            using SqlDataReader reader =
                cmd.ExecuteReader();

            while (reader.Read())
            {
                SecurityEvent securityEvent =
                    new SecurityEvent
                    {
                        EventId =
                            Convert.ToInt64(reader["EventID"]),

                        SourceId =
                            Convert.ToInt32(reader["SourceID"]),

                        EventType =
                            reader["EventType"].ToString()!,

                        Severity =
                            reader["Severity"].ToString()!,

                        RawMessage =
                            reader["RawMessage"].ToString()!,

                        OccurredAt =
                            Convert.ToDateTime(
                                reader["OccurredAt"])
                    };

                events.Add(securityEvent);
            }

            return events;
        }
    }
}