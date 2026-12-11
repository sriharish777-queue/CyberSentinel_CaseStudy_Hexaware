using System;
using System.Collections.Generic;
using Entity;

namespace Dao
{
    public interface ICyberSentinelService
    {
        // Main service operations

        void RegisterLogSource(LogSource source);

        void UpdateCorrelationRule(CorrelationRule rule);

        void IngestEvent(
            int sourceId,
            string eventType,
            string severity,
            string rawMessage,
            DateTime occurredAt);

        void EvaluateCorrelation(int sourceId);

        void RaiseIncident(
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

        // Additional operations

        void RegisterAnalyst(Analyst analyst);

        void UnsuppressLogSource(int sourceId);

        // Retrieval operations

        List<Client> GetAllClients();

        List<LogSource> GetAllLogSources();

        List<Analyst> GetAllAnalysts();

        List<CorrelationRule> GetAllRules();

        List<SecurityEvent> GetAllEvents();

        List<Incident> GetAllIncidents();
    }
}