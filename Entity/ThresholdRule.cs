namespace Entity
{
    public class ThresholdRule : CorrelationRule
    {
        private string eventType = string.Empty;
        private int threshold = 1;

        public ThresholdRule()
        {
        }

        public ThresholdRule(int ruleId, string ruleName,
                             string patternDescription,
                             int windowSeconds, bool active,
                             string eventType, int threshold)
            : base(ruleId, ruleName, patternDescription,
                   windowSeconds, active)
        {
            this.EventType = eventType;
            this.Threshold = threshold;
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

        public int Threshold
        {
            get
            {
                return threshold;
            }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Threshold must be greater than 0");

                threshold = value;
            }
        }

        public override bool Evaluate(List<SecurityEvent> events)
        {
            if (!Active || events.Count == 0)
                return false;

            SecurityEvent latest = events.MaxBy(e => e.OccurredAt)!;

            DateTime startTime =
                latest.OccurredAt.AddSeconds(-WindowSeconds);

            int count = 0;

            foreach (SecurityEvent e in events)
            {
                if (e.SourceId == latest.SourceId &&
                    e.EventType == EventType &&
                    e.OccurredAt >= startTime &&
                    e.OccurredAt <= latest.OccurredAt)
                {
                    count++;
                }
            }

            return count >= Threshold;
        }
    }
}