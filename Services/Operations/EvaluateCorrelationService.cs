using System;
using System.Collections.Generic;
using System.Linq;
using Entity;
using Dao;
using Exceptions;
using Services.InMemory;

namespace Services.Operations
{
    public class EvaluateCorrelationService
    {
        private readonly ICyberSentinelDao dao;

        private readonly RaiseIncidentService
            raiseIncidentService;

        private readonly EventStore eventStore;

        private readonly CorrelationState correlationState;

        private readonly HashSet<int> initializedSources
            = new();

        private readonly object lockObject = new();

        public EvaluateCorrelationService(
            ICyberSentinelDao dao,
            RaiseIncidentService raiseIncidentService,
            EventStore eventStore,
            CorrelationState correlationState)
        {
            this.dao = dao;
            this.raiseIncidentService = raiseIncidentService;
            this.eventStore = eventStore;
            this.correlationState = correlationState;
        }

        // Load historical events once per source
        public void InitializeSource(int sourceId)
        {
            lock (lockObject)
            {
                if (initializedSources.Contains(sourceId))
                {
                    return;
                }

                List<SecurityEvent> historicalEvents =
                    dao.GetEventsBySource(sourceId);

                if (historicalEvents.Count == 0)
                {
                    correlationState.InitializeSource(
                        sourceId, DateTime.UtcNow);
                }
                else
                {
                    foreach (SecurityEvent securityEvent
                        in historicalEvents.OrderBy(
                            e => e.OccurredAt))
                    {
                        eventStore.AddEvent(securityEvent);

                        correlationState.UpdateState(
                            securityEvent);
                    }
                }

                initializedSources.Add(sourceId);
            }
        }

        public void EvaluateCorrelation(int sourceId)
        {
            lock (lockObject)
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
                if (source.Status != "Active")
                {
                    return;
                }

                // Initialize only if not already initialized
                InitializeSource(sourceId);

                // Retrieve active correlation rules
                List<CorrelationRule> rules =
                    dao.GetAllCorrelationRules()
                        .Where(r => r.Active)
                        .ToList();

                if (rules.Count == 0)
                {
                    return;
                }

                // Retrieve latest event timestamp
                DateTime? latestEventTime =
                    correlationState.GetLastEventTime(
                        sourceId);

                if (!latestEventTime.HasValue)
                {
                    return;
                }

                // Find maximum correlation window
                int maxWindowSeconds =
                    rules.Max(r => r.WindowSeconds);

                // Calculate cutoff time
                DateTime cutoffTime =
                    latestEventTime.Value.AddSeconds(
                        -maxWindowSeconds);

                // Remove expired events from RAM
                eventStore.RemoveExpiredEvents(
                    sourceId, cutoffTime);

                // Retrieve recent events from RAM
                List<SecurityEvent> events =
                    eventStore.GetEvents(sourceId);

                if (events.Count == 0)
                {
                    return;
                }

                // Evaluate all active rules
                foreach (CorrelationRule rule in rules)
                {
                    if (rule.Evaluate(events))
                    {
                        if (!dao.HasOpenIncident(
                            source.ClientId, rule.RuleId))
                        {
                            raiseIncidentService.RaiseIncident(
                                source.ClientId,
                                rule.RuleId,
                                "High");
                        }
                    }
                }
            }
        }
    }
}