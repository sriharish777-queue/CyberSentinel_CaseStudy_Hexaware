using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Entity;

namespace Services
{
    public interface ICyberSentinelService
    {
        int RegisterLogSource(LogSource source);

        void UpdateCorrelationRule(CorrelationRule rule);

        void IngestEvent(
            int sourceId,
            string eventType,
            string severity,
            string rawMessage,
            DateTime occurredAt);

        string EvaluateCorrelation(int sourceId);
        int RegisterClient(Client client);
        List<SecurityEvent> ViewSecurityEvents();
        List<SecurityEvent> ViewEventsBySource(int sourceId);

        int RaiseIncident(
            int clientId,
            int ruleId,
            string severity);

        void AssignIncident(
            int incidentId,
            int analystId);

        void CloseIncident(
            int incidentId,
            string resolutionNotes);

        void SuppressLogSource(
            int sourceId,
            string reason);

        void UnsuppressLogSource(int sourceId);

        int RegisterAnalyst(Analyst analyst);

        int SimulateEvents();

        List<Client> ViewClients();

        List<LogSource> ViewLogSources();

        List<Analyst> ViewAnalysts();

        List<CorrelationRule> ViewCorrelationRules();

        List<Incident> ViewIncidents();

        Dictionary<int, DateTime> GetLastEventTimes();

        // In-memory analytics

        List<LogSource> GetSourcesByStatus(
            List<LogSource> sources,
            string status);

        Dictionary<string, int> GetIncidentCountBySeverity(
            List<Incident> incidents);

        List<LogSource> GetSilentSources(
            List<LogSource> sources,
            Dictionary<int, DateTime> lastEventTime,
            TimeSpan staleAfter);

        List<ClientIncidentSummary> GetMostAffectedClients(
            List<Client> clients,
            List<Incident> incidents,
            int topN);

        // Real-time event processing

        Task RunSimulationAsync(
            int durationSeconds = 30,
            int workerCount = 4);

        // Concurrent client threat aggregation

        Task<List<ClientThreatSummary>>
            GetClientThreatSummariesAsync();
    }
}