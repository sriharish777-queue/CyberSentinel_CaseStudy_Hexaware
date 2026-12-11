using System.Collections.Generic;
using Entity;
using Dao;

namespace Services.Operations
{
    public class ViewAnalystsService
    {
        private readonly ICyberSentinelDao dao;

        public ViewAnalystsService(ICyberSentinelDao dao)
        {
            this.dao = dao;
        }

        public List<Analyst> ViewAnalysts()
        {
            return dao.GetAllAnalysts();
        }
    }
}