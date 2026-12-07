---
title: "Orleans"
lang: en
track: system-design
kind: library
doc: overview
slug: orleans
part: 3
levels: [1, 2, 3, 4]
tags: [orleans, actor-model, virtual-actors, distributed-systems, concurrency]
versions: "Orleans 10.4.2, .NET 11"
status: draft
updated: 2026-12-07
---

# Orleans

🌐 [Русский](overview.ru.md) · **English**

> Orleans is a .NET framework for distributed applications built on the virtual actor model: an object with an identity always exists, and the cluster decides where to activate it.

## In short

An Orleans actor is a grain, and a process hosting grains is a silo. Grains are never created or destroyed explicitly: you address them by key. All examples ran on Orleans 10.4.2 and .NET 11, with a silo in a single process on free ports.

## Key ideas

- Type and key identify a grain; a reference does not mean the object is in memory.
- A grain processes requests one at a time, even across `await`.
- Fields are lost on deactivation; only written state is durable.
- Arguments are copied, and types need a serializer.
- Mutual calls between non-reentrant grains end in a timeout.

## Minimal example

```csharp
public interface ICounter : IGrainWithStringKey { Task<int> Add(); }

public sealed class Counter : Grain, ICounter
{
    private int _value;
    public Task<int> Add() => Task.FromResult(++_value);
}

// usage: await grains.GetGrain<ICounter>("a").Add();
```

## When to use and when not

| Situation | Solution |
|---|---|
| Many independent stateful entities: sessions, devices, game rooms | Orleans |
| A stateless HTTP service over a database | plain ASP.NET Core |
| Analytics across all entities at once | a database or stream processing |
| A long reliable multi-step process | a workflow engine or an outbox with a queue |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | grains, identity, serialization, state |
| [2. Advanced theory](advanced.en.md) | concurrency, deadlocks, timers, reminders, streams |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn system-design orleans level 5` |
| 6. Tests | not created yet — `/learn system-design orleans level 6` |

## Related materials

- [06 · Replication and partitioning](../../modules/06-replication-and-partitioning/overview.en.md)
- [08 · Messaging and events](../../modules/08-messaging-and-events/overview.en.md)
- [12 · Consensus and coordination](../../modules/12-consensus-and-coordination/overview.en.md)
- [13 · Event sourcing and CQRS](../../modules/13-event-sourcing-and-cqrs/overview.en.md)
- [C# async/await](../../../csharp/modules/10-async-await/overview.en.md)
- [C# concurrency](../../../csharp/modules/18-concurrency/overview.en.md)
- [YARP](../../libraries/yarp/overview.en.md)
