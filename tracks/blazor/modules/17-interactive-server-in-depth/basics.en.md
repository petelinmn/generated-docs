---
title: "Blazor: Interactive Server — basics"
lang: en
track: blazor
kind: module
doc: basics
slug: 17-interactive-server-in-depth
part: 3
tags: [blazor, interactive-server, circuit, signalr, scaling, persistent-state]
versions: ".NET 11"
status: draft
updated: 2026-12-14
---

# Blazor: Interactive Server — basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md) · [5. Runnable examples](code/Examples/)

> Prerequisites: [render modes](../08-render-modes/basics.en.md), [state](../09-dependency-injection-and-state/basics.en.md).

## Why it matters

All the state of such an application lives on the server. If you ignore that, the user loses what was typed on a network failure, and the server loses memory to forgotten tabs.

## What a circuit is

A circuit is the session of one tab: the component tree, scoped services and a SignalR connection (usually a WebSocket). The browser sends events, the server sends back markup changes.

| Event | What happens |
|---|---|
| an interactive page is opened | a circuit is created |
| the network drops | the circuit waits for reconnection |
| the connection returns in time | work goes on with the same state |
| the time is up | the circuit is removed |
| a page reload or a closed tab | the current circuit is no longer needed |

## Reconnection

The client reconnects by itself. The project template shows a status window (`ReconnectModal`) that you can adapt to your application.

## Keeping chosen state

A property with `[PersistentState]` survives a pause and eviction of the circuit, an ordinary field does not:

**Code:** [`Ex01_Cart.razor`](code/Examples/Ex01_Cart.razor)

```razor
<button id="add" @onclick="() => Count++">add</button>
<p id="persisted">persisted: @Count</p>
<p id="plain">plain field: @plain</p>
<button id="other" @onclick="() => plain++">add to the field</button>

@code {
    [PersistentState]
    public int Count { get; set; }

    private int plain;
}
```

In the browser: two clicks on "add" and one on "add to the field", then a pause and a resume. `persisted` stays 2, `plain field` is 0 again.

## Beginner mistakes

- Thinking that a component field survives anything.
- Keeping in a scoped service what must survive a page reload.
- Thinking a user has one circuit.

## Related materials

- [Advanced](advanced.en.md)
- [Errors and circuits](../13-error-handling-and-logging/basics.en.md)

## Sources

- [SignalR guidance](https://learn.microsoft.com/aspnet/core/blazor/fundamentals/signalr?view=aspnetcore-11.0)
- [Server-side state management](https://learn.microsoft.com/aspnet/core/blazor/state-management/server?view=aspnetcore-11.0)
