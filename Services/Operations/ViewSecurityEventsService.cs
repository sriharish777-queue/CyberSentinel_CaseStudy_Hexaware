using System.Collections.Generic;
using Entity;
using Dao;
using Exceptions;

namespace Services.Operations
{
    public class ViewSecurityEventsService
    {
        private readonly ICyberSentinelDao dao;

        public ViewSecurityEventsService(
            ICyberSentinelDao dao)
        {
            this.dao = dao;
        }

        public List<SecurityEvent> ViewSecurityEvents()
        {
            return dao.GetAllSecurityEvents();
        }

        public List<SecurityEvent> ViewEventsBySource(
            int sourceId)
        {
            LogSource? source =
                dao.GetLogSourceById(sourceId);

            if (source == null)
            {
                throw new LogSourceNotFoundException(
                    "Log source not found");
            }

            return dao.GetEventsBySource(sourceId);
        }
    }
}