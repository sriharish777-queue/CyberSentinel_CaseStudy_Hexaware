using System.Collections.Generic;
using System.Linq;
using Entity;

namespace Services.Analytics
{
    public class GetSourcesByStatusService
    {
        public List<LogSource> GetSourcesByStatus(
            List<LogSource> sources, string status)
        {
            return sources
                .Where(s => s.Status == status)
                .ToList();
        }
    }
}