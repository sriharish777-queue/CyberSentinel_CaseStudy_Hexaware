namespace Entity
{
    public class ClientThreatSummary
    {
        public int ClientId { get; set; }

        public string CompanyName { get; set; } = "";

        public int OpenIncidentCount { get; set; }

        public long TotalEventCount { get; set; }
        public long EventsLastMinute { get; set; }

        public int ActiveSourceCount { get; set; }

        public int OfflineSourceCount { get; set; }

        public int CriticalIncidentCount { get; set; }
    }
}