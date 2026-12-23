---
title: "Event sourcing and CQRS: basics"
lang: en
track: system-design
kind: module
doc: basics
slug: 13-event-sourcing-and-cqrs
part: 3
tags: [system-design, event-sourcing, cqrs, event-store, projection, aggregate, optimistic-concurrency]
versions: ".NET 11, C# 15 (code verified on the .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Event sourcing and CQRS: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [08 · Messaging and events](../08-messaging-and-events/basics.en.md), [10 · Distributed transactions](../10-distributed-transactions/basics.en.md), C# `record` · **Time:** ~2 h

## What this module is about

So far data has been stored as **current state**: a table row with balance 70. Every update overwrites the past, and the questions "how did it become 70?", "what was the balance yesterday?", "who changed it and when?" can be answered only if a separate audit log was planned in advance. [Module 08](../08-messaging-and-events/basics.en.md) introduced an event log as a way to pass data between services, and [module 10](../10-distributed-transactions/basics.en.md) showed how an event is written together with a state change. **Event sourcing** goes further: events become the only source of truth and the state is computed from them. **CQRS** (Command Query Responsibility Segregation) separates writing and reading into two models.

The module answers these questions:

1. **How to store events and obtain state from them** (aggregate, `Apply`, `Replay`).
2. **How to protect a stream from conflicting writes** (stream version and optimistic concurrency).
3. **How to build a query-friendly read model** (projection, checkpoint) and what eventual consistency between the two sides means.
4. **When it is needed and when it is extra complexity.**

After the module you can describe an account as a stream of events, check rules at command time, handle a version conflict and build a projection. The next step is [observability and SLOs](../14-observability-and-slo/basics.en.md): how to know the system works.

## Preparation

A .NET SDK is required (the track targets .NET 11; the examples were verified on .NET 10). Create a console project:

```bash
dotnet new console -o eventsourcing
cd eventsourcing
```

Put the files `Ex01_EventStore.cs` and `Ex02_Projection.cs` from the sections below next to `Program.cs`; ready-made versions are in [code/Examples/](code/Examples/), tests are in [code/Tests/](code/Tests/) (`dotnet test` in the `code/` folder). `Program.cs` is assembled in parts. The module's running example is a bank account with two kinds of events: `Deposited` and `Withdrawn`.

## State as a fold of events

An analogy: a bank statement. The balance on the card is the result of all operations, while the statement stores the operations themselves and never erases them; a wrong charge is fixed with a new refund line, not an eraser. **Event sourcing** does the same: instead of "balance = 70" it stores "deposited 100", "withdrew 30". The current state is obtained by applying events in order starting from an empty state, an operation called a **fold** (`Aggregate` in LINQ). The same events yield the state at any moment in the past: just stop earlier.

```mermaid
flowchart LR
    C[Command: withdraw 25] --> A[Aggregate: rule check]
    A -->|decision| E[Event Withdrawn 25]
    E --> S[(Event store)]
    S -->|stream events| R[Replay: fold]
    R --> A
    S -->|all events| P[Projection]
    P --> Q[(Read model)]
    U[Query: balance] --> Q
```

Key terms:

- **Event**: an immutable fact that has already happened, named in the past tense: `Deposited`, not `Deposit`. An event cannot be rejected or edited; it can only be compensated by a new one.
- **Stream**: the ordered sequence of events of one object, for example account `acc-1`.
- **Aggregate**: an object inside which the rules (invariants) hold: "you cannot withdraw more than the balance". In the example this is the record `Account`; its state is the balance and the version.
- **Command**: a request to do something that may be rejected. The result of an accepted command is an event.

The file `Ex01_EventStore.cs` contains the events, the store and the aggregate in full:

