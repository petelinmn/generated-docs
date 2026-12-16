---
title: "Multiplayer"
lang: en
track: unity
kind: module
doc: overview
slug: 16-multiplayer
part: 3
levels: [1, 2, 3, 4]
tags: [unity, multiplayer, netcode, server-authority, prediction]
versions: "Unity 6.7 LTS; models: .NET SDK 11"
status: draft
updated: 2026-12-16
---

# Multiplayer

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

Most often the **server is authoritative**: clients send input, the server decides. So as not to feel the delay, the client **predicts** its actions and corrects itself by the server answer.

## Key ideas

- The server is authoritative
- State and events differ
- Predict and reconcile
- The client is not trusted
- Test with a bad network

## Minimal example

```csharp
// Client-side prediction with server reconciliation, one axis, latency of 3 ticks.
const int Latency = 3;
var toServer = new Queue<(int Seq, int Move, int Arrives)>();
var toClient = new Queue<(int Seq, int Position, int Arrives)>();
var pending = new List<(int Seq, int Move)>();
int server = 0, client = 0;

for (var tick = 1; tick <= 12; tick++)
{
    if (tick <= 5)                                   // the player presses "right" for 5 ticks
    {
        client += 1;                                 // predict immediately
        pending.Add((tick, 1));
        toServer.Enqueue((tick, 1, tick + Latency));
    }
    while (toServer.TryPeek(out var input) && input.Arrives == tick)
    {
        toServer.Dequeue();
        server += input.Seq == 3 ? 0 : input.Move;   // the server says: a wall blocked move 3
        toClient.Enqueue((input.Seq, server, tick + Latency));
    }
    while (toClient.TryPeek(out var state) && state.Arrives == tick)
    {
        toClient.Dequeue();
        pending.RemoveAll(p => p.Seq <= state.Seq);
        var corrected = state.Position + pending.Sum(p => p.Move);   // replay unconfirmed input
        if (corrected != client) Console.WriteLine($"tick {tick}: correction {client} -> {corrected}");
        client = corrected;
    }
    Console.WriteLine($"tick {tick,2}: client {client}, server {server}");
}
```

```text
tick  1: client 1, server 0
tick  2: client 2, server 0
tick  3: client 3, server 0
tick  4: client 4, server 1
tick  5: client 5, server 2
tick  6: client 5, server 2
tick  7: client 5, server 3
tick  8: client 5, server 4
tick 9: correction 5 -> 4
tick  9: client 4, server 4
tick 10: client 4, server 4
tick 11: client 4, server 4
tick 12: client 4, server 4
```

## When you need this

- **Needed:** a networked game.
- **In advance:** network architecture is hard to add later.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | roles and Netcode |
| [2. Advanced](advanced.en.md) | prediction, interpolation, trust |
| [3. Expert](expert.en.md) | ticks, latency, transport |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: build and CI](../17-build-and-ci/overview.en.md)
- [Physics](../04-physics/overview.en.md)
- [Computer networks](../../../networks/overview.en.md)
- [Distributed systems](../../../distributed-systems/overview.en.md)
- [Track glossary](../../glossary.en.md)
