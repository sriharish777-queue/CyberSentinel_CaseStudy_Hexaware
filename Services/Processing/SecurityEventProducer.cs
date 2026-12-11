using System;
using System.Threading;
using System.Threading.Tasks;
using Entity;

namespace Services.Processing
{
    public class SecurityEventProducer
    {
        private readonly EventQueue eventQueue;

        private readonly string[] eventTypes =
        {
            "FailedLogin",
            "SuccessfulLogin",
            "UnauthorizedAccess",
            "FileAccess",
            "DataTransfer",
            "MalwareDetected",
            "PrivilegeEscalation"
        };

        private readonly string[] severities =
        {
            "Low",
            "Medium",
            "High",
            "Critical"
        };

        public SecurityEventProducer(EventQueue eventQueue)
        {
            this.eventQueue = eventQueue;
        }

        public async Task ProduceAsync(
            LogSource source,
            CancellationToken cancellationToken)
        {
            try
            {
                while (!cancellationToken.IsCancellationRequested)
                {
                    int randomValue = Random.Shared.Next(100);

                    if (randomValue < 15)
                    {
                        await GenerateAttackSequenceAsync(
                            source.SourceId,
                            cancellationToken);
                    }
                    else
                    {
                        string eventType = eventTypes[
                            Random.Shared.Next(eventTypes.Length)];

                        string severity = severities[
                            Random.Shared.Next(severities.Length)];

                        await GenerateEventAsync(
                            source.SourceId,
                            eventType,
                            severity,
                            cancellationToken);
                    }

                    await Task.Delay(
                        Random.Shared.Next(200, 1000),
                        cancellationToken);
                }
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                // Producer stopped normally
            }
        }

        private async Task GenerateEventAsync(
            int sourceId,
            string eventType,
            string severity,
            CancellationToken cancellationToken)
        {
            SecurityEvent securityEvent = new SecurityEvent
            {
                SourceId = sourceId,
                EventType = eventType,
                Severity = severity,
                RawMessage = $"Simulated {eventType} event",
                OccurredAt = DateTime.UtcNow
            };

            await eventQueue.EnqueueAsync(
                securityEvent,
                cancellationToken);
        }

        private async Task GenerateAttackSequenceAsync(
            int sourceId,
            CancellationToken cancellationToken)
        {
            string[] attackSequence =
            {
                "FailedLogin",
                "FailedLogin",
                "FailedLogin",
                "FailedLogin",
                "FailedLogin",
                "SuccessfulLogin",
                "PrivilegeEscalation",
                "UnauthorizedAccess"
            };

            foreach (string eventType in attackSequence)
            {
                await GenerateEventAsync(
                    sourceId,
                    eventType,
                    "High",
                    cancellationToken);

                await Task.Delay(
                    100,
                    cancellationToken);
            }
        }
    }
}