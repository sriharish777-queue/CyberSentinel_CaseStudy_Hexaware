using Entity;
using Services.Operations;
namespace Services.Processing;
public class EventWorker
{
    private readonly EventQueue eventQueue;
    private readonly IngestEventService ingestEventService;
    private long processedCount, failedCount;
    public EventWorker(EventQueue eventQueue, IngestEventService ingestEventService)
    { this.eventQueue = eventQueue; this.ingestEventService = ingestEventService; }
    public long ProcessedCount => Interlocked.Read(ref processedCount);
    public long FailedCount => Interlocked.Read(ref failedCount);
    public async Task ProcessAsync(int workerId, CancellationToken cancellationToken)
    {
        try
        {
            await foreach (var first in eventQueue.ReadAllAsync(cancellationToken))
            {
                var batch = new List<SecurityEvent> { first };
                // Briefly buffer arrivals; drain up to 100 per SQL batch.
                await Task.Delay(50, cancellationToken);
                while (batch.Count < 100 && eventQueue.TryRead(out var next)) batch.Add(next!);
                try
                {
                    int accepted = ingestEventService.IngestBatch(batch);
                    Interlocked.Add(ref processedCount, accepted);
                    Interlocked.Add(ref failedCount, batch.Count - accepted);
                }
                catch (Exception ex)
                {
                    Interlocked.Add(ref failedCount, batch.Count);
                    Console.WriteLine($"Worker {workerId}: batch processing error (events may already be persisted): {ex.Message}");
                }
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested) { }
    }
}
