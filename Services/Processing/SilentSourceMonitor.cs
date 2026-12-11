using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Dao;
using Entity;
using Services.Analytics;
using Services.InMemory;
using Services.Operations;

namespace Services.Processing
{
    public class SilentSourceMonitor
    {
        private readonly ICyberSentinelDao dao;

        private readonly CorrelationState correlationState;

        private readonly EvaluateCorrelationService
            evaluateCorrelationService;

        private readonly RaiseIncidentService
            raiseIncidentService;

        private readonly GetSilentSourcesService
            silentSourcesService;

        public SilentSourceMonitor(
            ICyberSentinelDao dao,
            CorrelationState correlationState,
            EvaluateCorrelationService evaluateCorrelationService,
            RaiseIncidentService raiseIncidentService)
        {
            this.dao = dao;

            this.correlationState = correlationState;

            this.evaluateCorrelationService =
                evaluateCorrelationService;

            this.raiseIncidentService =
                raiseIncidentService;

            silentSourcesService =
                new GetSilentSourcesService();
        }

        // Scheduled background monitoring

        public async Task RunAsync(
            CancellationToken cancellationToken)
        {
            using PeriodicTimer timer =
                new PeriodicTimer(
                    TimeSpan.FromSeconds(30));

            try
            {
                // Initialize and check immediately

                RunSweepSafely();

                while (await timer.WaitForNextTickAsync(
                    cancellationToken))
                {
                    RunSweepSafely();
                }
            }
            catch (OperationCanceledException)
                when (cancellationToken.IsCancellationRequested)
            {
                // Normal application shutdown
            }
        }

        private void RunSweepSafely()
        {
            try
            {
                SweepSilentSources();
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"Silent-source monitor error: {ex.Message}");
            }
        }

        // Detect silent sources

        public void SweepSilentSources()
        {
            CorrelationRule? silentRule =
                dao.GetAllCorrelationRules()
                    .FirstOrDefault(r =>
                        r.RuleName == "Silent Source Detection");

            if (silentRule == null)
            {
                throw new InvalidOperationException(
                    "Silent Source Detection rule not found.");
            }

            List<LogSource> sources =
                dao.GetAllLogSources();

            foreach (LogSource source in sources)
            {
                evaluateCorrelationService.InitializeSource(
                    source.SourceId);
            }

            Dictionary<int, DateTime> lastEventTimes =
                correlationState.GetLastEventTimes();

            List<LogSource> silentSources =
                silentSourcesService.GetSilentSources(
                    sources,
                    lastEventTimes,
                    TimeSpan.FromMinutes(5));

            foreach (LogSource source in silentSources)
            {
                try
                {
                    LogSource? currentSource =
                        dao.GetLogSourceById(source.SourceId);

                    if (currentSource == null ||
                        currentSource.Status != "Active")
                    {
                        continue;
                    }

                    DateTime? lastEventTime =
                        correlationState.GetLastEventTime(
                            source.SourceId);

                    if (!lastEventTime.HasValue)
                    {
                        continue;
                    }

                    if (DateTime.UtcNow - lastEventTime.Value
                        < TimeSpan.FromMinutes(5))
                    {
                        continue;
                    }

                    // Raise a low-severity incident

                    int incidentId =
                        raiseIncidentService.RaiseIncident(
                            source.ClientId,
                            silentRule.RuleId,
                            "Low");

                    // Update source status in database

                    dao.UpdateLogSourceStatus(
                        source.SourceId,
                        "Offline");

                    Console.WriteLine(
                        "\n===== SILENT SOURCE ALERT =====");

                    Console.WriteLine(
                        $"Source ID: {source.SourceId}");

                    Console.WriteLine(
                        $"Source Name: {source.SourceName}");

                    Console.WriteLine(
                        $"Last Event: {lastEventTime.Value}");

                    Console.WriteLine(
                        "Status: Offline");

                    Console.WriteLine(
                        "Severity: Low");

                    Console.WriteLine(
                        $"Incident ID: {incidentId}");

                    Console.WriteLine(
                        "================================");
                }
                catch (Exception ex)
                {
                    Console.WriteLine(
                        $"Source {source.SourceId}: {ex.Message}");
                }
            }
        }
    }
}