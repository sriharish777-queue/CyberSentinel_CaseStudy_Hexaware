using System;
using Entity;
using Dao;

namespace Services.Operations
{
    public class RegisterAnalystService
    {
        private readonly ICyberSentinelDao dao;

        public RegisterAnalystService(ICyberSentinelDao dao)
        {
            this.dao = dao;
        }

        public int RegisterAnalyst(Analyst analyst)
        {
            if (string.IsNullOrWhiteSpace(analyst.FirstName))
            {
                throw new ArgumentException(
                    "First name cannot be empty");
            }

            if (string.IsNullOrWhiteSpace(analyst.Email))
            {
                throw new ArgumentException(
                    "Email cannot be empty");
            }

            if (dao.AnalystEmailExists(analyst.Email))
            {
                throw new Exception(
                    "Email already exists");
            }

            return dao.InsertAnalyst(analyst);
        }
    }
}