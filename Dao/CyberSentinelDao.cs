using System;
using System.Collections.Generic;
using Entity;
namespace Dao
{
    public class CyberSentinelDao : ICyberSentinelDao
    {
        public List<Client> GetAllClients() => new GetAllClientsDao().GetAllClients();
        private readonly InsertClientDao insertClientDao =new InsertClientDao();
        public int InsertClient(Client client) => insertClientDao.InsertClient(client);
        public List<SecurityEvent> GetAllSecurityEvents() => new GetAllSecurityEventsDao().GetAllSecurityEvents();
        
        public bool ClientExists(int clientId) => new ClientExistsDao().ClientExists(clientId);
        public int InsertAnalyst(Analyst analyst) => new InsertAnalystDao().InsertAnalyst(analyst);
        public List<Analyst> GetAllAnalysts() => new GetAllAnalystsDao().GetAllAnalysts();
        public bool AnalystExists(int analystId) => new AnalystExistsDao().AnalystExists(analystId);
        public bool AnalystEmailExists(string email) => new AnalystEmailExistsDao().AnalystEmailExists(email);
        public int InsertLogSource(LogSource source) => new InsertLogSourceDao().InsertLogSource(source);
        public LogSource? GetLogSourceById(int sourceId) => new GetLogSourceByIdDao().GetLogSourceById(sourceId);
        public List<LogSource> GetAllLogSources() => new GetAllLogSourcesDao().GetAllLogSources();
        public void UpdateLogSourceStatus(int sourceId, string status) => new UpdateLogSourceStatusDao().UpdateLogSourceStatus(sourceId, status);
        public bool CorrelationRuleExists(int ruleId) => new CorrelationRuleExistsDao().CorrelationRuleExists(ruleId);
        public void SaveCorrelationRule(CorrelationRule rule) => new SaveCorrelationRuleDao().SaveCorrelationRule(rule);
        public List<CorrelationRule> GetAllCorrelationRules() => new GetAllCorrelationRulesDao().GetAllCorrelationRules();
        public long InsertSecurityEvent(SecurityEvent securityEvent) => new InsertSecurityEventDao().InsertSecurityEvent(securityEvent);
        public void InsertSecurityEventsBatch(List<SecurityEvent> events) => new InsertSecurityEventsBatchDao().InsertSecurityEventsBatch(events);
        public Dictionary<int, long> GetEventCountsBySource(DateTime? since = null) => new GetEventCountsBySourceDao().GetEventCountsBySource(since);
        public List<SecurityEvent> GetEventsBySource(int sourceId) => new GetEventsBySourceDao().GetEventsBySource(sourceId);
        public int InsertIncident(Incident incident) => new InsertIncidentDao().InsertIncident(incident);
        public Incident? GetIncidentById(int incidentId) => new GetIncidentByIdDao().GetIncidentById(incidentId);
        public List<Incident> GetAllIncidents() => new GetAllIncidentsDao().GetAllIncidents();
        public bool HasOpenIncident(int clientId, int ruleId) => new HasOpenIncidentDao().HasOpenIncident(clientId, ruleId);
        public void UpdateAssignedAnalyst(int incidentId, int analystId) => new UpdateAssignedAnalystDao().UpdateAssignedAnalyst(incidentId, analystId);
        public void UpdateIncidentStatus(int incidentId, string status) => new UpdateIncidentStatusDao().UpdateIncidentStatus(incidentId, status);
    }
}