```csharp
// Example: an append-only event store with optimistic concurrency and an aggregate.
// Module: system-design/13-event-sourcing-and-cqrs (basics)
// Tests: dotnet test --filter "FullyQualifiedName~EventStore"
namespace EventSourcing.Examples;

public abstract record AccountEvent;
public sealed record Deposited(decimal Amount) : AccountEvent;
public sealed record Withdrawn(decimal Amount) : AccountEvent;

public sealed record Stored(long Position, string Stream, AccountEvent Event);

// Not thread-safe: a real store makes the version check and the append one atomic operation.
public sealed class EventStore
{
    private readonly List<Stored> _log = [];

    public IReadOnlyList<Stored> Log => _log;

    public IReadOnlyList<AccountEvent> Read(string stream) =>
        [.. _log.Where(s => s.Stream == stream).Select(s => s.Event)];

    public bool TryAppend(string stream, int expectedVersion, params AccountEvent[] events)
    {
        if (Read(stream).Count != expectedVersion) return false; // someone else wrote first

        foreach (AccountEvent e in events) _log.Add(new Stored(_log.Count + 1, stream, e));
        return true;
    }
}

public sealed record Account(decimal Balance, int Version)
{
    public static readonly Account Empty = new(0, 0);

    // Apply states facts: it never rejects an event that already happened.
    public Account Apply(AccountEvent e) => e switch
    {
        Deposited d => new(Balance + d.Amount, Version + 1),
        Withdrawn w => new(Balance - w.Amount, Version + 1),
        _ => throw new InvalidOperationException($"Unknown event {e.GetType().Name}"),
    };

    public static Account Replay(IEnumerable<AccountEvent> events, Account? from = null) =>
        events.Aggregate(from ?? Empty, (state, e) => state.Apply(e));

    // Decide checks the rules and produces a new event.
    public AccountEvent Withdraw(decimal amount) =>
        amount <= Balance ? new Withdrawn(amount) : throw new InvalidOperationException("Insufficient funds.");
}
```

The important split: `Withdraw` **decides** (it checks the rule and creates the event, and throws when funds are insufficient), while `Apply` merely **applies** a fact and never rejects it. If rules were checked in `Apply`, then when rebuilding state from old events the aggregate would start rejecting things that actually happened. The beginning of `Program.cs`:

```csharp
using EventSourcing.Examples;

// 1. The aggregate's state is a fold over its events.
var store = new EventStore();
store.TryAppend("acc-1", 0, new Deposited(100), new Withdrawn(30), new Deposited(5));
var events = store.Read("acc-1");
Account now = Account.Replay(events);
Console.WriteLine($"current: balance {now.Balance}, version {now.Version}");
Account past = Account.Replay(events.Take(2));
Console.WriteLine($"after two events: balance {past.Balance}, version {past.Version}");

// 2. A command checks the rules and produces an event; Apply never rejects it.
try { now.Withdraw(500); }
catch (InvalidOperationException ex) { Console.WriteLine($"rejected command: {ex.Message}"); }
AccountEvent decided = now.Withdraw(25);
Console.WriteLine($"decided: {decided}");
```

```text
current: balance 75, version 3
after two events: balance 70, version 2
rejected command: Insufficient funds.
decided: Withdrawn { Amount = 25 }
```

Walk-through. Three events give the balance 100 − 30 + 5 = 75 and version 3 (the version equals the number of applied events). Taking only the first two gives a past state: 70 and version 2, a "time travel" without a separate history store. The command to withdraw 500 was rejected at the decision stage and nothing reached the log. The command to withdraw 25 took the form of the event `Withdrawn { Amount = 25 }`, not yet recorded.

## Stream version and write conflicts

Two handlers read the account at the same time (version 3) and both decide to withdraw money. If both decisions are written, the rule can be broken: each checked the balance without knowing about the other. The protection is **optimistic concurrency**: on write the client states which version of the stream it saw (`expectedVersion`), and the store appends the events only if the version has not changed. The loser gets a refusal, rereads the stream and repeats the decision on fresh state. "Optimistic" means there are no locks: the conflict is detected at write time.

`TryAppend` in `Ex01_EventStore.cs` compares the number of events in the stream with the expected version. In the example the store is in memory and not thread-safe; a real store makes the check and the append one atomic operation. The continuation of `Program.cs`:

```csharp
// 3. Optimistic concurrency: two writers read version 3, the second one loses.
Console.WriteLine($"first writer appends at version {now.Version}: {store.TryAppend("acc-1", now.Version, decided)}");
Console.WriteLine($"second writer, same version: {store.TryAppend("acc-1", now.Version, new Withdrawn(80))}");
Console.WriteLine($"balance after reread: {Account.Replay(store.Read("acc-1")).Balance}");
```

```text
first writer appends at version 3: True
second writer, same version: False
balance after reread: 50
```

