using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Entity;
using Dao;
using Services.Operations;

namespace Services.Processing
{
    public class EventProcessingService
    {
        private readonly ICyberSentinelDao dao;

        private readonly IngestEventService ingestEventService;

        private int running;

        public EventProcessingService(
            ICyberSentinelDao dao,
            IngestEventService ingestEventService)
        {
            this.dao = dao;
            this.ingestEventService = ingestEventService;
        }

        public async Task RunSimulationAsync(
            int durationSeconds = 30,
            int workerCount = 4)
        {
            if (durationSeconds <= 0)
            {
                throw new ArgumentException(
                    "Duration must be greater than zero");
            }

            if (workerCount <= 0)
            {
                throw new ArgumentException(
                    "Worker count must be greater than zero");
            }

            if (Interlocked.CompareExchange(
                ref running, 1, 0) != 0)
            {
                throw new InvalidOperationException(
                    "Simulation is already running");
            }

            try
            {
                List<LogSource> sources =
                    dao.GetAllLogSources()
                        .Where(s => s.Status == "Active")
                        .ToList();

                if (sources.Count == 0)
                {
                    Console.WriteLine(
                        "No active log sources available");

                    return;
                }

                // Partition queues by SourceId.
                // Each source always uses the same worker.

                EventQueue[] queues =
                    new EventQueue[workerCount];

                EventWorker[] workers =
                    new EventWorker[workerCount];

                List<Task> producerTasks = new();

                List<Task> workerTasks = new();

                using CancellationTokenSource cts =
                    new CancellationTokenSource();

                Console.WriteLine(
                    "\n===== EVENT SIMULATION STARTED =====");

                Console.WriteLine(
                    $"Active Sources: {sources.Count}");

                Console.WriteLine(
                    $"Workers: {workerCount}");

                Console.WriteLine(
                    $"Duration: {durationSeconds} seconds");

                for (int i = 0; i < workerCount; i++)
                {
                    queues[i] = new EventQueue(1000);

                    workers[i] = new EventWorker(
                        queues[i],
                        ingestEventService);

                    int workerId = i + 1;

                    EventWorker worker = workers[i];

                    workerTasks.Add(
                        Task.Run(() =>
                            worker.ProcessAsync(
                                workerId,
                                CancellationToken.None)));
                }

                cts.CancelAfter(
                    TimeSpan.FromSeconds(durationSeconds));

                foreach (LogSource source in sources)
                {
                    int queueIndex =
                        (int)((uint)source.SourceId %
                        (uint)workerCount);

                    SecurityEventProducer producer =
                        new SecurityEventProducer(
                            queues[queueIndex]);

                    producerTasks.Add(
                        Task.Run(() =>
                            producer.ProduceAsync(
                                source,
                                cts.Token)));
                }

                try
                {
                    // Wait until producers finish

                    await Task.WhenAll(producerTasks);
                }
                finally
                {
                    // Prevent additional events from entering

                    foreach (EventQueue queue in queues)
                    {
                        queue.Complete();
                    }

                    // Process remaining queued events

                    await Task.WhenAll(workerTasks);
                }

                long totalProcessed =
                    workers.Sum(w => w.ProcessedCount);

                long totalFailed =
                    workers.Sum(w => w.FailedCount);

                Console.WriteLine(
                    "\n===== SIMULATION COMPLETED =====");

                Console.WriteLine(
                    $"Processed Events: {totalProcessed}");

                Console.WriteLine(
                    $"Failed Events: {totalFailed}");

                Console.WriteLine(
                    "All workers stopped successfully");
            }
            finally
            {
                Interlocked.Exchange(ref running, 0);
            }
        }
    }
}