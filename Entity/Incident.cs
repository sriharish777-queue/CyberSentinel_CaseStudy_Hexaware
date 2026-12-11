namespace Entity
{
    public class Incident
    {
        private int incidentId;
        private int clientId;
        private int ruleId;
        private string severity = "Low";
        private DateTime raisedAt;
        private string status = "Open";
        private int? assignedAnalystId;

        public Incident()
        {
        }

        public Incident(int incidentId, int clientId,
                        int ruleId, string severity,
                        DateTime raisedAt, string status = "Open",
                        int? assignedAnalystId = null)
        {
            this.IncidentId = incidentId;
            this.ClientId = clientId;
            this.RuleId = ruleId;
            this.Severity = severity;
            this.RaisedAt = raisedAt;
            this.Status = status;
            this.AssignedAnalystId = assignedAnalystId;
        }

        public int IncidentId
        {
            get
            {
                return incidentId;
            }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Invalid incident ID");

                incidentId = value;
            }
        }

        public int ClientId
        {
            get
            {
                return clientId;
            }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Invalid client ID");

                clientId = value;
            }
        }

        public int RuleId
        {
            get
            {
                return ruleId;
            }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Invalid rule ID");

                ruleId = value;
            }
        }

        public string Severity
        {
            get
            {
                return severity;
            }
            set
            {
                if (value != "Low" && value != "Medium" &&
                    value != "High" && value != "Critical")
                    throw new ArgumentException("Invalid severity");

                severity = value;
            }
        }

        public DateTime RaisedAt
        {
            get
            {
                return raisedAt;
            }
            set
            {
                if (value == DateTime.MinValue)
                    throw new ArgumentException("Invalid incident time");

                raisedAt = value;
            }
        }

        public string Status
        {
            get
            {
                return status;
            }
            set
            {
                if (value != "Open" && value != "Assigned"
                    && value != "Closed")
                    throw new ArgumentException("Invalid incident status");

                status = value;
            }
        }

        public int? AssignedAnalystId
        {
            get
            {
                return assignedAnalystId;
            }
            set
            {
                if (value.HasValue && value.Value <= 0)
                    throw new ArgumentException("Invalid analyst ID");

                assignedAnalystId = value;
            }
        }
    }
}