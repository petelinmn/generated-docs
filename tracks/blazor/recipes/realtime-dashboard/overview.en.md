---
title: "Recipe: a real-time dashboard"
lang: en
track: blazor
kind: recipe
doc: overview
slug: realtime-dashboard
part: 3
levels: [1, 2, 3, 4, 5]
tags: [blazor, real-time, background-service, channels, invoke-async, signalr]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Recipe: a real-time dashboard

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A page that updates itself when a background service gets new data. Blazor Server needs no separate hub for this: a component subscribes to a source object, and the markup changes go to the browser over the already open connection.

## Key ideas

- The source is a singleton, the producer is a `BackgroundService`.
- An update from another thread goes through `InvokeAsync`.
- The subscription is removed in `Dispose`.
- The render rate is limited: a screen does not need hundreds of frames a second.

## Minimal example

```razor
@implements IDisposable
@inject Ex01_MetricsFeed Feed

<p>@value</p>

@code {
    private double value;

    protected override void OnInitialized() => Feed.Published += OnSample;

    private void OnSample(Sample sample) =>
        _ = InvokeAsync(() => { value = sample.Value; StateHasChanged(); });

    public void Dispose() => Feed.Published -= OnSample;
}
```

## When to use it, and when not

- ✅ Monitoring, job statuses, trading and operations dashboards.
- ✅ The data appears on the server and matters to open pages.
- ❌ The data changes once an hour: a button or a timer is enough.
- ❌ A WebAssembly client: it has no access to server objects and needs SignalR or another channel.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | the source, the producer, the subscription |
| [2. Advanced](advanced.en.md) | a rate-limited stream and a chart |
| [3. Expert](expert.en.md) | scaling and gotchas |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | 10 questions and 3 tasks |
| [5. Runnable examples](code/Examples/) | the application and [solutions](code/Solutions/) |
| 6. Tests | `/learn blazor realtime-dashboard level 6` |

## Related materials

- [05 · Lifecycle](../../modules/05-lifecycle/overview.en.md)
- [17 · Interactive Server in depth](../../modules/17-interactive-server-in-depth/overview.en.md)
- [15 · Rendering performance](../../modules/15-rendering-performance/overview.en.md)
