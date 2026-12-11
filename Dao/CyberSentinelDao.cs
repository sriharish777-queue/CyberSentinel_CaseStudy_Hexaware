using System;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Entity;
using Util;

namespace Dao
{
    public class CyberSentinelDao : ICyberSentinelDao
    {
        // =====================================
        // CLIENT OPERATIONS
        // =====================================

        public List<Client> GetAllClients()
        {
            List<Client> clients = new List<Client>();

            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = "SELECT * FROM Client";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            using SqlDataReader reader =
                cmd.ExecuteReader();

            while (reader.Read())
            {
                Client client = new Client
                {
                    ClientId =
                        Convert.ToInt32(reader["ClientID"]),

                    CompanyName =
                        reader["CompanyName"].ToString()!
                };

                clients.Add(client);
            }

            return clients;
        }


        public bool ClientExists(int clientId)
        {
            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = @"SELECT COUNT(*)
                             FROM Client
                             WHERE ClientID = @ClientId";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@ClientId", clientId);

            return Convert.ToInt32(
                cmd.ExecuteScalar()) > 0;
        }


        // =====================================
        // ANALYST OPERATIONS
        // =====================================

        public int InsertAnalyst(Analyst analyst)
        {
            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = @"INSERT INTO Analyst
                (FirstName, LastName, Email)

                OUTPUT INSERTED.AnalystID

                VALUES
                (@FirstName, @LastName, @Email)";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@FirstName", analyst.FirstName);

            cmd.Parameters.AddWithValue(
                "@LastName", analyst.LastName);

            cmd.Parameters.AddWithValue(
                "@Email", analyst.Email);

            int analystId =
                Convert.ToInt32(cmd.ExecuteScalar());

            analyst.AnalystId = analystId;

