using System.Collections.Generic;
using Entity;
using Dao;

namespace Services.Operations
{
    public class ViewClientsService
    {
        private readonly ICyberSentinelDao dao;

        public ViewClientsService(ICyberSentinelDao dao)
        {
            this.dao = dao;
        }

        public List<Client> ViewClients()
        {
            return dao.GetAllClients();
        }
    }
}