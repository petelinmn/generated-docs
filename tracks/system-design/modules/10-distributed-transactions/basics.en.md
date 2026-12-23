---
title: "Distributed transactions: basics"
lang: en
track: system-design
kind: module
doc: basics
slug: 10-distributed-transactions
part: 2
tags: [distributed-transactions, two-phase-commit, saga, outbox, inbox, idempotency]
versions: ".NET 11, C# 15; Microsoft.Data.Sqlite 11.0.0 (code checked by running on the .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Distributed transactions: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [08 · Messaging and events](../08-messaging-and-events/basics.en.md), [09 · Reliability patterns](../09-reliability-patterns/basics.en.md), transactions · **Time:** ~2 h

## What this module is about

The orders service wrote an order into its database and must tell the payment service about it. Anything can happen between these two actions: the process may die, the network may break. The result is an order without payment or payment without an order. Within one database this problem is solved by a transaction ([module 07](../07-consistency-and-cap/basics.en.md)): all or nothing. But when data lies in different services and in a broker, there is no shared transaction.

The module answers these questions:

1. **Why "first the database, then the broker" breaks** (the dual write problem).
2. **How two-phase commit works** and why it is avoided.
3. **How to finish an operation or cancel it** without a shared transaction: saga, outbox and inbox.

After the module you will be able to describe exactly what is lost when a failure hits a given point, assemble a chain of steps with compensations and guarantee that an event is published together with a data change. The next step is [architecture styles](../11-architecture-styles/basics.en.md): how to cut a system into services so that there are fewer such tasks.

## The dual write problem

An analogy: a notary and a bank. If a client first signed a contract at the notary and then went to the bank for the money and got lost on the way, the contract exists but the money does not. The two institutions share no common "transaction", and anything can happen between the steps.

A **dual write** is writing one fact to two places (a database and a broker) with two independent operations. If a failure comes between them, one place is updated and the other is not: with the order "database, then broker" the event is lost; with the reverse, an event is published about something that did not happen.

## Preparation

