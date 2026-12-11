namespace Entity
{
    public class SequenceRule : CorrelationRule
    {
        private List<string> eventSequence = new List<string>();

        public SequenceRule()
        {
        }

        public SequenceRule(int ruleId, string ruleName,
                            string patternDescription,
                            int windowSeconds, bool active,
                            List<string> eventSequence)
            : base(ruleId, ruleName, patternDescription,
                   windowSeconds, active)
        {
            this.EventSequence = eventSequence;
        }

        public List<string> EventSequence
        {
            get
            {
                return new List<string>(eventSequence);
            }
            set
            {
                if (value == null || value.Count == 0 ||
                    value.Any(string.IsNullOrWhiteSpace))
                    throw new ArgumentException("Invalid event sequence");

                eventSequence = new List<string>(value);
            }
        }

        public override bool Evaluate(List<SecurityEvent> events)
        {
            if (!Active || events.Count == 0 ||
                eventSequence.Count == 0)
                return false;

            SecurityEvent latest = events.MaxBy(e => e.OccurredAt)!;

            DateTime startTime =
                latest.OccurredAt.AddSeconds(-WindowSeconds);

            var orderedEvents = events
                .Where(e => e.SourceId == latest.SourceId &&
                            e.OccurredAt >= startTime &&
                            e.OccurredAt <= latest.OccurredAt)
                .OrderBy(e => e.OccurredAt)
                .ThenBy(e => e.EventId);

            int index = 0;

            foreach (SecurityEvent e in orderedEvents)
            {
                if (e.EventType == eventSequence[index])
                {
                    index++;

                    if (index == eventSequence.Count)
                        return true;
                }
            }

            return false;
        }
    }
}