            return analystId;
        }


        public List<Analyst> GetAllAnalysts()
        {
            List<Analyst> analysts =
                new List<Analyst>();

            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = "SELECT * FROM Analyst";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            using SqlDataReader reader =
                cmd.ExecuteReader();

            while (reader.Read())
            {
                Analyst analyst = new Analyst
                {
                    AnalystId =
                        Convert.ToInt32(reader["AnalystID"]),

                    FirstName =
                        reader["FirstName"].ToString()!,

                    LastName =
                        reader["LastName"].ToString()!,

                    Email =
                        reader["Email"].ToString()!
                };

                analysts.Add(analyst);
            }

            return analysts;
        }


        public bool AnalystExists(int analystId)
        {
            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = @"SELECT COUNT(*)
                             FROM Analyst
                             WHERE AnalystID = @AnalystId";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@AnalystId", analystId);

            return Convert.ToInt32(
                cmd.ExecuteScalar()) > 0;
        }


        public bool AnalystEmailExists(string email)
        {
            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = @"SELECT COUNT(*)
                             FROM Analyst
                             WHERE Email = @Email";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@Email", email);

            return Convert.ToInt32(
                cmd.ExecuteScalar()) > 0;
        }


        // =====================================
        // LOG SOURCE OPERATIONS
        // =====================================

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
                return ReadLogSource(reader);
            }

            return null;
        }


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
                sources.Add(ReadLogSource(reader));
            }

            return sources;
        }


        public void UpdateLogSourceStatus(
            int sourceId, string status)
        {
            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = @"UPDATE LogSource
                             SET Status = @Status
                             WHERE SourceID = @SourceId";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@Status", status);

            cmd.Parameters.AddWithValue(
                "@SourceId", sourceId);

            cmd.ExecuteNonQuery();
        }


        // =====================================
        // CORRELATION RULE OPERATIONS
        // =====================================

        public bool CorrelationRuleExists(int ruleId)
        {
            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = @"SELECT COUNT(*)
                             FROM CorrelationRule
                             WHERE RuleID = @RuleId";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@RuleId", ruleId);

            return Convert.ToInt32(
                cmd.ExecuteScalar()) > 0;
        }


        public void SaveCorrelationRule(
            CorrelationRule rule)
        {
            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = @"

                IF EXISTS
                (
                    SELECT 1
                    FROM CorrelationRule
                    WHERE RuleID = @RuleId
                )
                BEGIN

                    UPDATE CorrelationRule

                    SET RuleName = @RuleName,
                        PatternDescription = @Description,
                        WindowSeconds = @WindowSeconds,
                        Active = @Active,
                        RuleType = @RuleType,
                        EventType = @EventType,
                        ThresholdCount = @ThresholdCount,
                        EventSequence = @EventSequence

                    WHERE RuleID = @RuleId;

                    SELECT @RuleId;

                END

                ELSE
                BEGIN

                    INSERT INTO CorrelationRule
                    (
                        RuleName,
                        PatternDescription,
                        WindowSeconds,
                        Active,
                        RuleType,
                        EventType,
                        ThresholdCount,
                        EventSequence
                    )

                    OUTPUT INSERTED.RuleID

                    VALUES
                    (
                        @RuleName,
                        @Description,
                        @WindowSeconds,
                        @Active,
                        @RuleType,
                        @EventType,
                        @ThresholdCount,
                        @EventSequence
                    );

                END";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@RuleId", rule.RuleId);

            cmd.Parameters.AddWithValue(
                "@RuleName", rule.RuleName);

            cmd.Parameters.AddWithValue(
                "@Description", rule.PatternDescription);

            cmd.Parameters.AddWithValue(
                "@WindowSeconds", rule.WindowSeconds);

            cmd.Parameters.AddWithValue(
                "@Active", rule.Active);

            if (rule is ThresholdRule thresholdRule)
            {
                cmd.Parameters.AddWithValue(
                    "@RuleType", "Threshold");

                cmd.Parameters.AddWithValue(
                    "@EventType", thresholdRule.EventType);

                cmd.Parameters.AddWithValue(
                    "@ThresholdCount",
                    thresholdRule.Threshold);

                cmd.Parameters.AddWithValue(
                    "@EventSequence", DBNull.Value);
            }

            else if (rule is SequenceRule sequenceRule)
            {
                cmd.Parameters.AddWithValue(
                    "@RuleType", "Sequence");

                cmd.Parameters.AddWithValue(
                    "@EventType", DBNull.Value);

                cmd.Parameters.AddWithValue(
                    "@ThresholdCount", DBNull.Value);

                string sequence = JsonSerializer.Serialize(
                    sequenceRule.EventSequence);

                cmd.Parameters.AddWithValue(
                    "@EventSequence", sequence);
            }

            else
            {
                throw new NotSupportedException(
                    "Unsupported correlation rule type");
            }

            rule.RuleId =
                Convert.ToInt32(cmd.ExecuteScalar());
        }


        public List<CorrelationRule>
            GetAllCorrelationRules()
        {
            List<CorrelationRule> rules =
                new List<CorrelationRule>();

            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query =
                "SELECT * FROM CorrelationRule";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            using SqlDataReader reader =
                cmd.ExecuteReader();

            while (reader.Read())
            {
                int ruleId =
                    Convert.ToInt32(reader["RuleID"]);

                string ruleName =
                    reader["RuleName"].ToString()!;

                string description =
                    reader["PatternDescription"].ToString()!;

                int windowSeconds =
                    Convert.ToInt32(reader["WindowSeconds"]);

                bool active =
                    Convert.ToBoolean(reader["Active"]);

                string ruleType =
                    reader["RuleType"].ToString()!;

                if (ruleType == "Threshold")
                {
                    string eventType =
                        reader["EventType"].ToString()!;

                    int thresholdCount =
                        Convert.ToInt32(
                            reader["ThresholdCount"]);

                    ThresholdRule rule =
                        new ThresholdRule(
                            ruleId,
                            ruleName,
                            description,
                            windowSeconds,
                            active,
                            eventType,
                            thresholdCount);

                    rules.Add(rule);
                }

                else if (ruleType == "Sequence")
                {
                    string sequence =
                        reader["EventSequence"].ToString()!;

                    List<string> eventSequence =
                        JsonSerializer.Deserialize<List<string>>(
                            sequence)
                        ?? throw new InvalidOperationException(
                            "Invalid event sequence");

                    SequenceRule rule =
                        new SequenceRule(
                            ruleId,
                            ruleName,
                            description,
                            windowSeconds,
                            active,
                            eventSequence);

                    rules.Add(rule);
                }

                else
                {
                    throw new InvalidOperationException(
                        $"Rule {ruleId} has missing or invalid rule type");
                }
            }

            return rules;
        }


        // =====================================
        // SECURITY EVENT OPERATIONS
        // =====================================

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


        // One parameterized SQL batch, with a transaction and generated IDs.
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


        // =====================================
        // INCIDENT OPERATIONS
        // =====================================

        public int InsertIncident(Incident incident)
        {
            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = @"INSERT INTO Incident
                (
                    ClientID,
                    RuleID,
                    Severity,
                    RaisedAt,
                    Status,
                    AssignedAnalystID
                )

                OUTPUT INSERTED.IncidentID

                VALUES
                (
                    @ClientId,
                    @RuleId,
                    @Severity,
                    @RaisedAt,
                    @Status,
                    @AssignedAnalystId
                )";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@ClientId", incident.ClientId);

            cmd.Parameters.AddWithValue(
                "@RuleId", incident.RuleId);

            cmd.Parameters.AddWithValue(
                "@Severity", incident.Severity);

            cmd.Parameters.AddWithValue(
                "@RaisedAt", incident.RaisedAt);

            cmd.Parameters.AddWithValue(
                "@Status", incident.Status);

            cmd.Parameters.AddWithValue(
                "@AssignedAnalystId",
                (object?)incident.AssignedAnalystId
                ?? DBNull.Value);

            int incidentId =
                Convert.ToInt32(cmd.ExecuteScalar());

            incident.IncidentId = incidentId;

            return incidentId;
        }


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
                return ReadIncident(reader);
            }

            return null;
        }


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
                incidents.Add(ReadIncident(reader));
            }

            return incidents;
        }


        public bool HasOpenIncident(
            int clientId, int ruleId)
        {
            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = @"SELECT COUNT(*)
                             FROM Incident

                             WHERE ClientID = @ClientId

                             AND RuleID = @RuleId

                             AND Status = 'Open'";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@ClientId", clientId);

            cmd.Parameters.AddWithValue(
                "@RuleId", ruleId);

            return Convert.ToInt32(
                cmd.ExecuteScalar()) > 0;
        }


        public void UpdateAssignedAnalyst(
            int incidentId, int analystId)
        {
            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = @"UPDATE Incident

                             SET AssignedAnalystID = @AnalystId, Status = 'Assigned'

                             WHERE IncidentID = @IncidentId AND Status <> 'Closed'";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@IncidentId", incidentId);

            cmd.Parameters.AddWithValue(
                "@AnalystId", analystId);

            cmd.ExecuteNonQuery();
        }


        public void UpdateIncidentStatus(
            int incidentId, string status)
        {
            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = @"UPDATE Incident

                             SET Status = @Status

                             WHERE IncidentID = @IncidentId";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@Status", status);

            cmd.Parameters.AddWithValue(
                "@IncidentId", incidentId);

            cmd.ExecuteNonQuery();
        }


        // =====================================
        // PRIVATE DATA MAPPING METHODS
        // =====================================

        private LogSource ReadLogSource(
            SqlDataReader reader)
        {
            return new LogSource
            {
                SourceId =
                    Convert.ToInt32(reader["SourceID"]),

                ClientId =
                    Convert.ToInt32(reader["ClientID"]),

                SourceName =
                    reader["SourceName"].ToString()!,

                SourceType =
                    reader["SourceType"].ToString()!,

                Status =
                    reader["Status"].ToString()!
            };
        }


        private Incident ReadIncident(
            SqlDataReader reader)
        {
            return new Incident
            {
                IncidentId =
                    Convert.ToInt32(reader["IncidentID"]),

                ClientId =
                    Convert.ToInt32(reader["ClientID"]),

                RuleId =
                    Convert.ToInt32(reader["RuleID"]),

                Severity =
                    reader["Severity"].ToString()!,

                RaisedAt =
                    Convert.ToDateTime(reader["RaisedAt"]),

                Status =
                    reader["Status"].ToString()!,

                AssignedAnalystId =
                    reader["AssignedAnalystID"] == DBNull.Value

                    ? null

                    : Convert.ToInt32(
                        reader["AssignedAnalystID"])
            };
        }
    }
}