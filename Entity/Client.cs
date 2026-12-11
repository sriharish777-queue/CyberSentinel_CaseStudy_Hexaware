namespace Entity
{
    public class Client
    {
        private int clientId;
        private string companyName = string.Empty;

        public Client()
        {
        }

        public Client(int clientId, string companyName)
        {
            this.ClientId = clientId;
            this.CompanyName = companyName;
        }

        public int ClientId
        {
            get
            {
                return clientId;
            }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Invalid client ID");

                clientId = value;
            }
        }

        public string CompanyName
        {
            get
            {
                return companyName;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length > 100)
                    throw new ArgumentException("Invalid company name");

                companyName = value;
            }
        }
    }
}