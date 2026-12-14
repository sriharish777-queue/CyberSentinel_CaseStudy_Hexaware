using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Entity;
using Dao;
using Services.Operations;
using Services.Analytics;
using Services.InMemory;
using Services.Processing;

namespace Services
{
    public class CyberSentinelService : ICyberSentinelService
    {
        private readonly ICyberSentinelDao dao;

        // In-memory objects

        private readonly EventStore eventStore;

        private readonly CorrelationState correlationState;

        // Business operation objects

        private readonly RegisterLogSourceService
            registerLogSourceService;

        private readonly UpdateCorrelationRuleService
            updateCorrelationRuleService;

        private readonly IngestEventService
            ingestEventService;

        private readonly EvaluateCorrelationService
            evaluateCorrelationService;

        private readonly RaiseIncidentService
            raiseIncidentService;

        private readonly AssignIncidentService
            assignIncidentService;

        private readonly CloseIncidentService
            closeIncidentService;

        private readonly SuppressLogSourceService
            suppressLogSourceService;

        private readonly UnsuppressLogSourceService
            unsuppressLogSourceService;

        private readonly RegisterAnalystService
            registerAnalystService;

        private readonly SimulateEventsService
            simulateEventsService;

        private readonly ViewClientsService
            viewClientsService;

        private readonly ViewLogSourcesService
            viewLogSourcesService;

        private readonly ViewAnalystsService
            viewAnalystsService;

        private readonly ViewCorrelationRulesService
            viewCorrelationRulesService;

        // Analytics objects

        private readonly GetSourcesByStatusService
            sourcesByStatusService;

        private readonly GetIncidentCountBySeverityService
            incidentCountService;

        private readonly GetSilentSourcesService
            silentSourcesService;

        private readonly GetMostAffectedClientsService
            affectedClientsService;

        // Real-time processing

        private readonly EventProcessingService
            eventProcessingService;

        // Concurrent client threat aggregation

        private readonly ClientThreatAggregationService
            clientThreatAggregationService;

        private readonly RegisterClientService registerClientService;

        private readonly ViewSecurityEventsService viewSecurityEventsService;

        // =====================================
        // CONSTRUCTOR
        // =====================================

        public CyberSentinelService(ICyberSentinelDao dao)
        {
            this.dao = dao;

            // Initialize in-memory objects

            eventStore = new EventStore();

            correlationState = new CorrelationState();

            // Initialize business operations

            registerLogSourceService =
                new RegisterLogSourceService(dao);

            updateCorrelationRuleService =
                new UpdateCorrelationRuleService(dao);

            raiseIncidentService =
                new RaiseIncidentService(dao);

            evaluateCorrelationService =
                new EvaluateCorrelationService(
                    dao,
                    raiseIncidentService,
                    eventStore,
                    correlationState);

            ingestEventService =
                new IngestEventService(
                    dao,
                    evaluateCorrelationService,
                    eventStore,
                    correlationState);
                viewSecurityEventsService =new ViewSecurityEventsService(dao);

            assignIncidentService =
                new AssignIncidentService(dao);

            closeIncidentService =
                new CloseIncidentService(dao);

            suppressLogSourceService =
                new SuppressLogSourceService(dao);

            unsuppressLogSourceService =
                new UnsuppressLogSourceService(dao);

            registerAnalystService =
                new RegisterAnalystService(dao);

            simulateEventsService =
                new SimulateEventsService(
                    dao,
                    ingestEventService);

            viewClientsService =
                new ViewClientsService(dao);

            registerClientService =new RegisterClientService(dao);

            viewLogSourcesService =
                new ViewLogSourcesService(dao);

            viewAnalystsService =
                new ViewAnalystsService(dao);

            viewCorrelationRulesService =
                new ViewCorrelationRulesService(dao);

            // Initialize analytics objects

            sourcesByStatusService =
                new GetSourcesByStatusService();

            incidentCountService =
                new GetIncidentCountBySeverityService();

            silentSourcesService =
                new GetSilentSourcesService();

            affectedClientsService =
                new GetMostAffectedClientsService();

            // Initialize real-time processing

            eventProcessingService =
                new EventProcessingService(
                    dao,
                    ingestEventService);

            // Initialize concurrent client aggregation

            clientThreatAggregationService =
                new ClientThreatAggregationService(dao);
        }


        // =====================================
        // 1. REGISTER LOG SOURCE
        // =====================================

        public int RegisterLogSource(LogSource source)
        {
            int sourceId =
                registerLogSourceService
                    .RegisterLogSource(source);

            correlationState.InitializeSource(
                sourceId,
                DateTime.UtcNow);

            return sourceId;
        }


        // =====================================
        // 2. UPDATE CORRELATION RULE
        // =====================================

        public void UpdateCorrelationRule(
            CorrelationRule rule)
        {
            updateCorrelationRuleService
                .UpdateCorrelationRule(rule);
        }


        // =====================================
        // 3. INGEST SECURITY EVENT
        // =====================================

        public void IngestEvent(
            int sourceId,
            string eventType,
            string severity,
            string rawMessage,
            DateTime occurredAt)
        {
            ingestEventService.IngestEvent(
                sourceId,
                eventType,
                severity,
                rawMessage,
                occurredAt);
        }


        // =====================================
        // 4. EVALUATE CORRELATION
        // =====================================

        public string EvaluateCorrelation(int sourceId)
        {
            return evaluateCorrelationService
                .EvaluateCorrelation(sourceId);
        }


