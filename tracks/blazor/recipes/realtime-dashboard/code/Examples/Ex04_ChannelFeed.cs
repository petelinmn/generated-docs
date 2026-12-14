// Example: every subscriber gets its own bounded queue and reads at its own speed.
// Module: blazor/recipes/realtime-dashboard (advanced)
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Threading.Channels;

namespace Examples;

public sealed class Ex04_ChannelFeed
{
    private readonly ConcurrentDictionary<Channel<Sample>, byte> subscribers = new();

    public int Subscribers => subscribers.Count;

    public void Publish(Sample sample)
    {
        foreach (var channel in subscribers.Keys)
        {
            // Never blocks: a full queue drops its oldest item.
            channel.Writer.TryWrite(sample);
        }
    }

    public async IAsyncEnumerable<Sample> SubscribeAsync(
        int capacity = 1,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var channel = Channel.CreateBounded<Sample>(
            new BoundedChannelOptions(capacity) { FullMode = BoundedChannelFullMode.DropOldest });
        subscribers.TryAdd(channel, 0);
        try
        {
            await foreach (var sample in channel.Reader.ReadAllAsync(cancellationToken))
            {
                yield return sample;
            }
        }
        finally
        {
            subscribers.TryRemove(channel, out _);
        }
    }
}
