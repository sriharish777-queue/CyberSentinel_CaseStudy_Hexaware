using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Threading.Channels;
using Entity;

namespace Services.Processing
{
    public class EventQueue
    {
        private readonly Channel<SecurityEvent> channel;

        public EventQueue(int capacity = 1000)
        {
            BoundedChannelOptions options =
                new BoundedChannelOptions(capacity)
                {
                    FullMode = BoundedChannelFullMode.Wait,
                    SingleReader = false,
                    SingleWriter = false
                };

            channel =
                Channel.CreateBounded<SecurityEvent>(options);
        }

        public async ValueTask EnqueueAsync(
            SecurityEvent securityEvent,
            CancellationToken cancellationToken)
        {
            await channel.Writer.WriteAsync(
                securityEvent,
                cancellationToken);
        }

        public IAsyncEnumerable<SecurityEvent> ReadAllAsync(
            CancellationToken cancellationToken)
        {
            return channel.Reader.ReadAllAsync(
                cancellationToken);
        }

        public bool TryRead(out SecurityEvent? item) => channel.Reader.TryRead(out item);

        public void Complete()
        {
            channel.Writer.TryComplete();
        }
    }
}