        // =====================================
        // 5. RAISE INCIDENT
        // =====================================

        public int RaiseIncident(
            int clientId,
            int ruleId,
            string severity)
        {
            return raiseIncidentService.RaiseIncident(
                clientId,
                ruleId,
                severity);
        }


        // =====================================
        // 6. ASSIGN INCIDENT
        // =====================================

        public void AssignIncident(
            int incidentId,
            int analystId)
        {
            assignIncidentService.AssignIncident(
                incidentId,
                analystId);
        }


        // =====================================
        // 7. CLOSE INCIDENT
        // =====================================

        public void CloseIncident(
            int incidentId,
            string resolutionNotes)
        {
            closeIncidentService.CloseIncident(
                incidentId,
                resolutionNotes);
        }


        // =====================================
        // 8. SUPPRESS LOG SOURCE
        // =====================================

        public void SuppressLogSource(
            int sourceId,
            string reason)
        {
            suppressLogSourceService.SuppressLogSource(
                sourceId,
                reason);
        }


        // =====================================
        // 9. UNSUPPRESS LOG SOURCE
        // =====================================

        public void UnsuppressLogSource(int sourceId)
        {
            unsuppressLogSourceService
                .UnsuppressLogSource(sourceId);
        }


        // =====================================
        // 10. REGISTER ANALYST
        // =====================================

        public int RegisterAnalyst(Analyst analyst)
        {
            return registerAnalystService
                .RegisterAnalyst(analyst);
        }


        // =====================================
        // 11. SIMULATE SECURITY EVENTS
        // =====================================

        public int SimulateEvents()
        {
            return simulateEventsService
                .SimulateEvents();
        }


        // =====================================
        // 12. VIEW CLIENTS
        // =====================================

        public List<Client> ViewClients()
        {
            return viewClientsService.ViewClients();
        }


        // =====================================
        // 13. VIEW LOG SOURCES
        // =====================================

        public List<LogSource> ViewLogSources()
        {
            return viewLogSourcesService
                .ViewLogSources();
        }


        // =====================================
        // 14. VIEW ANALYSTS
        // =====================================

        public List<Analyst> ViewAnalysts()
        {
            return viewAnalystsService.ViewAnalysts();
        }


        // =====================================
        // 15. VIEW CORRELATION RULES
        // =====================================

        public List<CorrelationRule> ViewCorrelationRules()
        {
            return viewCorrelationRulesService
                .ViewCorrelationRules();
        }


        // =====================================
        // VIEW INCIDENTS
        // =====================================

        public List<Incident> ViewIncidents()
        {
            return dao.GetAllIncidents();
        }


        // =====================================
        // GET LAST EVENT TIMES
        // =====================================

        public Dictionary<int, DateTime> GetLastEventTimes()
        {
            List<LogSource> sources =
                dao.GetAllLogSources();

            foreach (LogSource source in sources)
            {
                evaluateCorrelationService
                    .InitializeSource(source.SourceId);
            }

            return correlationState.GetLastEventTimes();
        }


        // =====================================
        // 16. GET SOURCES BY STATUS
        // =====================================

        public List<LogSource> GetSourcesByStatus(
            List<LogSource> sources,
            string status)
        {
            return sourcesByStatusService
                .GetSourcesByStatus(
                    sources,
                    status);
        }


        // =====================================
        // 17. INCIDENT COUNT BY SEVERITY
        // =====================================

        public Dictionary<string, int>
            GetIncidentCountBySeverity(
                List<Incident> incidents)
        {
            return incidentCountService
                .GetIncidentCountBySeverity(incidents);
        }


        // =====================================
        // 18. GET SILENT SOURCES
        // =====================================

        public List<LogSource> GetSilentSources(
            List<LogSource> sources,
            Dictionary<int, DateTime> lastEventTime,
            TimeSpan staleAfter)
        {
            return silentSourcesService.GetSilentSources(
                sources,
                lastEventTime,
                staleAfter);
        }


        // =====================================
        // 19. MOST AFFECTED CLIENTS
        // =====================================

        public List<ClientIncidentSummary>
            GetMostAffectedClients(
                List<Client> clients,
                List<Incident> incidents,
                int topN)
        {
            return affectedClientsService
                .GetMostAffectedClients(
                    clients,
                    incidents,
                    topN);
        }


        // =====================================
        // 20. REAL-TIME EVENT SIMULATION
        // =====================================

        public async Task RunSimulationAsync(
            int durationSeconds = 30,
            int workerCount = 4)
        {
            await eventProcessingService
                .RunSimulationAsync(
                    durationSeconds,
                    workerCount);
        }


        // =====================================
        // 21. CONCURRENT CLIENT THREAT SUMMARY
        // =====================================

        public async Task<List<ClientThreatSummary>>
            GetClientThreatSummariesAsync()
        {
            return await clientThreatAggregationService
                .GetClientThreatSummariesAsync();
        }
        //22. Register Client
        public int RegisterClient(Client client)
{
    return registerClientService
        .RegisterClient(client);
}

// 23. View Security Events
public List<SecurityEvent> ViewSecurityEvents()
{
    return viewSecurityEventsService
        .ViewSecurityEvents();
}

// 24. View Events by Source
public List<SecurityEvent> ViewEventsBySource(
    int sourceId)
{
    return viewSecurityEventsService
        .ViewEventsBySource(sourceId);
}
    }
}