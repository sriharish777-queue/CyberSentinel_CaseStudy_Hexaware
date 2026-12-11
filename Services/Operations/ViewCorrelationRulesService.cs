using System.Collections.Generic;
using Entity;
using Dao;

namespace Services.Operations
{
    public class ViewCorrelationRulesService
    {
        private readonly ICyberSentinelDao dao;

        public ViewCorrelationRulesService(
            ICyberSentinelDao dao)
        {
            this.dao = dao;
        }

        public List<CorrelationRule> ViewCorrelationRules()
        {
            return dao.GetAllCorrelationRules();
        }
    }
}