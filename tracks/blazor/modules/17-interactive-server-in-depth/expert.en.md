---
title: "Blazor: Interactive Server — expert"
lang: en
track: blazor
kind: module
doc: expert
slug: 17-interactive-server-in-depth
part: 3
tags: [blazor, interactive-server, circuit, signalr, scaling, persistent-state]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: Interactive Server — expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## Under the hood

Every circuit has its own synchronization context: the code of its components runs one piece at a time, but on different pool threads. The server sends change batches and waits for acknowledgements; only a set number may stay unacknowledged, after which rendering pauses. Incoming messages (events and calls from JavaScript) pass through the chain of `CircuitHandler`:

**Code:** [`Ex04_ActivityTimer.cs`](code/Examples/Ex04_ActivityTimer.cs)

```csharp
using System.Diagnostics;
using Microsoft.AspNetCore.Components.Server.Circuits;
using Microsoft.Extensions.Logging;

namespace Examples;

public sealed class Ex04_ActivityTimer(ILogger<Ex04_ActivityTimer> logger) : CircuitHandler
{
    public override Func<CircuitInboundActivityContext, Task> CreateInboundActivityHandler(
        Func<CircuitInboundActivityContext, Task> next) => async context =>
    {
        var started = Stopwatch.GetTimestamp();
        await next(context);
        var elapsed = Stopwatch.GetElapsedTime(started);
        if (elapsed > TimeSpan.FromMilliseconds(100))
        {
            logger.LogWarning("Slow activity in circuit {CircuitId}: {Elapsed}", context.Circuit.Id, elapsed);
        }
    };
}
```

## Pause and resume

A circuit can be paused from JavaScript: the state is saved and server memory is freed.

```javascript
await Blazor.pauseCircuit();
// later
await Blazor.resumeCircuit();
```

After resuming, a new circuit is created and initialized with the saved state: properties with `[PersistentState]` and registered services are restored. Restoring is not guaranteed, and a full page reload loses the state. In .NET 11 pausing a hidden tab can be turned on by the `Microsoft.AspNetCore.Components.Server.AutoPause` package (`AddAutoPause`, a delay of 2 minutes by default).

## Reference table

Defaults in .NET 11:

| `CircuitOptions` setting | Value |
|---|---|
| `DisconnectedCircuitRetentionPeriod` | 3 minutes |
| `DisconnectedCircuitMaxRetained` | 100 |
| `JSInteropDefaultCallTimeout` | 1 minute |
| `MaxBufferedUnacknowledgedRenderBatches` | 10 |
| `PersistedCircuitInMemoryMaxRetained` | 1000 |
| `PersistedCircuitInMemoryRetentionPeriod` | 2 hours |
| `PersistedCircuitDistributedRetentionPeriod` | 8 hours |

| SignalR setting | Value |
|---|---|
| `MaximumReceiveMessageSize` | 32 KB |
| `ClientTimeoutInterval` | 30 seconds |
| `KeepAliveInterval` | 15 seconds |
| `HandshakeTimeout` | 15 seconds |

The timeout must be at least two keep-alive intervals.

## Gotchas

### Gotcha: a large value from JavaScript

One incoming message is limited to 32 KB. Pass large data from JavaScript as a stream (`IJSStreamReference`), not as a string.

### Gotcha: a heavy handler blocks the tab

While a handler is busy with synchronous work, the other events of this circuit wait in a queue.

### Gotcha: `[PersistentState]` and a file field

Binding `<input type="file">` to such a property causes an error that terminates the circuit; keep the file name in a separate property.

### Gotcha: scoped is not "per request"

A scoped service lives as long as the circuit. A `DbContext` created this way is used for a very long time: take `IDbContextFactory<TContext>`.

## Trade-offs and alternatives

- **Keeping disconnected circuits for long** is convenient for the user but holds memory.
- **A pause** saves memory at the price of recreating components.
- **WebAssembly or Auto** take load off the server but require an API.

## Interview questions

**1. What is a circuit?**

<details><summary>Answer</summary>

The server-side state of one interactive tab and its connection.

</details>

**2. How long does a disconnected circuit wait?**

<details><summary>Answer</summary>

3 minutes by default (and no more than 100 of them).

</details>

**3. What survives a pause?**

<details><summary>Answer</summary>

Only what is saved: `[PersistentState]` and registered services.

</details>

**4. Why sticky sessions?**

<details><summary>Answer</summary>

A circuit exists on one particular server.

</details>

**5. How do you update a component from a background event?**

<details><summary>Answer</summary>

Through `InvokeAsync` and `StateHasChanged`.

</details>

**6. Why is a scoped `DbContext` a problem?**

<details><summary>Answer</summary>

It lives as long as the circuit and may be used concurrently.

</details>

**7. How do you count active sessions?**

<details><summary>Answer</summary>

A `CircuitHandler` or the circuit metrics.

</details>

**8. What does `MaximumReceiveMessageSize` limit?**

<details><summary>Answer</summary>

The size of one incoming hub message; 32 KB by default.

</details>

**9. Do two handlers of one circuit run in parallel?**

<details><summary>Answer</summary>

Not in terms of threads, but they can interleave between `await`s.

</details>

**10. What happens to a singleton subscription after the tab is closed?**

<details><summary>Answer</summary>

Without unsubscribing, the component and its state stay in memory.

</details>

## Related materials

- Next: 18 · Security, in the [roadmap](../../overview.en.md)
- [C#: concurrency](../../../csharp/modules/18-concurrency/expert.en.md)

## Sources

- [SignalR guidance](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/signalr?view=aspnetcore-11.0)
- [Server-side state management](https://learn.microsoft.com/aspnet/core/blazor/state-management/server?view=aspnetcore-11.0)
- [`CircuitOptions`](https://learn.microsoft.com/dotnet/api/microsoft.aspnetcore.components.server.circuitoptions)
