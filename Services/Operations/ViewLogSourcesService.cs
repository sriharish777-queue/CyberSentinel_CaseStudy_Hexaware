using System.Collections.Generic;
using Entity;
using Dao;

namespace Services.Operations
{
    public class ViewLogSourcesService
    {
        private readonly ICyberSentinelDao dao;

        public ViewLogSourcesService(ICyberSentinelDao dao)
        {
            this.dao = dao;
        }

        public List<LogSource> ViewLogSources()
        {
            return dao.GetAllLogSources();
        }
    }
}