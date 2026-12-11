using System;
using Entity;
using Dao;

namespace Services.Operations
{
    public class UpdateCorrelationRuleService
    {
        private readonly ICyberSentinelDao dao;

        public UpdateCorrelationRuleService(ICyberSentinelDao dao)
        {
            this.dao = dao;
        }

        public void UpdateCorrelationRule(CorrelationRule rule)
        {
            if (string.IsNullOrWhiteSpace(rule.RuleName))
            {
                throw new ArgumentException(
                    "Rule name cannot be empty");
            }

            if (rule.WindowSeconds <= 0)
            {
                throw new ArgumentException(
                    "Window seconds must be positive");
            }

            dao.SaveCorrelationRule(rule);
        }
    }
}