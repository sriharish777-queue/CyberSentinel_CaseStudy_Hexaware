namespace Entity
{
    public class LogSource
    {
        private int sourceId;
        private int clientId;
        private string sourceName = string.Empty;
        private string sourceType = string.Empty;
        private string status = "Active";

        public LogSource()
        {
        }

        public LogSource(int sourceId, int clientId,
                         string sourceName, string sourceType,
                         string status = "Active")
        {
            this.SourceId = sourceId;
            this.ClientId = clientId;
            this.SourceName = sourceName;
            this.SourceType = sourceType;
            this.Status = status;
        }

        public int SourceId
        {
            get
            {
                return sourceId;
            }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Invalid source ID");

                sourceId = value;
            }
        }

        public int ClientId
        {
            get
            {
                return clientId;
            }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Invalid client ID");

                clientId = value;
            }
        }

        public string SourceName
        {
            get
            {
                return sourceName;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length > 100)
                    throw new ArgumentException("Invalid source name");

                sourceName = value;
            }
        }

        public string SourceType
        {
            get
            {
                return sourceType;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length > 30)
                    throw new ArgumentException("Invalid source type");

                sourceType = value;
            }
        }

        public string Status
        {
            get
            {
                return status;
            }
            set
            {
                if (value != "Active" && value != "Offline"
                    && value != "Suppressed")
                    throw new ArgumentException("Invalid source status");

                status = value;
            }
        }
    }
}