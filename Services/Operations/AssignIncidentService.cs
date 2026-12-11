using System;
using Entity;
using Dao;

namespace Services.Operations
{
    public class AssignIncidentService
    {
        private readonly ICyberSentinelDao dao;

        public AssignIncidentService(ICyberSentinelDao dao)
        {
            this.dao = dao;
        }

        public void AssignIncident(
            int incidentId,
            int analystId)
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
                    "Cannot assign a closed incident");
            }

            if (!dao.AnalystExists(analystId))
            {
                throw new Exception("Analyst not found");
            }

            dao.UpdateAssignedAnalyst(
                incidentId, analystId);
        }
    }
}