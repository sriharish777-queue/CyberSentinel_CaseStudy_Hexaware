using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Dao;
using Entity;

namespace Services.Analytics
{
    public class ClientThreatAggregationService
    {
        private readonly ICyberSentinelDao dao;

        public ClientThreatAggregationService(
            ICyberSentinelDao dao)
        {
            this.dao = dao;
        }

        public async Task<List<ClientThreatSummary>>
            GetClientThreatSummariesAsync()
        {
            List<Client> clients =
                dao.GetAllClients();

            List<LogSource> sources =
                dao.GetAllLogSources();

            List<Incident> incidents =
                dao.GetAllIncidents();

            var counts = dao.GetEventCountsBySource();
            var recent = dao.GetEventCountsBySource(DateTime.UtcNow.AddMinutes(-1));
            List<Task<ClientThreatSummary>> tasks = new();

            foreach (Client client in clients)
            {
                tasks.Add(Task.Run(() =>
                    CalculateClientSummary(
                        client,
                        sources,
                        incidents, counts, recent)));
            }

            ClientThreatSummary[] results =
                await Task.WhenAll(tasks);

            return results
                .OrderByDescending(
                    c => c.OpenIncidentCount)
                .ThenByDescending(
                    c => c.TotalEventCount)
                .ToList();
        }

        private ClientThreatSummary CalculateClientSummary(
            Client client,
            List<LogSource> sources,
            List<Incident> incidents, Dictionary<int, long> counts, Dictionary<int, long> recent)
        {
            List<LogSource> clientSources =
                sources
                    .Where(s =>
                        s.ClientId == client.ClientId)
                    .ToList();

            List<Incident> clientIncidents =
                incidents
                    .Where(i =>
                        i.ClientId == client.ClientId)
                    .ToList();

            long totalEvents = clientSources.Sum(s => counts.GetValueOrDefault(s.SourceId));
            long recentEvents = clientSources.Sum(s => recent.GetValueOrDefault(s.SourceId));

            return new ClientThreatSummary
            {
                ClientId = client.ClientId,

                CompanyName = client.CompanyName,

                OpenIncidentCount =
                    clientIncidents.Count(i =>
                        i.Status == "Open"),

                TotalEventCount = totalEvents,
                EventsLastMinute = recentEvents,

                ActiveSourceCount =
                    clientSources.Count(s =>
                        s.Status == "Active"),

                OfflineSourceCount =
                    clientSources.Count(s =>
                        s.Status == "Offline"),

                CriticalIncidentCount =
                    clientIncidents.Count(i =>
                        i.Severity == "Critical" &&
                        i.Status == "Open")
            };
        }
    }
}