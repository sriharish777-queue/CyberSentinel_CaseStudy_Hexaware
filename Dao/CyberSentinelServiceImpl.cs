using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Microsoft.Data.SqlClient;
using Entity;
using Exceptions;
using Util;

namespace Dao
{
    public class CyberSentinelServiceImpl
        : ICyberSentinelService
    {
        // ==========================================
        // IN-MEMORY CORRELATION STATE
        // ==========================================

        private readonly Dictionary<int, List<SecurityEvent>>
            sourceEvents = new();

        private readonly Dictionary<(int, int), long>
            lastMatchedEvents = new();

        private readonly object syncLock = new();

        // ==========================================
        // TASK 1: REGISTER LOG SOURCE
        // ==========================================

        public void RegisterLogSource(LogSource source)
        {
            lock (syncLock)
            {
                using SqlConnection con =
                    DBConnection.GetConnection();

                con.Open();

                string query = @"INSERT INTO LogSource
                    (ClientID, SourceName, SourceType, Status)
                    OUTPUT INSERTED.SourceID
                    VALUES
                    (@ClientID, @SourceName, @SourceType, @Status)";

                using SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@ClientID", source.ClientId);

                cmd.Parameters.AddWithValue(
                    "@SourceName", source.SourceName);

                cmd.Parameters.AddWithValue(
                    "@SourceType", source.SourceType);

                cmd.Parameters.AddWithValue(
                    "@Status", source.Status);

                int sourceId = Convert.ToInt32(
                    cmd.ExecuteScalar());

                sourceEvents[sourceId] =
                    new List<SecurityEvent>();

                Console.WriteLine(
                    $"Log source registered. ID: {sourceId}");
            }
        }

        // ==========================================
        // TASK 2: UPDATE CORRELATION RULE
        // ==========================================

        public void UpdateCorrelationRule(
            CorrelationRule rule)
        {
            lock (syncLock)
            {
                using SqlConnection con =
                    DBConnection.GetConnection();

                con.Open();

                string ruleType;
                string? eventType = null;
                int? threshold = null;
                string? eventSequence = null;

                if (rule is ThresholdRule tr)
                {
                    ruleType = "Threshold";
                    eventType = tr.EventType;
                    threshold = tr.Threshold;
                }
                else if (rule is SequenceRule sr)
                {
                    ruleType = "Sequence";

                    eventSequence =
                        JsonSerializer.Serialize(
                            sr.EventSequence);
                }
                else
                {
                    throw new ArgumentException(
                        "Invalid correlation rule type");
                }

                string query = @"
                    IF EXISTS
                    (
                        SELECT 1 FROM CorrelationRule
                        WHERE RuleID = @RuleID
                    )
                    BEGIN
                        UPDATE CorrelationRule
                        SET RuleName = @RuleName,
                            PatternDescription = @Description,
                            WindowSeconds = @WindowSeconds,
                            Active = @Active,
                            RuleType = @RuleType,
                            EventType = @EventType,
                            Threshold = @Threshold,
                            EventSequence = @EventSequence
                        WHERE RuleID = @RuleID;

                        SELECT @RuleID;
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
                            Threshold,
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
                            @Threshold,
                            @EventSequence
                        );
                    END";

                using SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@RuleID", rule.RuleId);

                cmd.Parameters.AddWithValue(
                    "@RuleName", rule.RuleName);

                cmd.Parameters.AddWithValue(
                    "@Description", rule.PatternDescription);

                cmd.Parameters.AddWithValue(
                    "@WindowSeconds", rule.WindowSeconds);

                cmd.Parameters.AddWithValue(
                    "@Active", rule.Active);

                cmd.Parameters.AddWithValue(
                    "@RuleType", ruleType);

                cmd.Parameters.AddWithValue(
                    "@EventType",
                    (object?)eventType ?? DBNull.Value);

                cmd.Parameters.AddWithValue(
                    "@Threshold",
                    (object?)threshold ?? DBNull.Value);

                cmd.Parameters.AddWithValue(
                    "@EventSequence",
                    (object?)eventSequence ?? DBNull.Value);

                int ruleId = Convert.ToInt32(
                    cmd.ExecuteScalar());

                foreach (var key in lastMatchedEvents.Keys
                    .Where(k => k.Item2 == ruleId)
                    .ToList())
                {
                    lastMatchedEvents.Remove(key);
                }

                // Reload recent events if rule windows change.
                sourceEvents.Clear();

                Console.WriteLine(
                    $"Correlation rule saved. ID: {ruleId}");
            }
        }

