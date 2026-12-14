---
title: "Blazor: Interactive Server — advanced"
lang: en
track: blazor
kind: module
doc: advanced
slug: 17-interactive-server-in-depth
part: 3
tags: [blazor, interactive-server, circuit, signalr, scaling, persistent-state]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: Interactive Server — advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

## Shared data and a foreign thread

A singleton service is visible to all circuits, so it is convenient for broadcasting updates:

**Code:** [`Ex02_Announcer.cs`](code/Examples/Ex02_Announcer.cs), [`Ex02_Board.razor`](code/Examples/Ex02_Board.razor)

```csharp
namespace Examples;

public sealed class Ex02_Announcer
{
    public event Action<string>? Announced;

    public void Announce(string message) => Announced?.Invoke(message);
}
```

```razor
@implements IDisposable
@inject Ex02_Announcer Announcer

<input id="text" @bind="text" />
<button id="send" @onclick="() => Announcer.Announce(text)">send to everyone</button>
<p id="last">@last</p>

@code {
    private string text = "";
    private string last = "";

    protected override void OnInitialized() => Announcer.Announced += OnAnnounced;

    // The event arrives on the sender's thread: switch to this circuit first.
    private void OnAnnounced(string message) => _ = InvokeAsync(() =>
    {
        last = message;
        StateHasChanged();
    });

    public void Dispose() => Announcer.Announced -= OnAnnounced;
}
```

A message sent from one tab appears in another. Three rules:

- the event arrives on the sender's thread: switch with `InvokeAsync`;
- unsubscribe in `Dispose`, otherwise the singleton keeps the component alive;
- make the data in a singleton thread-safe.

## CircuitHandler

A handler receives the life events of a circuit:

**Code:** [`Ex03_CircuitCounter.cs`](code/Examples/Ex03_CircuitCounter.cs)

```csharp
using Microsoft.AspNetCore.Components.Server.Circuits;

namespace Examples;

public sealed class CircuitStats
{
    private int open;
    private int connected;

    public int Open => open;
    public int Connected => connected;

    public void AddOpen(int delta) => Interlocked.Add(ref open, delta);
    public void AddConnected(int delta) => Interlocked.Add(ref connected, delta);
}

public sealed class Ex03_CircuitCounter(CircuitStats stats) : CircuitHandler
{
    public override Task OnCircuitOpenedAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        stats.AddOpen(1);
        return Task.CompletedTask;
    }

    public override Task OnConnectionUpAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        stats.AddConnected(1);
        return Task.CompletedTask;
    }

    public override Task OnConnectionDownAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        stats.AddConnected(-1);
        return Task.CompletedTask;
    }

    public override Task OnCircuitClosedAsync(Circuit circuit, CancellationToken cancellationToken)
    {
        stats.AddOpen(-1);
        return Task.CompletedTask;
    }
}
```

```csharp
builder.Services.AddSingleton<CircuitStats>();
builder.Services.AddScoped<CircuitHandler, Ex03_CircuitCounter>();
```

A handler is registered as scoped if it needs state per circuit, and as singleton for shared state. An exception in its methods is fatal to the circuit.

## Scaling

- The circuit state exists only on the server that created it: several servers need session affinity.
- Azure SignalR Service is not required, but it takes over the connections.
- Memory grows with the number of tabs: keep in components only what the screen needs.
- Load-test with real connections, not only with HTTP requests of the page.

## Best practices

- Read large data in portions; do not keep whole tables in fields.
- Run long operations outside the circuit and send the result as an event.
- The `aspnetcore.components.circuit.*` metrics show how many circuits are open.

## Common mistakes

- `StateHasChanged` from a foreign thread without `InvokeAsync`.
- A subscription to a singleton without unsubscribing.
- A load balancer without sticky sessions.

## Related materials

- [Expert](expert.en.md)
- [Blazor metrics](../13-error-handling-and-logging/expert.en.md)

## Sources

- [Server-side hosting](https://learn.microsoft.com/aspnet/core/blazor/host-and-deploy/server?view=aspnetcore-11.0)
- [Synchronization context](https://learn.microsoft.com/aspnet/core/blazor/components/synchronization-context?view=aspnetcore-11.0)
