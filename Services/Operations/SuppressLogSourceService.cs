using System;
using Entity;
using Dao;
using Exceptions;

namespace Services.Operations
{
    public class SuppressLogSourceService
    {
        private readonly ICyberSentinelDao dao;

        public SuppressLogSourceService(ICyberSentinelDao dao)
        {
            this.dao = dao;
        }

        public void SuppressLogSource(
            int sourceId,
            string reason)
        {
            LogSource? source =
                dao.GetLogSourceById(sourceId);

            if (source == null)
            {
                throw new LogSourceNotFoundException(
                    "Log source not found");
            }

            if (source.Status == "Suppressed")
            {
                throw new Exception(
                    "Log source is already suppressed");
            }

            if (string.IsNullOrWhiteSpace(reason))
            {
                throw new ArgumentException(
                    "Suppression reason is required");
            }

            dao.UpdateLogSourceStatus(
                sourceId, "Suppressed");
        }
    }
}