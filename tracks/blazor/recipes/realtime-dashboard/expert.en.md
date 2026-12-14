---
title: "A real-time dashboard — scale and edge cases"
lang: en
track: blazor
kind: recipe
doc: expert
slug: realtime-dashboard
part: 3
tags: [blazor, real-time, background-service, channels, invoke-async, signalr]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# A real-time dashboard — scale and edge cases

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## Under the hood

A change of component state builds a new render tree, and only the difference goes to the client. Every circuit has its own synchronization context: `InvokeAsync` queues work into it, so component code does not run in parallel with itself.

## Several server instances

A singleton lives inside a process. On two instances the producer starts twice, and tabs of different users see different data. Options:

- a shared source (a message broker, Redis Pub/Sub, a database change feed) that every instance subscribes to;
- one separate producer process that publishes into that source;
- for WebAssembly and mobile clients, a SignalR hub with a backplane or Azure SignalR Service.

The Blazor Server connection itself requires a client to stick to an instance (sticky sessions).

## Reference table

| Task | Means |
|---|---|
| background work | `BackgroundService` |
| a period without overlapping runs | `PeriodicTimer` |
| update from another thread | `InvokeAsync` + `StateHasChanged` |
| pass an exception on | `DispatchExceptionAsync` |
| a bounded queue | `Channel.CreateBounded` |
| a stream of values | `IAsyncEnumerable<T>` |
| release a subscription | `IDisposable`, `IAsyncDisposable` |
| only in interactive mode | `RendererInfo.IsInteractive`, `OnAfterRender` |

## Gotchas

### Gotcha: subscribing during prerendering

Static rendering calls `OnInitialized` too. Subscribing there is pointless, hence the `IsInteractive` check.

### Gotcha: an unhandled exception in `ExecuteAsync`

By default it stops the whole host (`BackgroundServiceExceptionBehavior.StopHost`). Catch expected errors inside the loop.

### Gotcha: a slow event subscriber

The handler runs on the producer's thread. Move anything long into `InvokeAsync` or a queue.

### Gotcha: a comma in SVG

In a culture with a decimal comma `@value` gives `1,5`, and the chart breaks without any error.

## Trade-offs and alternatives

- **Event or channel.** An event is simpler; a channel separates the speeds of the producer and the consumer.
- **Push or polling.** Polling with a timer survives restarts without subscriptions and is enough for rare changes.
- **Blazor Server or a SignalR hub.** A hub serves any client but needs connection and reconnection code.

## Interview questions

**1. Why `InvokeAsync`?**

<details><summary>Answer</summary>

To run code in the component's synchronization context.

</details>

**2. Why is the source a singleton?**

<details><summary>Answer</summary>

It is shared by all connections and lives as long as the application.

</details>

**3. What is the danger of subscribing without unsubscribing?**

<details><summary>Answer</summary>

A memory leak and updates of a removed component.

</details>

**4. What does `DropOldest` do?**

<details><summary>Answer</summary>

With a full queue it throws away the oldest item.

</details>

**5. Where do you start reading a stream and why?**

<details><summary>Answer</summary>

In `OnAfterRender`: it is not called during prerendering.

</details>

**6. Why is `PeriodicTimer` handier than `System.Threading.Timer`?**

<details><summary>Answer</summary>

It is awaited, so processing does not overlap.

</details>

**7. What happens with two instances?**

<details><summary>Answer</summary>

Two independent producers and different data.

</details>

**8. Do you need your own hub in Blazor Server?**

<details><summary>Answer</summary>

No: the connection already exists.

</details>

**9. How do you limit the render rate?**

<details><summary>Answer</summary>

A pause in the reading loop or throttling in the handler.

</details>

**10. What happens to an exception in `ExecuteAsync`?**

<details><summary>Answer</summary>

By default the host stops.

</details>

## Related materials

- [17 · Interactive Server in depth](../../modules/17-interactive-server-in-depth/expert.en.md)
- [Roadmap](../../overview.en.md)

## Sources

- [Blazor SignalR guidance](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/signalr?view=aspnetcore-11.0)
- [SignalR scale-out](https://learn.microsoft.com/aspnet/core/signalr/scale?view=aspnetcore-11.0)
- [Background tasks with hosted services](https://learn.microsoft.com/aspnet/core/fundamentals/host/hosted-services?view=aspnetcore-11.0)
