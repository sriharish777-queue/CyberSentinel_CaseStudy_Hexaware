using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using Entity;
using Util;

namespace Dao
{
    public class GetAllSecurityEventsDao
    {
        public List<SecurityEvent> GetAllSecurityEvents()
        {
            List<SecurityEvent> events = new();

            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = @"SELECT EventID, SourceID,
                             EventType, Severity,
                             RawMessage, OccurredAt
                             FROM SecurityEvent
                             ORDER BY OccurredAt DESC,
                             EventID DESC";

            using SqlCommand cmd =
                new SqlCommand(query, con);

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