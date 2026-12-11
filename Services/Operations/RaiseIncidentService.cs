using System;
using Entity;
using Dao;

namespace Services.Operations
{
    public class RaiseIncidentService
    {
        private readonly ICyberSentinelDao dao;

        public RaiseIncidentService(ICyberSentinelDao dao)
        {
            this.dao = dao;
        }

        public int RaiseIncident(
            int clientId,
            int ruleId,
            string severity)
        {
            if (!dao.ClientExists(clientId))
            {
                throw new Exception("Client not found");
            }

            if (!dao.CorrelationRuleExists(ruleId))
            {
                throw new Exception(
                    "Correlation rule not found");
            }

            Incident incident = new Incident
            {
                ClientId = clientId,
                RuleId = ruleId,
                Severity = severity,
                RaisedAt = DateTime.UtcNow,
                Status = "Open",
                AssignedAnalystId = null
            };

            return dao.InsertIncident(incident);
        }
    }
}