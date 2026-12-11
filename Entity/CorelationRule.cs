namespace Entity
{
    public abstract class CorrelationRule
    {
        private int ruleId;
        private string ruleName = string.Empty;
        private string patternDescription = string.Empty;
        private int windowSeconds = 10;
        private bool active = true;

        protected CorrelationRule()
        {
        }

        protected CorrelationRule(int ruleId, string ruleName,
                                  string patternDescription,
                                  int windowSeconds, bool active)
        {
            this.RuleId = ruleId;
            this.RuleName = ruleName;
            this.PatternDescription = patternDescription;
            this.WindowSeconds = windowSeconds;
            this.Active = active;
        }

        public int RuleId
        {
            get
            {
                return ruleId;
            }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Invalid rule ID");

                ruleId = value;
            }
        }

        public string RuleName
        {
            get
            {
                return ruleName;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length > 100)
                    throw new ArgumentException("Invalid rule name");

                ruleName = value;
            }
        }

        public string PatternDescription
        {
            get
            {
                return patternDescription;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length > 300)
                    throw new ArgumentException("Invalid pattern description");

                patternDescription = value;
            }
        }

        public int WindowSeconds
        {
            get
            {
                return windowSeconds;
            }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Window must be greater than 0");

                windowSeconds = value;
            }
        }

        public bool Active
        {
            get
            {
                return active;
            }
            set
            {
                active = value;
            }
        }

        public abstract bool Evaluate(List<SecurityEvent> events);
    }
}