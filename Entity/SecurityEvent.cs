namespace Entity
{
    public class SecurityEvent
    {
        private long eventId;
        private int sourceId;
        private string eventType = string.Empty;
        private string severity = "Low";
        private string rawMessage = string.Empty;
        private DateTime occurredAt;

        public SecurityEvent()
        {
        }

        public SecurityEvent(long eventId, int sourceId,
                             string eventType, string severity,
                             string rawMessage, DateTime occurredAt)
        {
            this.EventId = eventId;
            this.SourceId = sourceId;
            this.EventType = eventType;
            this.Severity = severity;
            this.RawMessage = rawMessage;
            this.OccurredAt = occurredAt;
        }

        public long EventId
        {
            get
            {
                return eventId;
            }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Invalid event ID");

                eventId = value;
            }
        }

        public int SourceId
        {
            get
            {
                return sourceId;
            }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Invalid source ID");

                sourceId = value;
            }
        }

        public string EventType
        {
            get
            {
                return eventType;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length > 50)
                    throw new ArgumentException("Invalid event type");

                eventType = value;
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

        public string RawMessage
        {
            get
            {
                return rawMessage;
            }
            set
            {
                if (value == null || value.Length > 500)
                    throw new ArgumentException("Invalid raw message");

                rawMessage = value;
            }
        }

        public DateTime OccurredAt
        {
            get
            {
                return occurredAt;
            }
            set
            {
                if (value == DateTime.MinValue)
                    throw new ArgumentException("Invalid event time");

                occurredAt = value;
            }
        }
    }
}