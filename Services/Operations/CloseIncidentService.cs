using System;
using Entity;
using Dao;

namespace Services.Operations
{
    public class CloseIncidentService
    {
        private readonly ICyberSentinelDao dao;

        public CloseIncidentService(ICyberSentinelDao dao)
        {
            this.dao = dao;
        }

        public void CloseIncident(
            int incidentId,
            string resolutionNotes)
        {
            Incident? incident =
                dao.GetIncidentById(incidentId);

            if (incident == null)
            {
                throw new Exception("Incident not found");
            }

            if (incident.Status == "Closed")
            {
                throw new Exception(
                    "Incident is already closed");
            }

            if (string.IsNullOrWhiteSpace(resolutionNotes))
            {
                throw new ArgumentException(
                    "Resolution notes cannot be empty");
            }

            dao.UpdateIncidentStatus(
                incidentId, "Closed");
        }
    }
}