Walk-through. The first writer appended its event at version 3 (`True`). The second came with the same version 3, but the stream had already grown to 4 events, so it got `False`. The balance after rereading is 75 − 25 = 50, and the withdrawal of 80 did not reach the log. The second writer must now decide again: with a balance of 50 withdrawing 80 is no longer possible. This is the analogue of the conditional update `If-Match` from [module 05](../05-api-design/basics.en.md).

## CQRS and the read model

An event log is convenient for writing and for restoring one aggregate, but inconvenient for queries such as "show the balances of all accounts". **CQRS** separates the two paths: commands change state through the aggregate, while queries read a separate **read model** whose shape is chosen for a screen or a report. It is built by a **projection**: a handler that reads events in order and updates, for example, a balances table. There can be several read models for different queries, and each can be fully rebuilt from the log.

A projection remembers a **checkpoint**: the position of the last processed event. Brokers deliver messages at least once ([module 08](../08-messaging-and-events/basics.en.md)), so an event may arrive again; the projection recognizes a repeat by position and skips it. The file `Ex02_Projection.cs`:

```csharp
// Example: a read model built from events, with a checkpoint.
// Module: system-design/13-event-sourcing-and-cqrs (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Projection"
namespace EventSourcing.Examples;

public sealed class BalanceProjection
{
    private readonly Dictionary<string, decimal> _balances = [];

    public long Checkpoint { get; private set; }

    public decimal BalanceOf(string account) => _balances.GetValueOrDefault(account);

    // In a database the checkpoint and the read model are updated in one transaction.
    public void Handle(Stored stored)
    {
        if (stored.Position <= Checkpoint) return; // redelivery

        decimal delta = stored.Event switch
        {
            Deposited d => d.Amount,
            Withdrawn w => -w.Amount,
            _ => 0, // a projection may ignore events it does not need
        };
        _balances[stored.Stream] = BalanceOf(stored.Stream) + delta;
        Checkpoint = stored.Position;
    }

    public void CatchUp(IReadOnlyList<Stored> log)
    {
        foreach (Stored stored in log) Handle(stored);
    }
}
```

In the example the projection builds a balance per stream. A `Stored` event carries its position in the global log; during handling the projection skips anything not newer than the checkpoint and ignores events it does not know. In a database the checkpoint and the read model are updated in one transaction, otherwise they diverge after a crash. The end of `Program.cs`:

```csharp
// 4. A read model fed from the global log; a redelivery is ignored.
store.TryAppend("acc-2", 0, new Deposited(40));
var projection = new BalanceProjection();
projection.CatchUp(store.Log);
Console.WriteLine($"projection: acc-1={projection.BalanceOf("acc-1")}, acc-2={projection.BalanceOf("acc-2")}, checkpoint {projection.Checkpoint}");
projection.Handle(store.Log[0]);
Console.WriteLine($"after redelivery of position 1: acc-1={projection.BalanceOf("acc-1")}");

// 5. The read side lags until it catches up.
store.TryAppend("acc-2", 1, new Deposited(10));
Console.WriteLine($"write done, read model still says acc-2={projection.BalanceOf("acc-2")}");
projection.CatchUp(store.Log);
Console.WriteLine($"after catch-up acc-2={projection.BalanceOf("acc-2")}, checkpoint {projection.Checkpoint}");
```

```text
projection: acc-1=50, acc-2=40, checkpoint 5
after redelivery of position 1: acc-1=50
write done, read model still says acc-2=40
after catch-up acc-2=50, checkpoint 6
```

Walk-through. The global log has five events (four on `acc-1` and one on `acc-2`), the projection's checkpoint is 5, and the balance of `acc-1` is 50. Redelivering event 1 changes nothing: its position is not greater than the checkpoint. The next two lines show the main price of CQRS: the write to the log is done, but the read model still shows 40 until the projection catches up with the log (`CatchUp`), after which it shows 50 and checkpoint 6. This is **eventual consistency** ([module 07](../07-consistency-and-cap/basics.en.md)): a reader right after a write may see the old data. The interface must account for this, for example by showing the command's result from its response rather than waiting for a list to refresh.

