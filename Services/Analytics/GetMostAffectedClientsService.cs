using System.Collections.Generic;
using System.Linq;
using Entity;

namespace Services.Analytics
{
    public class GetMostAffectedClientsService
    {
        public List<ClientIncidentSummary>
            GetMostAffectedClients(
                List<Client> clients,
                List<Incident> incidents,
                int topN)
        {
            if (topN <= 0)
            {
                return new List<ClientIncidentSummary>();
            }

            return incidents
                .Where(i => i.Status == "Open")

                .GroupBy(i => i.ClientId)

                .Select(g => new
                {
                    ClientId = g.Key,
                    IncidentCount = g.Count()
                })

                .Join(
                    clients,
                    i => i.ClientId,
                    c => c.ClientId,
                    (i, c) => new ClientIncidentSummary(
                        c.ClientId,
                        c.CompanyName,
                        i.IncidentCount))

                .OrderByDescending(c => c.IncidentCount)

                .ThenBy(c => c.ClientId)

                .Take(topN)

                .ToList();
        }
    }
}