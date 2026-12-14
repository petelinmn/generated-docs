---
title: "A real-time dashboard — the production-ready solution"
lang: en
track: blazor
kind: recipe
doc: advanced
slug: realtime-dashboard
part: 3
tags: [blazor, real-time, background-service, channels, invoke-async, signalr]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# A real-time dashboard — the production-ready solution

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## What an event lacks

An event calls subscribers one by one on the producer's thread, and every notification queues one more render for the component. If data arrives faster than the client can take it, the queue grows.

The solution is a bounded queue per subscriber and reading at its own pace.

## A queue per subscriber

**Code:** [`Ex04_ChannelFeed.cs`](code/Examples/Ex04_ChannelFeed.cs)

```csharp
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
```

`DropOldest` with a capacity of 1 keeps only the newest value: a dashboard needs the state now, not every measurement. If you need each one, raise the capacity and decide what to do on overflow.

## A page with a chart

**Code:** [`Components/Pages/Ex05_StreamDashboard.razor`](code/Examples/Components/Pages/Ex05_StreamDashboard.razor)

```razor
@page "/stream"
@rendermode InteractiveServer
@implements IAsyncDisposable
@inject Ex04_ChannelFeed Feed
@inject TimeProvider Time

<h1>Last @Capacity values</h1>
<svg viewBox="0 0 300 100" width="600" height="200" role="img" aria-label="Recent values">
    <polyline points="@Points" fill="none" stroke="currentColor" />
</svg>
<p id="count">@history.Count</p>

@code {
    private const int Capacity = 30;
    private readonly Queue<Sample> history = new();
    private readonly CancellationTokenSource stop = new();
    private Task reading = Task.CompletedTask;

    // SVG needs a dot as the decimal separator, whatever the culture of the user.
    private string Points => string.Join(' ', history.Select((s, i) =>
        string.Create(CultureInfo.InvariantCulture, $"{i * 10},{100 - s.Value:F1}")));

    protected override void OnAfterRender(bool firstRender)
    {
        if (firstRender)
        {
            reading = ReadAsync(stop.Token);
        }
    }

    private async Task ReadAsync(CancellationToken cancellationToken)
    {
        try
        {
            await foreach (var sample in Feed.SubscribeAsync(cancellationToken: cancellationToken))
            {
                history.Enqueue(sample);
                if (history.Count > Capacity)
                {
                    history.Dequeue();
                }

                StateHasChanged();

                // At most four renders a second; newer samples replace older ones in the queue.
                await Task.Delay(TimeSpan.FromMilliseconds(250), Time, cancellationToken);
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
        catch (Exception exception)
        {
            await DispatchExceptionAsync(exception);
        }
    }

    public async ValueTask DisposeAsync()
    {
        await stop.CancelAsync();
        await reading;
        stop.Dispose();
    }
}
```

What matters here:

- reading starts in `OnAfterRender`, that is, only in interactive mode;
- the loop runs in the component's context, so `InvokeAsync` is not needed;
- `DisposeAsync` cancels the reading and waits for it to end;
- an unexpected exception is passed through `DispatchExceptionAsync` and reaches the usual error handling.

With a producer period of 100 ms the chart was redrawn 11 times in 3 seconds instead of 30.

## Best practices

- One producer per application, not per user.
- Limit the history a component keeps: it is multiplied by the number of tabs.
- Format numbers in SVG and CSS attributes with `CultureInfo.InvariantCulture`.
- Show the time of the last update so that a frozen dashboard is noticeable.

## Common mistakes

- An unbounded queue (`CreateUnbounded`) for slow clients.
- `async void` in an event handler: an exception crashes the process or gets lost.
- Cancelling without awaiting the task: the loop touches resources that are already disposed.

## Related materials

- [The expert solution](expert.en.md)
- [15 · Rendering performance](../../modules/15-rendering-performance/advanced.en.md)

## Sources

- [Channels](https://learn.microsoft.com/dotnet/core/extensions/channels)
- [Component disposal](https://learn.microsoft.com/aspnet/core/blazor/components/component-disposal?view=aspnetcore-11.0)
- [Component rendering](https://learn.microsoft.com/aspnet/core/blazor/components/rendering?view=aspnetcore-11.0)
