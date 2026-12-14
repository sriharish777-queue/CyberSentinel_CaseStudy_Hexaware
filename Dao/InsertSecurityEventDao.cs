using System;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Entity;
using Util;

namespace Dao
{
    public class InsertSecurityEventDao
    {
        public long InsertSecurityEvent(
            SecurityEvent securityEvent)
        {
            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = @"INSERT INTO SecurityEvent
                (
                    SourceID,
                    EventType,
                    Severity,
                    RawMessage,
                    OccurredAt
                )

                OUTPUT INSERTED.EventID

                VALUES
                (
                    @SourceId,
                    @EventType,
                    @Severity,
                    @RawMessage,
                    @OccurredAt
                )";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@SourceId", securityEvent.SourceId);

            cmd.Parameters.AddWithValue(
                "@EventType", securityEvent.EventType);

            cmd.Parameters.AddWithValue(
                "@Severity", securityEvent.Severity);

            cmd.Parameters.AddWithValue(
                "@RawMessage", securityEvent.RawMessage);

            cmd.Parameters.AddWithValue(
                "@OccurredAt", securityEvent.OccurredAt);

            long eventId =
                Convert.ToInt64(cmd.ExecuteScalar());

            securityEvent.EventId = eventId;

            return eventId;
        }
    }
}
