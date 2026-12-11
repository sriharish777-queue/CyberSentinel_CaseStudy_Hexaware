using System.Collections.Generic;
using System.Linq;
using Entity;

namespace Services.Analytics
{
    public class GetIncidentCountBySeverityService
    {
        public Dictionary<string, int>
            GetIncidentCountBySeverity(
                List<Incident> incidents)
        {
            return incidents
                .GroupBy(i => i.Severity)
                .ToDictionary(
                    g => g.Key,
                    g => g.Count());
        }
    }
}