---
title: "Blazor: Interactive Server in depth"
lang: en
track: blazor
kind: module
doc: overview
slug: 17-interactive-server-in-depth
part: 3
levels: [1, 2, 3, 4, 5]
tags: [blazor, interactive-server, circuit, signalr, scaling, persistent-state]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: Interactive Server in depth

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

In Interactive Server every open tab is a circuit: component objects and services in server memory plus a SignalR connection. So it matters to understand when a circuit is created, what happens when the connection drops and how much memory it takes.

## Key ideas

- One user with three tabs is three circuits.
- When the connection drops, the circuit waits for the client (3 minutes by default).
- A pause frees the server, and `[PersistentState]` keeps the chosen state.
- Singleton services are shared by everyone; updating another circuit's component goes through `InvokeAsync`.
- Several servers require session affinity (sticky sessions).

## Minimal example

```csharp
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents(options =>
    {
        options.DisconnectedCircuitRetentionPeriod = TimeSpan.FromMinutes(5);
    });
```

## When to use it, and when not

- ✅ Internal applications and admin panels with a predictable number of users.
- ✅ Direct access to data and secrets on the server.
- ❌ Millions of anonymous visitors on public pages.
- ❌ Clients with high network latency and frequent events.

## Material levels

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | circuit, reconnection, state |
| [2. Advanced](advanced.en.md) | shared data, `CircuitHandler`, scaling |
| [3. Expert](expert.en.md) | settings, pause, gotchas |
| [4. Quiz](quiz.en.md) and [exercises](exercises.en.md) | 10 questions and 3 tasks |
| [5. Runnable examples](code/Examples/) | components, handlers and [solutions](code/Solutions/) |
| 6. Tests | `/learn blazor 17 level 6` |

## Related materials

- Prerequisites: [08 · Render modes](../08-render-modes/overview.en.md), [09 · DI and state](../09-dependency-injection-and-state/overview.en.md)
- Next: [18 · Security](../18-security/overview.en.md)
- [C#: concurrency](../../../csharp/modules/18-concurrency/overview.en.md)
- [19 · Deploying Blazor](../19-deployment/overview.en.md)
- [Recipe: a real-time dashboard](../../recipes/realtime-dashboard/overview.en.md)
