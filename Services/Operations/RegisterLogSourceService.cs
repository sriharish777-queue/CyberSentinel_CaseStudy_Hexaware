using System;
using Entity;
using Dao;

namespace Services.Operations
{
    public class RegisterLogSourceService
    {
        private readonly ICyberSentinelDao dao;

        public RegisterLogSourceService(ICyberSentinelDao dao)
        {
            this.dao = dao;
        }

        public int RegisterLogSource(LogSource source)
        {
            if (string.IsNullOrWhiteSpace(source.SourceName))
            {
                throw new ArgumentException(
                    "Source name cannot be empty");
            }

            if (string.IsNullOrWhiteSpace(source.SourceType))
            {
                throw new ArgumentException(
                    "Source type cannot be empty");
            }

            if (!dao.ClientExists(source.ClientId))
            {
                throw new Exception("Client not found");
            }

            return dao.InsertLogSource(source);
        }
    }
}