        // ==========================================
        // TASK 3: INGEST SECURITY EVENT
        // ==========================================

        public void IngestEvent(
            int sourceId,
            string eventType,
            string severity,
            string rawMessage,
            DateTime occurredAt)
        {
            lock (syncLock)
            {
                LogSource source = FindSource(sourceId);

                if (source.Status == "Offline")
                {
                    throw new LogSourceOfflineException(
                        "Log source is offline");
                }

                // Validate using the entity constructor.
                // Actual ID will be generated by SQL Server.

                SecurityEvent validatedEvent =
                    new SecurityEvent(
                        1L,
                        sourceId,
                        eventType,
                        severity,
                        rawMessage,
                        occurredAt);

                long eventId;

                using (SqlConnection con =
                    DBConnection.GetConnection())
                {
                    con.Open();

                    string query = @"
                        INSERT INTO SecurityEvent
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
                            @SourceID,
                            @EventType,
                            @Severity,
                            @RawMessage,
                            @OccurredAt
                        )";

                    using SqlCommand cmd =
                        new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue(
                        "@SourceID", validatedEvent.SourceId);

                    cmd.Parameters.AddWithValue(
                        "@EventType", validatedEvent.EventType);

                    cmd.Parameters.AddWithValue(
                        "@Severity", validatedEvent.Severity);

                    cmd.Parameters.AddWithValue(
                        "@RawMessage", validatedEvent.RawMessage);

                    cmd.Parameters.Add(
                        "@OccurredAt",
                        System.Data.SqlDbType.DateTime2)
                        .Value = validatedEvent.OccurredAt;

                    eventId = Convert.ToInt64(
                        cmd.ExecuteScalar());
                }

                SecurityEvent securityEvent =
                    new SecurityEvent(
                        eventId,
                        sourceId,
                        eventType,
                        severity,
                        rawMessage,
                        occurredAt);

                // Maintain incremental state.

                if (sourceEvents.ContainsKey(sourceId))
                {
                    sourceEvents[sourceId].Add(securityEvent);
                }

                EvaluateCorrelation(sourceId);
            }
        }

        // ==========================================
        // TASK 4: EVALUATE CORRELATION
        // ==========================================

        public void EvaluateCorrelation(int sourceId)
        {
            lock (syncLock)
            {
                LogSource source = FindSource(sourceId);

                if (source.Status == "Offline")
                {
                    throw new LogSourceOfflineException(
                        "Log source is offline");
                }

                if (IsSuppressed(sourceId))
                {
                    // Force recovery of recent events later.
                    sourceEvents.Remove(sourceId);
                    return;
                }

                List<CorrelationRule> activeRules =
                    GetAllRules()
                        .Where(r => r.Active)
                        .ToList();

                if (activeRules.Count == 0)
                {
                    sourceEvents.Remove(sourceId);
                    return;
                }

                int maximumWindow = activeRules.Max(
                    r => r.WindowSeconds);

                // Load recent events from SQL Server
                // when the source is evaluated initially.

                if (!sourceEvents.ContainsKey(sourceId))
                {
                    sourceEvents[sourceId] =
                        LoadRecentEvents(
                            sourceId, maximumWindow);
                }

                List<SecurityEvent> events =
                    sourceEvents[sourceId];

                if (events.Count == 0)
                {
                    return;
                }

                SecurityEvent latest = events
                    .OrderByDescending(e => e.OccurredAt)
                    .ThenByDescending(e => e.EventId)
                    .First();

                DateTime earliestTime =
                    latest.OccurredAt.AddSeconds(
                        -maximumWindow);

                // Remove expired events from memory.
                // Historical records remain in SQL Server.

                events.RemoveAll(
                    e => e.OccurredAt < earliestTime);

                foreach (CorrelationRule rule in activeRules)
                {
                    DateTime startTime =
                        latest.OccurredAt.AddSeconds(
                            -rule.WindowSeconds);

                    List<SecurityEvent> recentEvents =
                        events.Where(e =>
                            e.OccurredAt >= startTime &&
                            e.OccurredAt <= latest.OccurredAt)
                        .ToList();

                    // Polymorphism:
                    // ThresholdRule or SequenceRule Evaluate()

                    if (rule.Evaluate(recentEvents))
                    {
                        var key = (sourceId, rule.RuleId);

                        if (lastMatchedEvents.TryGetValue(
                            key, out long previousEventId)
                            &&
                            previousEventId == latest.EventId)
                        {
                            continue;
                        }

                        bool alreadyOpen =
                            HasOpenIncident(
                                source.ClientId,
                                rule.RuleId);

                        if (!alreadyOpen)
                        {
                            RaiseIncident(
                                source.ClientId,
                                rule.RuleId,
                                latest.Severity);
                        }

                        lastMatchedEvents[key] =
                            latest.EventId;
                    }
                }
            }
        }

        // ==========================================
        // TASK 5: RAISE INCIDENT
        // ==========================================

        public void RaiseIncident(
            int clientId,
            int ruleId,
            string severity)
        {
            lock (syncLock)
            {
                Incident validatedIncident =
                    new Incident(
                        1,
                        clientId,
                        ruleId,
                        severity,
                        DateTime.UtcNow);

                using SqlConnection con =
                    DBConnection.GetConnection();

                con.Open();

                string query = @"
                    INSERT INTO Incident
                    (
                        ClientID,
                        RuleID,
                        Severity,
                        RaisedAt,
                        Status
                    )
                    OUTPUT INSERTED.IncidentID
                    VALUES
                    (
                        @ClientID,
                        @RuleID,
                        @Severity,
                        @RaisedAt,
                        'Open'
                    )";

                using SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@ClientID", clientId);

                cmd.Parameters.AddWithValue(
                    "@RuleID", ruleId);

                cmd.Parameters.AddWithValue(
                    "@Severity", validatedIncident.Severity);

                cmd.Parameters.Add(
                    "@RaisedAt",
                    System.Data.SqlDbType.DateTime2)
                    .Value = validatedIncident.RaisedAt;

                int incidentId = Convert.ToInt32(
                    cmd.ExecuteScalar());

                Console.WriteLine(
                    $"Incident raised: {incidentId}");

                Console.WriteLine(
                    $"Severity: {severity}");

                if (severity == "Critical")
                {
                    Console.WriteLine(
                        "Critical incident requires " +
                        "on-call notification");
                }
            }
        }

        // ==========================================
        // TASK 6: ASSIGN INCIDENT
        // ==========================================

        public void AssignIncident(
            int incidentId,
            int analystId)
        {
            lock (syncLock)
            {
                using SqlConnection con =
                    DBConnection.GetConnection();

                con.Open();

                string query = @"
                    UPDATE Incident
                    SET AssignedAnalystID = @AnalystID,
                        Status = 'Assigned'
                    WHERE IncidentID = @IncidentID
                    AND Status <> 'Closed'
                    AND EXISTS
                    (
                        SELECT 1 FROM Analyst
                        WHERE AnalystID = @AnalystID
                    )";

                using SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@AnalystID", analystId);

                cmd.Parameters.AddWithValue(
                    "@IncidentID", incidentId);

                int rows = cmd.ExecuteNonQuery();

                if (rows == 0)
                {
                    throw new InvalidOperationException(
                        "Invalid incident, invalid analyst " +
                        "or incident already closed");
                }

                Console.WriteLine(
                    "Incident assigned successfully");
            }
        }

        // ==========================================
        // TASK 7: CLOSE INCIDENT
        // ==========================================

        public void CloseIncident(
            int incidentId,
            string resolutionNotes)
        {
            lock (syncLock)
            {
                if (string.IsNullOrWhiteSpace(
                    resolutionNotes))
                {
                    throw new ArgumentException(
                        "Resolution notes cannot be empty");
                }

                using SqlConnection con =
                    DBConnection.GetConnection();

                con.Open();

                string query = @"
                    UPDATE Incident
                    SET Status = 'Closed',
                        ResolutionNotes = @ResolutionNotes
                    WHERE IncidentID = @IncidentID
                    AND Status <> 'Closed'";

                using SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@IncidentID", incidentId);

                cmd.Parameters.AddWithValue(
                    "@ResolutionNotes", resolutionNotes);

                int rows = cmd.ExecuteNonQuery();

                if (rows == 0)
                {
                    throw new InvalidOperationException(
                        "Incident not found or already closed");
                }

                Console.WriteLine(
                    "Incident closed successfully");
            }
        }

        // ==========================================
        // TASK 8: SUPPRESS LOG SOURCE
        // ==========================================

        public void SuppressLogSource(
            int sourceId,
            string reason)
        {
            lock (syncLock)
            {
                if (string.IsNullOrWhiteSpace(reason))
                {
                    throw new ArgumentException(
                        "Suppression reason cannot be empty");
                }

                using SqlConnection con =
                    DBConnection.GetConnection();

                con.Open();

                string query = @"
                    UPDATE LogSource
                    SET SuppressionReason = @Reason
                    WHERE SourceID = @SourceID";

                using SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@SourceID", sourceId);

                cmd.Parameters.AddWithValue(
                    "@Reason", reason);

                int rows = cmd.ExecuteNonQuery();

                if (rows == 0)
                {
                    throw new LogSourceNotFoundException(
                        "Log source not found");
                }

                sourceEvents.Remove(sourceId);

                Console.WriteLine(
                    "Log source suppressed successfully");
            }
        }

        // ==========================================
        // TASK 9: UNSUPPRESS LOG SOURCE
        // ==========================================

        public void UnsuppressLogSource(int sourceId)
        {
            lock (syncLock)
            {
                using SqlConnection con =
                    DBConnection.GetConnection();

                con.Open();

                string query = @"
                    UPDATE LogSource
                    SET SuppressionReason = NULL
                    WHERE SourceID = @SourceID";

                using SqlCommand cmd =
                    new SqlCommand(query, con);

                cmd.Parameters.AddWithValue(
                    "@SourceID", sourceId);

                int rows = cmd.ExecuteNonQuery();

                if (rows == 0)
                {
                    throw new LogSourceNotFoundException(
                        "Log source not found");
                }

                sourceEvents.Remove(sourceId);

                Console.WriteLine(
                    "Log source unsuppressed successfully");
            }
        }

        // ==========================================
        // TASK 10: REGISTER ANALYST
        // ==========================================

        public void RegisterAnalyst(Analyst analyst)
        {
            lock (syncLock)
            {
                using SqlConnection con =
                    DBConnection.GetConnection();

                con.Open();

                string query = @"
                    INSERT INTO Analyst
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

                int analystId = Convert.ToInt32(
                    cmd.ExecuteScalar());

                Console.WriteLine(
                    $"Analyst registered. ID: {analystId}");
            }
        }

        // ==========================================
        // RETRIEVAL 1: GET ALL CLIENTS
        // ==========================================

        public List<Client> GetAllClients()
        {
            List<Client> clients = new();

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
                Client client = new Client(
                    Convert.ToInt32(reader["ClientID"]),
                    Convert.ToString(reader["CompanyName"])!);

                clients.Add(client);
            }

            return clients;
        }

        // ==========================================
        // RETRIEVAL 2: GET ALL LOG SOURCES
        // ==========================================

        public List<LogSource> GetAllLogSources()
        {
            List<LogSource> sources = new();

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
                LogSource source = new LogSource(
                    Convert.ToInt32(reader["SourceID"]),
                    Convert.ToInt32(reader["ClientID"]),
                    Convert.ToString(reader["SourceName"])!,
                    Convert.ToString(reader["SourceType"])!);

                source.Status =
                    Convert.ToString(reader["Status"])!;

                sources.Add(source);
            }

            return sources;
        }

        // ==========================================
        // RETRIEVAL 3: GET ALL ANALYSTS
        // ==========================================

        public List<Analyst> GetAllAnalysts()
        {
            List<Analyst> analysts = new();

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
                Analyst analyst = new Analyst(
                    Convert.ToInt32(reader["AnalystID"]),
                    Convert.ToString(reader["FirstName"])!,
                    Convert.ToString(reader["LastName"])!,
                    Convert.ToString(reader["Email"])!);

                analysts.Add(analyst);
            }

            return analysts;
        }

        // ==========================================
        // RETRIEVAL 4: GET ALL CORRELATION RULES
        // ==========================================

        public List<CorrelationRule> GetAllRules()
        {
            List<CorrelationRule> rules = new();

            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = @"
                SELECT * FROM CorrelationRule
                WHERE RuleType IS NOT NULL";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            using SqlDataReader reader =
                cmd.ExecuteReader();

            while (reader.Read())
            {
                int ruleId =
                    Convert.ToInt32(reader["RuleID"]);

                string ruleName =
                    Convert.ToString(reader["RuleName"])!;

                string description =
                    Convert.ToString(
                        reader["PatternDescription"])!;

                int windowSeconds =
                    Convert.ToInt32(reader["WindowSeconds"]);

                bool active =
                    Convert.ToBoolean(reader["Active"]);

                string ruleType =
                    Convert.ToString(reader["RuleType"])!;

                if (ruleType == "Threshold")
                {
                    ThresholdRule rule =
                        new ThresholdRule(
                            ruleId,
                            ruleName,
                            description,
                            windowSeconds,
                            active,
                            Convert.ToString(
                                reader["EventType"])!,
                            Convert.ToInt32(
                                reader["Threshold"]));

                    rules.Add(rule);
                }
                else if (ruleType == "Sequence")
                {
                    List<string> sequence =
                        JsonSerializer.Deserialize<List<string>>(
                            Convert.ToString(
                                reader["EventSequence"])!)!;

                    SequenceRule rule =
                        new SequenceRule(
                            ruleId,
                            ruleName,
                            description,
                            windowSeconds,
                            active,
                            sequence);

                    rules.Add(rule);
                }
            }

            return rules;
        }

        // ==========================================
        // RETRIEVAL 5: GET ALL SECURITY EVENTS
        // ==========================================

        public List<SecurityEvent> GetAllEvents()
        {
            List<SecurityEvent> events = new();

            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = @"
                SELECT * FROM SecurityEvent
                ORDER BY EventID";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            using SqlDataReader reader =
                cmd.ExecuteReader();

            while (reader.Read())
            {
                events.Add(ReadSecurityEvent(reader));
            }

            return events;
        }

        // ==========================================
        // RETRIEVAL 6: GET ALL INCIDENTS
        // ==========================================

        public List<Incident> GetAllIncidents()
        {
            List<Incident> incidents = new();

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
                Incident incident = new Incident(
                    Convert.ToInt32(reader["IncidentID"]),
                    Convert.ToInt32(reader["ClientID"]),
                    Convert.ToInt32(reader["RuleID"]),
                    Convert.ToString(reader["Severity"])!,
                    Convert.ToDateTime(reader["RaisedAt"]));

                incident.Status =
                    Convert.ToString(reader["Status"])!;

                incident.AssignedAnalystId =
                    reader["AssignedAnalystID"] == DBNull.Value
                    ? null
                    : Convert.ToInt32(
                        reader["AssignedAnalystID"]);

                incidents.Add(incident);
            }

            return incidents;
        }

        // ==========================================
        // HELPER 1: FIND LOG SOURCE
        // ==========================================

        private LogSource FindSource(int sourceId)
        {
            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = @"
                SELECT * FROM LogSource
                WHERE SourceID = @SourceID";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@SourceID", sourceId);

            using SqlDataReader reader =
                cmd.ExecuteReader();

            if (!reader.Read())
            {
                throw new LogSourceNotFoundException(
                    "Log source not found");
            }

            LogSource source = new LogSource(
                Convert.ToInt32(reader["SourceID"]),
                Convert.ToInt32(reader["ClientID"]),
                Convert.ToString(reader["SourceName"])!,
                Convert.ToString(reader["SourceType"])!);

            source.Status =
                Convert.ToString(reader["Status"])!;

            return source;
        }

        // ==========================================
        // HELPER 2: CHECK SUPPRESSION
        // ==========================================

        private bool IsSuppressed(int sourceId)
        {
            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = @"
                SELECT COUNT(*) FROM LogSource
                WHERE SourceID = @SourceID
                AND SuppressionReason IS NOT NULL";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@SourceID", sourceId);

            return Convert.ToInt32(
                cmd.ExecuteScalar()) > 0;
        }

        // ==========================================
        // HELPER 3: CHECK EXISTING OPEN INCIDENT
        // ==========================================

        private bool HasOpenIncident(
            int clientId,
            int ruleId)
        {
            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = @"
                SELECT COUNT(*) FROM Incident
                WHERE ClientID = @ClientID
                AND RuleID = @RuleID
                AND Status <> 'Closed'";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@ClientID", clientId);

            cmd.Parameters.AddWithValue(
                "@RuleID", ruleId);

            return Convert.ToInt32(
                cmd.ExecuteScalar()) > 0;
        }

        // ==========================================
        // HELPER 4: LOAD RECENT SECURITY EVENTS
        // ==========================================

        private List<SecurityEvent> LoadRecentEvents(
            int sourceId,
            int windowSeconds)
        {
            List<SecurityEvent> events = new();

            using SqlConnection con =
                DBConnection.GetConnection();

            con.Open();

            string query = @"
                SELECT * FROM SecurityEvent
                WHERE SourceID = @SourceID
                AND OccurredAt >= DATEADD(
                    SECOND,
                    -@WindowSeconds,
                    (
                        SELECT MAX(OccurredAt)
                        FROM SecurityEvent
                        WHERE SourceID = @SourceID
                    )
                )
                ORDER BY OccurredAt, EventID";

            using SqlCommand cmd =
                new SqlCommand(query, con);

            cmd.Parameters.AddWithValue(
                "@SourceID", sourceId);

            cmd.Parameters.AddWithValue(
                "@WindowSeconds", windowSeconds);

            using SqlDataReader reader =
                cmd.ExecuteReader();

            while (reader.Read())
            {
                events.Add(ReadSecurityEvent(reader));
            }

            return events;
        }

        // ==========================================
        // HELPER 5: CONVERT DATABASE ROW TO ENTITY
        // ==========================================

        private SecurityEvent ReadSecurityEvent(
            SqlDataReader reader)
        {
            return new SecurityEvent(
                Convert.ToInt64(reader["EventID"]),
                Convert.ToInt32(reader["SourceID"]),
                Convert.ToString(reader["EventType"])!,
                Convert.ToString(reader["Severity"])!,
                Convert.ToString(reader["RawMessage"])!,
                Convert.ToDateTime(reader["OccurredAt"]));
        }
    }
}