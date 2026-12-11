using System;
using System.Collections.Generic;
using Entity;

namespace Services.InMemory
{
    public class CorrelationState
    {
        private readonly Dictionary<int, DateTime>
            lastEventTimes = new();

        private readonly Dictionary<int, long>
            processedEventCounts = new();

        private readonly object lockObject = new();

        // Initialize monitoring for a log source
        public void InitializeSource(
            int sourceId, DateTime monitoringStartedAt)
        {
            lock (lockObject)
            {
                if (!lastEventTimes.ContainsKey(sourceId))
                {
                    lastEventTimes[sourceId] =
                        monitoringStartedAt;
                }

                if (!processedEventCounts.ContainsKey(sourceId))
                {
                    processedEventCounts[sourceId] = 0;
                }
            }
        }

        // Update state when an event arrives
        public void UpdateState(SecurityEvent securityEvent)
        {
            lock (lockObject)
            {
                int sourceId = securityEvent.SourceId;

                if (!lastEventTimes.TryGetValue(
                    sourceId, out DateTime previousTime)
                    || securityEvent.OccurredAt > previousTime)
                {
                    lastEventTimes[sourceId] =
                        securityEvent.OccurredAt;
                }

                if (!processedEventCounts.ContainsKey(sourceId))
                {
                    processedEventCounts[sourceId] = 0;
                }

                processedEventCounts[sourceId]++;
            }
        }

        // Get latest event time of a source
        public DateTime? GetLastEventTime(int sourceId)
        {
            lock (lockObject)
            {
                if (lastEventTimes.TryGetValue(
                    sourceId, out DateTime lastTime))
                {
                    return lastTime;
                }

                return null;
            }
        }

        // Get latest timestamps of all sources
        public Dictionary<int, DateTime> GetLastEventTimes()
        {
            lock (lockObject)
            {
                return new Dictionary<int, DateTime>(
                    lastEventTimes);
            }
        }

        // Get total processed events for a source
        public long GetProcessedEventCount(int sourceId)
        {
            lock (lockObject)
            {
                if (processedEventCounts.TryGetValue(
                    sourceId, out long count))
                {
                    return count;
                }

                return 0;
            }
        }

        // Remove state of a source
        public void RemoveSource(int sourceId)
        {
            lock (lockObject)
            {
                lastEventTimes.Remove(sourceId);
                processedEventCounts.Remove(sourceId);
            }
        }
    }
}