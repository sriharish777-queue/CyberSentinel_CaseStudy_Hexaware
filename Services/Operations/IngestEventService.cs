using System;
using Entity;
using Dao;
using Exceptions;
using Services.InMemory;

namespace Services.Operations
{
    public class IngestEventService
    {
        private readonly ICyberSentinelDao dao;

        private readonly EvaluateCorrelationService
            correlationService;

        private readonly EventStore eventStore;

        private readonly CorrelationState correlationState;

        public IngestEventService(
            ICyberSentinelDao dao,
            EvaluateCorrelationService correlationService,
            EventStore eventStore,
            CorrelationState correlationState)
        {
            this.dao = dao;
            this.correlationService = correlationService;
            this.eventStore = eventStore;
            this.correlationState = correlationState;
        }

        public int IngestBatch(List<SecurityEvent> events)
        {
            var accepted = new List<SecurityEvent>();
            foreach (var group in events.GroupBy(e => e.SourceId))
            {
                var source = dao.GetLogSourceById(group.Key);
                if (source == null || source.Status != "Active") continue;
                correlationService.InitializeSource(group.Key);
                accepted.AddRange(group);
            }
            dao.InsertSecurityEventsBatch(accepted);
            foreach (var e in accepted)
            {
                eventStore.AddEvent(e);
                correlationState.UpdateState(e);
                correlationService.EvaluateCorrelation(e.SourceId);
            }
            return accepted.Count;
        }

        public void IngestEvent(
            int sourceId,
            string eventType,
            string severity,
            string rawMessage,
            DateTime occurredAt)
        {
            LogSource? source =
                dao.GetLogSourceById(sourceId);

            if (source == null)
            {
                throw new LogSourceNotFoundException(
                    "Log source not found");
            }

            if (source.Status == "Offline")
            {
                throw new LogSourceOfflineException(
                    "Log source is offline");
            }

            if (source.Status == "Suppressed")
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(eventType))
            {
                throw new ArgumentException(
                    "Event type cannot be empty");
            }

            SecurityEvent securityEvent = new SecurityEvent
            {
                SourceId = sourceId,
                EventType = eventType,
                Severity = severity,
                RawMessage = rawMessage,
                OccurredAt = occurredAt
            };

            // Initialize historical state if required
            correlationService.InitializeSource(sourceId);

            // Save permanently in SQL Server
            securityEvent.EventId =
                dao.InsertSecurityEvent(securityEvent);

            // Store event temporarily in RAM
            eventStore.AddEvent(securityEvent);

            // Update latest timestamp and processed count
            correlationState.UpdateState(securityEvent);

            // Evaluate correlation using in-memory events
            correlationService.EvaluateCorrelation(sourceId);
        }
    }
}