A .NET SDK is required (the track's code targets .NET 11, the examples were checked on .NET 10). Create a console project with the SQLite package, an embedded database with real transactions:

```bash
dotnet new console -o transactions
cd transactions
dotnet add package Microsoft.Data.Sqlite
```

Place the files `Ex01_TwoPhaseCommit.cs`, `Ex02_Saga.cs` and `Ex03_Outbox.cs` from the sections below next to `Program.cs`; the finished versions are in [code/Examples/](code/Examples/), the tests in [code/Tests/](code/Tests/) (`dotnet test` in the `code/` folder). `Program.cs` is assembled in parts. Failures in the examples are set by explicit parameters (`crashAfterPrepare`, `failBeforeCommit`) so that the output repeats on every run.

The start of `Program.cs` is a naive dual write:

```csharp
using Transactions.Examples;

// 1. Dual write: the order is saved, the process dies before the event is published.
var orders = new List<int>();
var published = new List<string>();
void PlaceNaively(int id, bool crashBetween)
{
    orders.Add(id);                                  // step 1: the database
    if (crashBetween) return;                        // the process dies here
    published.Add($"OrderPlaced:{id}");              // step 2: the broker
}
PlaceNaively(1, crashBetween: true);
Console.WriteLine($"dual write after a crash: orders = {orders.Count}, events = {published.Count}");
```

```text
dual write after a crash: orders = 1, events = 0
```

The order is recorded but the event is not published: other services will never learn about the order. Publishing before writing would give the opposite: there is an event but no order.

## Two-phase commit

**Two-phase commit** (2PC) is the classic way to get a shared transaction over several participants. A coordinator runs two phases:

1. **Prepare.** The coordinator asks all participants: "Can you commit?" Each checks, records that it is ready and answers "yes" or "no".
2. **Commit or abort.** If everyone said "yes", the coordinator orders a commit; if even one said "no", everyone rolls back.

The file `Ex01_TwoPhaseCommit.cs`:

```csharp
// Example: two-phase commit and its blocking window.
// Module: system-design/10-distributed-transactions (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~TwoPhase"
namespace Transactions.Examples;

public enum State { Active, Prepared, Committed, Aborted }

public sealed class Participant(bool canCommit = true)
{
    public State State { get; private set; } = State.Active;

    // Voting yes is a promise: from now on the participant may not decide alone.
    public bool Prepare()
    {
        State = canCommit ? State.Prepared : State.Aborted;
        return canCommit;
    }

    public void Commit() => State = State.Committed;
    public void Abort() => State = State.Aborted;
}

public static class TwoPhaseCommit
{
    // crashAfterPrepare models a coordinator that dies before announcing the decision.
    public static void Run(IReadOnlyList<Participant> participants, bool crashAfterPrepare = false)
    {
        bool all = true;
        foreach (Participant p in participants) all &= p.Prepare();
        if (crashAfterPrepare) return;

        foreach (Participant p in participants)
            if (all) p.Commit();
            else p.Abort();
    }
}
```

The continuation of `Program.cs`:

```csharp
// 2. Two-phase commit.
Participant[] all = [new(), new(), new()];
TwoPhaseCommit.Run(all);
Console.WriteLine("all vote yes:         " + string.Join(", ", all.Select(p => p.State)));
Participant[] oneNo = [new(), new(canCommit: false), new()];
TwoPhaseCommit.Run(oneNo);
Console.WriteLine("one votes no:         " + string.Join(", ", oneNo.Select(p => p.State)));
Participant[] stuck = [new(), new()];
TwoPhaseCommit.Run(stuck, crashAfterPrepare: true);
Console.WriteLine("coordinator crashed:  " + string.Join(", ", stuck.Select(p => p.State)));
```

```text
all vote yes:         Committed, Committed, Committed
one votes no:         Aborted, Aborted, Aborted
coordinator crashed:  Prepared, Prepared
```

Walk-through:

- A unanimous "yes": everyone committed.
- One participant said "no": **all** rolled back, including those that were ready.
- If the coordinator crashes after the prepare phase, participants stay in the `Prepared` state: having said "yes", a participant made a promise and **may not decide alone**. It holds locks and waits for an order that may not come for a long time. This is the main weakness of 2PC, **blocking**: the failure of one coordinator halts all participants.

That is why 2PC is rarely used between microservices: it lowers availability and requires every participant to support it (DBMSs do, for example [PREPARE TRANSACTION in PostgreSQL](https://www.postgresql.org/docs/current/sql-prepare-transaction.html), while brokers and external APIs usually do not). This is a model without a log and recovery; working implementations keep a decision log on disk.

## Saga

A **saga** replaces one big transaction with a chain of **local** transactions, each in its own service. If a step fails, the steps already executed are cancelled by **compensating actions** in reverse order: "release the stock reservation", "refund the money". A compensation is not a rollback but a new action that everyone sees; so between a step and its compensation others can see the data.

The file `Ex02_Saga.cs` is an orchestrator: it knows the steps and calls compensations itself. A step that has no compensation is called the **pivot** (the point of no return, for example shipping a parcel): after it nothing can be cancelled, one can only finish forward.

```csharp
// Example: an orchestrated saga with compensations and a pivot step.
// Module: system-design/10-distributed-transactions (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Saga"
namespace Transactions.Examples;

// A step without a compensation is the pivot or comes after it.
public sealed record SagaStep(string Name, Func<Task> Execute, Func<Task>? Compensate = null);

public enum SagaOutcome { Completed, Compensated, NeedsAttention }

// In memory only. A real orchestrator persists its state after every step.
public static class Saga
{
    public static async Task<SagaOutcome> RunAsync(IReadOnlyList<SagaStep> steps, List<string> journal)
    {
        var done = new Stack<SagaStep>();
        bool pastPivot = false;

        foreach (SagaStep step in steps)
        {
            try
            {
                await step.Execute();
                journal.Add(step.Name);
                done.Push(step);
                pastPivot |= step.Compensate is null;
            }
            catch (Exception)
            {
                // After the pivot there is no way back: someone has to finish forward.
                if (pastPivot) return SagaOutcome.NeedsAttention;

                while (done.TryPop(out SagaStep? previous))
                {
                    await previous.Compensate!(); // reverse order
                    journal.Add($"undo {previous.Name}");
                }
                return SagaOutcome.Compensated;
            }
        }
        return SagaOutcome.Completed;
    }
}
```

The continuation of `Program.cs`:

```csharp
// 3. Saga: compensations in reverse order, and a pivot step.
static SagaStep Ok(string name, bool compensable = true) =>
    new(name, () => Task.CompletedTask, compensable ? () => Task.CompletedTask : null);
static SagaStep Fails(string name) =>
    new(name, () => Task.FromException(new InvalidOperationException()), () => Task.CompletedTask);

var journal = new List<string>();
var outcome = await Saga.RunAsync([Ok("order"), Ok("stock"), Fails("payment")], journal);
Console.WriteLine($"saga: {outcome}: {string.Join(" > ", journal)}");

journal = [];
outcome = await Saga.RunAsync([Ok("stock"), Ok("charge", compensable: false), Fails("ship")], journal);
Console.WriteLine($"saga with a pivot: {outcome}: {string.Join(" > ", journal)}");
```

```text
saga: Compensated: order > stock > undo stock > undo order
saga with a pivot: NeedsAttention: stock > charge
```

Walk-through:

- The first saga: an order was created, stock reserved, payment failed. The orchestrator released the reservation and then the order, in reverse order (`undo stock`, `undo order`). The result is `Compensated`.
- The second saga: the step `charge` (debiting money) has no compensation: it is the pivot. When shipping (`ship`) failed, there is nothing to roll back with, and the result is `NeedsAttention`: the step must be retried until it succeeds, or a human called.
- If a compensation itself fails, the orchestrator stops: compensations must also be made repeatable (with retries and idempotency), see the [advanced theory](advanced.en.md#kinds-of-steps).

In a real system the orchestrator stores its state after every step to survive a restart. Another variant is choreography: services react to each other's events without a centre ([advanced theory](advanced.en.md#orchestration-and-choreography)).

## Outbox and inbox

A saga assumes the messages about steps get through. How can one guarantee that a database change and a broker event happen together? A **transactional outbox**: the event is written into an `outbox` table of **the same database, in the same transaction** as the data change. A transaction is atomic, so both records appear or neither does. A separate process, the **relay**, reads the table and publishes events to the broker, marking them as sent.

The file `Ex03_Outbox.cs`:

```csharp
// Example: a transactional outbox on SQLite, a relay and an idempotent inbox.
// Module: system-design/10-distributed-transactions (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Outbox"
using Microsoft.Data.Sqlite;

namespace Transactions.Examples;

public sealed class OrderDatabase : IDisposable
{
    private readonly SqliteConnection _connection = new("Data Source=:memory:");

    public OrderDatabase()
    {
        _connection.Open();
        Execute("CREATE TABLE orders (id INTEGER PRIMARY KEY)");
        Execute("CREATE TABLE outbox (id INTEGER PRIMARY KEY, payload TEXT NOT NULL, sent INTEGER NOT NULL DEFAULT 0)");
    }

    // The order and its event are committed together or not at all.
    public void PlaceOrder(int orderId, bool failBeforeCommit = false)
    {
        using SqliteTransaction tx = _connection.BeginTransaction();
        Execute("INSERT INTO orders (id) VALUES ($a)", orderId);
        Execute("INSERT INTO outbox (payload) VALUES ($a)", $"OrderPlaced:{orderId}");
        if (failBeforeCommit) throw new InvalidOperationException("Crash"); // dispose rolls back
        tx.Commit();
    }

    // Publish first, mark second: a crash between them causes a duplicate, never a loss.
    public void Relay(Action<long, string> publish, bool crashBeforeMark = false)
    {
        foreach (var (id, payload) in Pending())
        {
            publish(id, payload);
            if (crashBeforeMark) return;
            Execute("UPDATE outbox SET sent = 1 WHERE id = $a", id);
        }
    }

    public long Count(string table)
    {
        using SqliteCommand command = _connection.CreateCommand();
        command.CommandText = $"SELECT count(*) FROM {table}"; // table names are constants of this example
        return (long)command.ExecuteScalar()!;
    }

    private List<(long, string)> Pending()
    {
        using SqliteCommand command = _connection.CreateCommand();
        command.CommandText = "SELECT id, payload FROM outbox WHERE sent = 0 ORDER BY id";
        using SqliteDataReader reader = command.ExecuteReader();
        var rows = new List<(long, string)>();
        while (reader.Read()) rows.Add((reader.GetInt64(0), reader.GetString(1)));
        return rows;
    }

    private void Execute(string sql, object? a = null)
    {
        using SqliteCommand command = _connection.CreateCommand(); // joins the active transaction
        command.CommandText = sql;
        if (a is not null) command.Parameters.AddWithValue("$a", a);
        command.ExecuteNonQuery();
    }

    public void Dispose() => _connection.Dispose();
}

public sealed class Inbox
{
    private readonly HashSet<long> _seen = [];

    public List<string> Handled { get; } = [];

    // In production the id is stored in the same transaction as the effect.
    public void Receive(long messageId, string payload)
    {
        if (_seen.Add(messageId)) Handled.Add(payload);
    }
}
```

`Relay` publishes first and marks second: a failure between those steps causes a **duplicate** but not a loss. The receiver protects itself with an **inbox**, a table of already processed identifiers (the idempotent consumer from [module 08](../08-messaging-and-events/basics.en.md)). The end of `Program.cs`:

```csharp
// 4. Transactional outbox: the order and its event are atomic; a relay crash causes a duplicate.
using var db = new OrderDatabase();
try { db.PlaceOrder(1, failBeforeCommit: true); } catch (InvalidOperationException) { }
Console.WriteLine($"after a failed commit: orders = {db.Count("orders")}, outbox = {db.Count("outbox")}");

var inbox = new Inbox();
int deliveries = 0;
void Publish(long id, string payload) { deliveries++; inbox.Receive(id, payload); }
db.PlaceOrder(7);
Console.WriteLine($"after a commit:        orders = {db.Count("orders")}, outbox = {db.Count("outbox")}");
db.Relay(Publish, crashBeforeMark: true);
db.Relay(Publish);
db.Relay(Publish);
Console.WriteLine($"deliveries = {deliveries}, handled by the inbox = {inbox.Handled.Count}");
```

```text
after a failed commit: orders = 0, outbox = 0
after a commit:        orders = 1, outbox = 1
deliveries = 2, handled by the inbox = 1
```

Walk-through:

- A failure before the commit rolled back both records: no order and no event (`0, 0`).
- A successful commit wrote the order and the event together (`1, 1`).
- The relay crashed after publishing without marking the event. The next run published it again (`deliveries = 2`), and the third found the mark and did nothing. The inbox recognised the repeat by its identifier, and the event was handled **once** (`handled = 1`).

The scheme gives at-least-once delivery plus idempotent processing, that is exactly one effect: the same conclusion as in module 08.

## When to use

| Situation | What to apply |
|---|---|
| All data is in one database | an ordinary transaction |
| Several DBMSs supporting 2PC, a rare operation, strict atomicity requirements | 2PC, mindful of locks |
| An operation across several services, intermediate visibility is acceptable | a saga with compensations |
| An event must be published together with a data change | a transactional outbox |
| A receiver may see a message twice | an inbox or idempotent processing |
| A step cannot be cancelled (shipping, a payment at an external provider) | put it last (the pivot), compensable ones before it |

| Criterion | 2PC | Saga | Outbox |
|---|---|---|---|
| Isolation between steps | yes, under locks | no, intermediate states are visible | — |
| Availability | reduced (locks) | high | high |
| Complexity | in the protocol and infrastructure | in compensations | moderate |
| What it provides | atomicity | eventual consistency | neither losing nor publishing extra |

Ready implementations of sagas and outbox exist in libraries: [MassTransit](../../../csharp/libraries/masstransit/overview.en.md). The best way to reduce the number of distributed transactions is not to create them: service boundaries are drawn so that an operation lives entirely in one database ([module 11](../11-architecture-styles/basics.en.md)).

## Try it yourself

<details>
<summary>1. In the saga, reorder the steps so that <code>Fails("payment")</code> is first. What will the journal hold?</summary>

An empty journal and the result `Compensated`: no step was executed before the failure, so there is nothing to compensate. That is why steps that fail most often are placed earlier; compensable and expensive ones later.

</details>

<details>
<summary>2. What happens if <code>Relay</code> marks the event first and then publishes?</summary>

A failure between those steps loses the event: it is marked sent but not published, and nobody will repeat it. The order "publish, then mark" gives a duplicate which the inbox absorbs: a duplicate is safer than a loss.

</details>

<details>
<summary>3. Why can participants not roll back on their own when the 2PC coordinator fails?</summary>

By answering "yes" in the prepare phase a participant promised to commit on command. The coordinator may already have decided "commit" and told some of the other participants: a unilateral rollback would break atomicity. So the participant waits for the decision, holding locks.

</details>

## Beginner mistakes

- ❌ Calling another service inside an open database transaction → ✅ transactions are short and local.
- ❌ Treating a compensation as a rollback → ✅ it is a new action visible to everyone; think through intermediate states.
- ❌ Publishing an event after `Commit` without an outbox → ✅ a failure between them loses the event.
- ❌ Not planning for the failure of a compensation itself → ✅ retries, idempotency and escalation to a human.
- ❌ Putting a non-compensable step at the start of a saga → ✅ the pivot as late as possible.
- ❌ Choosing 2PC between microservices "for reliability" → ✅ it blocks and lowers availability.

## Summary

- A dual write to a database and a broker fails: between the steps an event is lost or an extra one is published.
- 2PC gives atomicity over several participants but blocks them when the coordinator fails and is rarely applicable between services.
- A saga is a chain of local transactions with compensations in reverse order; a step without compensation is the pivot, after which only forward movement remains.
- A transactional outbox writes the event into the same transaction as the data; the relay publishes with duplicates, the inbox makes processing idempotent.
- Fewer distributed transactions mean fewer problems: service boundaries are drawn around data that changes together.

**Next:** all these techniques are needed because of boundaries between services. Where to draw such boundaries and when to do without them is in [module 11 · Architecture styles](../11-architecture-styles/basics.en.md).

## Related materials

- Next level: [advanced theory](advanced.en.md) — orchestration and choreography, kinds of steps, anomalies, relay and inbox
- Before: [09 · Reliability patterns](../09-reliability-patterns/basics.en.md)
- Next module: [11 · Architecture styles](../11-architecture-styles/basics.en.md)
- Analogue: [MassTransit](../../../csharp/libraries/masstransit/overview.en.md)

## Sources

- [Saga pattern](https://learn.microsoft.com/azure/architecture/patterns/saga)
- [PostgreSQL: PREPARE TRANSACTION](https://www.postgresql.org/docs/current/sql-prepare-transaction.html)