CQRS can be used without event sourcing: for example, commands write to ordinary tables and queries read from denormalized views. Event sourcing without CQRS is rare because the log is awkward to query. Snapshots, event versioning and deleting personal data are covered in the [advanced theory](advanced.en.md#snapshots).

## When to use

| Situation | Fits? |
|---|---|
| A full history and audit trail ("who changed what") are needed | fits: the log is the history |
| The domain is naturally described by events: accounts, orders, logistics | fits |
| Several different read models must be built from the same data | fits |
| You need to restore state at a past moment or recompute | fits |
| Simple CRUD without complex rules | does not fit; a table with a state row is better |
| Immediate read-after-write consistency is required everywhere | does not fit: projections lag |
| The team does not know the approach and deadlines are tight | does not fit: high learning cost |
| Data must be deleted by law (GDPR) without complications | careful: the log is immutable ([advanced theory](advanced.en.md#personal-data)) |

| Criterion | State in a table | Table + audit log | Event sourcing |
|---|---|---|---|
| Simplicity | high | medium | low |
| Change history | none | separate, may diverge from the data | inherent |
| State in the past | none | hard | fold up to the needed event |
| Reading | direct | direct | through projections, with lag |
| Fixing mistakes | overwrite | overwrite | compensating event |
| Schema migrations | `ALTER TABLE` | `ALTER TABLE` | event versions |

Analogues: a log in [Kafka](../../../kafka/overview.en.md) can serve as an event store but does not provide stream version checks out of the box; for CQRS inside one application see [Application architecture in C#](../../../csharp/modules/21-architecture/overview.en.md). For the general idea of a log see [Distributed Systems](../../../distributed-systems/overview.en.md).

## Try it yourself

<details>
<summary>1. What changes in the output if the <code>Deposited(5)</code> event is removed from the first write?</summary>

The version becomes 2 and the balance 70. `Withdraw(25)` works the same, but the first writer must pass version 2, not 3: the expected version always equals the number of stream events the writer saw.

</details>

<details>
<summary>2. What happens if the check <code>amount &lt;= Balance</code> is moved from <code>Withdraw</code> into <code>Apply</code>?</summary>

When rebuilding state, the aggregate would throw on events that have already happened (for example, if the rule changed later). The state could not be restored from the log at all. That is why rules are checked at decision time and `Apply` only states the fact.

</details>

<details>
<summary>3. What happens if a projection handles an event and crashes before saving the checkpoint?</summary>

After a restart it reads the old checkpoint and receives the event again, applying it a second time: the balance doubles the change. That is why in a database the checkpoint and the read model are updated in one transaction (or the operation must be idempotent, [module 05](../05-api-design/basics.en.md)).

</details>

## Common beginner mistakes

- ❌ An `AccountUpdated` event carrying the whole state → ✅ an event with intent and meaning: `Deposited`, `Withdrawn`.
- ❌ Checking rules in `Apply` → ✅ rules are checked when deciding; `Apply` only states the fact.
- ❌ Editing or deleting old events → ✅ add a compensating event.
- ❌ Expecting the read model to update instantly → ✅ account for the lag in the interface and in tests.
- ❌ Writing without checking the stream version → ✅ optimistic concurrency on every write.
- ❌ Event sourcing for simple CRUD → ✅ use it where history and events are part of the domain.

## Summary

- Event sourcing stores immutable events and computes state as a fold; the same events yield the state in the past.
- A command checks the rules and produces an event; `Apply` only applies the fact and never rejects it.
- The stream version on write provides optimistic concurrency: the loser rereads the stream and decides again.
- CQRS separates writing from reading; the read model is built by a projection with a checkpoint, so it lags behind writes (eventual consistency).
- An event may arrive again; the projection skips it by position.
- The approach is justified where history and several read models matter, and excessive for simple CRUD.

**Next:** an event-driven system consists of many parts, and its health must be learned from data, not guesses. [Observability and SLOs](../14-observability-and-slo/basics.en.md) show how to measure reliability.

## Related materials

- Next level: [advanced theory](advanced.en.md): projections, snapshots, event versions, personal data
- Before: [12 · Consensus and coordination](../12-consensus-and-coordination/basics.en.md)
- Next module: [14 · Observability and SLOs](../14-observability-and-slo/basics.en.md)
- Analog: [Application architecture in C#](../../../csharp/modules/21-architecture/overview.en.md)
- Analog: [Kafka](../../../kafka/overview.en.md) as an event log

## Sources

- [Event Sourcing pattern](https://learn.microsoft.com/azure/architecture/patterns/event-sourcing)
- [CQRS pattern](https://learn.microsoft.com/azure/architecture/patterns/cqrs)
