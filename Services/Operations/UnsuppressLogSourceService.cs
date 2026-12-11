using System;
using Entity;
using Dao;
using Exceptions;

namespace Services.Operations
{
    public class UnsuppressLogSourceService
    {
        private readonly ICyberSentinelDao dao;

        public UnsuppressLogSourceService(ICyberSentinelDao dao)
        {
            this.dao = dao;
        }

        public void UnsuppressLogSource(int sourceId)
        {
            LogSource? source =
                dao.GetLogSourceById(sourceId);

            if (source == null)
            {
                throw new LogSourceNotFoundException(
                    "Log source not found");
            }

            if (source.Status != "Suppressed")
            {
                throw new Exception(
                    "Log source is not suppressed");
            }

            dao.UpdateLogSourceStatus(
                sourceId, "Active");
        }
    }
}