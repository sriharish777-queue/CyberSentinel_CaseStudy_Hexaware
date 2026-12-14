using System.Collections.Generic;
using Entity;

namespace Dao
{
    public interface ICyberSentinelDao
    {
        // Client operations

        List<Client> GetAllClients();
        int InsertClient(Client client);

        bool ClientExists(int clientId);


        // Analyst operations

        int InsertAnalyst(Analyst analyst);

        List<Analyst> GetAllAnalysts();

        bool AnalystExists(int analystId);

        bool AnalystEmailExists(string email);


        // Log source operations

        int InsertLogSource(LogSource source);

        LogSource? GetLogSourceById(int sourceId);

        List<LogSource> GetAllLogSources();

        void UpdateLogSourceStatus(
            int sourceId, string status);


        // Correlation rule operations

        void SaveCorrelationRule(CorrelationRule rule);

        List<CorrelationRule> GetAllCorrelationRules();

        bool CorrelationRuleExists(int ruleId);


        // Security event operations

        long InsertSecurityEvent(SecurityEvent securityEvent);

        List<SecurityEvent> GetAllSecurityEvents();
        void InsertSecurityEventsBatch(List<SecurityEvent> events);
        Dictionary<int, long> GetEventCountsBySource(DateTime? since = null);

        List<SecurityEvent> GetEventsBySource(int sourceId);


        // Incident operations

        int InsertIncident(Incident incident);

        Incident? GetIncidentById(int incidentId);

        List<Incident> GetAllIncidents();

        bool HasOpenIncident(int clientId, int ruleId);

        void UpdateAssignedAnalyst(
            int incidentId, int analystId);

        void UpdateIncidentStatus(
            int incidentId, string status);
    }
}