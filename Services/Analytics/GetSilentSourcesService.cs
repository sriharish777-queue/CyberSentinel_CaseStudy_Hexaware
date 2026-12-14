using System;
using System.Collections.Generic;
using System.Linq;
using Entity;

namespace Services.Analytics
{
    public class GetSilentSourcesService
    {
        public List<LogSource> GetSilentSources(
            List<LogSource> sources,
            Dictionary<int, DateTime> lastEventTime,
            TimeSpan staleAfter)
        {
            DateTime now = DateTime.UtcNow;
            // lastEventTime is coming from CorelationState
            return sources
                .Where(s => s.Status == "Active")
                .Where(s =>
                    lastEventTime.TryGetValue(
                        s.SourceId, out DateTime lastTime)
                    && now - lastTime >= staleAfter)
                .ToList();
        }
    }
}