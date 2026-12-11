using System;
using System.Collections.Generic;
using Entity;
using Dao;

namespace Services.Operations
{
    public class SimulateEventsService
    {
        private readonly ICyberSentinelDao dao;

        private readonly IngestEventService ingestEventService;

        private readonly Random random = new Random();

        public SimulateEventsService(
            ICyberSentinelDao dao,
            IngestEventService ingestEventService)
        {
            this.dao = dao;
            this.ingestEventService = ingestEventService;
        }

        public int SimulateEvents()
        {
            string[] eventTypes =
            {
                "FailedLogin",
                "SuccessfulLogin",
                "UnauthorizedAccess",
                "FileAccess",
                "DataTransfer",
                "MalwareDetected",
                "PrivilegeEscalation"
            };

            string[] severities =
            {
                "Low",
                "Medium",
                "High",
                "Critical"
            };

            List<LogSource> sources =
                dao.GetAllLogSources();

            int generatedCount = 0;

            foreach (LogSource source in sources)
            {
                if (source.Status != "Active")
                {
                    continue;
                }

                DateTime time =
                    DateTime.UtcNow.AddSeconds(-20);

                for (int i = 0; i < 13; i++)
                {
                    string eventType =
                        eventTypes[random.Next(eventTypes.Length)];

                    string severity =
                        severities[random.Next(severities.Length)];

                    ingestEventService.IngestEvent(
                        source.SourceId,
                        eventType,
                        severity,
                        eventType + " detected",
                        time.AddSeconds(i));

                    generatedCount++;
                }

                // Simulate brute force detection

                for (int i = 0; i < 5; i++)
                {
                    ingestEventService.IngestEvent(
                        source.SourceId,
                        "FailedLogin",
                        "High",
                        "Invalid password",
                        time.AddSeconds(13 + i));

                    generatedCount++;
                }

                ingestEventService.IngestEvent(
                    source.SourceId,
                    "SuccessfulLogin",
                    "High",
                    "Login successful",
                    time.AddSeconds(18));

                generatedCount++;

                ingestEventService.IngestEvent(
                    source.SourceId,
                    "PrivilegeEscalation",
                    "Critical",
                    "Privilege escalation detected",
                    time.AddSeconds(19));

                generatedCount++;
            }

            return generatedCount;
        }
    }
}