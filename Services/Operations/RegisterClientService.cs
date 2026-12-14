using System;
using Entity;
using Dao;

namespace Services.Operations
{
    public class RegisterClientService
    {
        private readonly ICyberSentinelDao dao;

        public RegisterClientService(
            ICyberSentinelDao dao)
        {
            this.dao = dao;
        }

        public int RegisterClient(Client client)
        {
            if (client == null)
            {
                throw new ArgumentNullException(
                    nameof(client));
            }

            if (string.IsNullOrWhiteSpace(
                client.CompanyName))
            {
                throw new ArgumentException(
                    "Company name cannot be empty");
            }

            client.CompanyName =
                client.CompanyName.Trim();

            int clientId = dao.InsertClient(client);

            client.ClientId = clientId;

            return clientId;
        }
    }
}