using System;
using System.Collections.Generic;
using System.Linq;
using Entity;

namespace Services.InMemory
{
    public class EventStore
    {
        private readonly Dictionary<int, List<SecurityEvent>>
            eventsBySource = new();

        private readonly object lockObject = new();

        // Add incoming security event
        public void AddEvent(SecurityEvent securityEvent)
        {
            lock (lockObject)
            {
                int sourceId = securityEvent.SourceId;

                if (!eventsBySource.ContainsKey(sourceId))
                {
                    eventsBySource[sourceId] =
                        new List<SecurityEvent>();
                }

                eventsBySource[sourceId].Add(securityEvent);
            }
        }

        // Retrieve events for a particular source
        public List<SecurityEvent> GetEvents(int sourceId)
        {
            lock (lockObject)
            {
                if (eventsBySource.TryGetValue(
                    sourceId, out var events))
                {
                    return events
                        .OrderBy(e => e.OccurredAt)
                        .ToList();
                }

                return new List<SecurityEvent>();
            }
        }

        // Remove events outside the required time window
        public void RemoveExpiredEvents(
            int sourceId, DateTime cutoffTime)
        {
            lock (lockObject)
            {
                if (eventsBySource.TryGetValue(
                    sourceId, out var events))
                {
                    events.RemoveAll(
                        e => e.OccurredAt < cutoffTime);
                }
            }
        }

        // Get number of stored events for a source
        public int GetEventCount(int sourceId)
        {
            lock (lockObject)
            {
                if (eventsBySource.TryGetValue(
                    sourceId, out var events))
                {
                    return events.Count;
                }

                return 0;
            }
        }

        // Clear events belonging to a source
        public void ClearSource(int sourceId)
        {
            lock (lockObject)
            {
                eventsBySource.Remove(sourceId);
            }
        }
    }
}