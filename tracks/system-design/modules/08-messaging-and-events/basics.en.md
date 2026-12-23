---
title: "Messaging and events: basics"
lang: en
track: system-design
kind: module
doc: basics
slug: 08-messaging-and-events
part: 2
tags: [messaging, events, queue, log, delivery-semantics, backpressure, dead-letter]
versions: ".NET 11, C# 15 (code checked by running on the .NET 10 SDK)"
status: draft
updated: 2026-12-23
---

# Messaging and events: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [07 · Consistency and CAP](../07-consistency-and-cap/basics.en.md), async/await · **Time:** ~2 h

## What this module is about

Checkout in an online shop must charge money, reserve goods in the warehouse, send an email and update search. If the orders service calls all four services synchronously, then an email failure breaks the order, latencies add up, and adding a fifth recipient requires changing the orders service. [Module 07](../07-consistency-and-cap/basics.en.md) showed that strict consistency between services is expensive. The alternative is **messages**: the service records the fact "the order is paid" and moves on, while the others process it later, each at its own pace.

The module answers these questions:

1. **What is carried in messages** (commands and events) and **how they are stored** (a queue or a log).
2. **What delivery guarantees** and why a message may arrive twice or not at all.
3. **What to do when a receiver cannot keep up** (backpressure) and when a message is "poisonous" (dead-letter queue).

After the module you will be able to choose between a queue and a log, place acknowledgements so that a failure neither loses nor duplicates work, and protect a system from overload. The next step is [reliability patterns](../09-reliability-patterns/basics.en.md): how to make reliable the calls that remain synchronous.

## Commands and events

An analogy: mail. A letter-order ("send the estimate") is addressed to a specific recipient and waits for execution. A notice on a board ("the estimate is approved") is read by anyone, and some react and some do not. A **command** is a request to do something: to one owner. An **event** is a message that something has already happened: any subscribers can read it, and the sender does not know about them.

| | Command | Event |
|---|---|---|
| Meaning | "do" | "has happened" |
| Name | `ChargeCard` (imperative) | `OrderPaid` (past tense) |
| Receiver | one owner | any number of subscribers |
| The sender knows the receiver | yes | no |

An event couples services more loosely: orders publishes `OrderPaid`, and the warehouse, mail and search subscribe independently; a sixth subscriber can be added without touching orders.

```mermaid
flowchart LR
    O[Orders] -->|OrderPaid| B{{Broker}}
    B --> W[Warehouse]
    B --> M[Mail]
    B --> S[Search]
```

## Queue and log

A message broker is an intermediary that accepts messages and hands them to receivers. It stores them in two ways:

| | Queue | Log |
|---|---|---|
| After processing | the message is deleted | it stays until the retention period ends |
| The read position is kept by | the broker | the consumer or its group (offset) |
| Re-reading | usually no | yes, you can rewind |
| Several independent readers | via separate queues | natural: each group has its own offset |
| Example | [RabbitMQ](../../../rabbitmq/modules/01-messaging-basics/overview.en.md) | [Kafka](../../../kafka/modules/01-kafka-basics/overview.en.md) |

A queue suits tasks ("send an email"): the task is done and no longer needed. A log suits events that different readers need and perhaps again later (build a new index, fix a bug and recompute).

## Preparation

A .NET SDK is required (the track's code targets .NET 11, the examples were checked on .NET 10). Create a console project:

```bash
dotnet new console -o messaging
cd messaging
```

Place the files `Ex01_Backpressure.cs`, `Ex02_Delivery.cs`, `Ex03_Log.cs` and `Ex04_DeadLetter.cs` from the sections below next to `Program.cs`; the finished versions are in [code/Examples/](code/Examples/), the tests in [code/Tests/](code/Tests/) (`dotnet test` in the `code/` folder). `Program.cs` is assembled in parts. The broker in the examples is objects in one process: this way failures are set explicitly and the output repeats on every run. Real brokers are covered in the RabbitMQ and Kafka tracks.

## Delivery guarantees and acknowledgements

A consumer receives a message, processes it and **acknowledges** it (ack): it tells the broker that the message can be forgotten. Until the acknowledgement arrives, the broker considers the message unfinished and will deliver it again. Everything depends on where in this chain a failure happens, and on the order of "acknowledge" and "process".

The file `Ex02_Delivery.cs` models a consumer that crashes once on a given message between the two steps and restarts:

```csharp
// Example: the position of the acknowledgement decides what a crash does.
// Module: system-design/08-messaging-and-events (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Delivery"
namespace Messaging.Examples;

public sealed record Message(string Id, int Amount);

public enum Ack { BeforeProcessing, AfterProcessing }

public sealed class Account
{
    private readonly HashSet<string> _processed = [];

    public int Balance { get; private set; }

    public void Apply(Message message) => Balance += message.Amount;

    // In a real system the id and the effect are saved in one transaction.
    public void ApplyOnce(Message message)
    {
        if (_processed.Add(message.Id)) Balance += message.Amount;
    }
}

public static class Delivery
{
    // The consumer crashes once, on the given message, between the two steps, then restarts.
    public static void Consume(IReadOnlyList<Message> queue, Ack ack, string crashOn, Action<Message> handle)
    {
        int committed = 0; // offset of the next message after a restart
        bool crashed = false;

        while (committed < queue.Count)
        {
            Message message = queue[committed];
            bool crashNow = !crashed && message.Id == crashOn;
            crashed |= crashNow;

            if (ack == Ack.BeforeProcessing)
            {
                committed++;
                if (crashNow) continue; // acknowledged, never processed: lost
                handle(message);
            }
            else
            {
                handle(message);
                if (crashNow) continue; // processed, not acknowledged: delivered again
                committed++;
            }
        }
    }
}
```

Three messages are credits to an account of 10, 20 and 30; the consumer crashes on the second. The start of `Program.cs`:

```csharp
using System.Threading.Channels;
using Messaging.Examples;

// 1. Where the acknowledgement stands decides what a crash does.
Message[] queue = [new("m1", 10), new("m2", 20), new("m3", 30)];

var atMostOnce = new Account();
Delivery.Consume(queue, Ack.BeforeProcessing, crashOn: "m2", atMostOnce.Apply);
Console.WriteLine($"ack before, crash on m2: balance = {atMostOnce.Balance} (m2 lost)");

var atLeastOnce = new Account();
Delivery.Consume(queue, Ack.AfterProcessing, crashOn: "m2", atLeastOnce.Apply);
Console.WriteLine($"ack after,  crash on m2: balance = {atLeastOnce.Balance} (m2 applied twice)");

var effectivelyOnce = new Account();
Delivery.Consume(queue, Ack.AfterProcessing, crashOn: "m2", effectivelyOnce.ApplyOnce);
Console.WriteLine($"ack after + dedup:       balance = {effectivelyOnce.Balance} (correct)");
```

```text
ack before, crash on m2: balance = 40 (m2 lost)
ack after,  crash on m2: balance = 80 (m2 applied twice)
ack after + dedup:       balance = 60 (correct)
```

Walk-through:

- **Acknowledge before processing** (at-most-once): the message is acknowledged, the consumer crashed before processing it, so it is lost: the balance is 40 instead of 60.
- **Acknowledge after processing** (at-least-once): the consumer processed it and crashed before the acknowledgement; after the restart the broker delivered the message again, and 20 was credited twice: the balance is 80.
- **Acknowledge after processing plus deduplication** (`ApplyOnce`): a repeat is recognised by its identifier and skipped: the balance is 60. This is an **idempotent consumer**: the same principle as `Idempotency-Key` in [module 05](../05-api-design/basics.en.md).

The conclusion all practice relies on: "exactly once" cannot be had at the delivery level, but **exactly one effect** can, by combining at-least-once delivery with idempotent processing. In a real system the identifier of a processed message and the result are saved in one transaction. Auto-acknowledgement in brokers ("fire and forget") corresponds to the lossy variant and is unsafe for important data.

## The log

The file `Ex03_Log.cs` is an append-only log in which each consumer group has its own position (offset):

```csharp
// Example: an append-only log: reading does not remove, each group has its own offset.
// Module: system-design/08-messaging-and-events (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~EventLog"
namespace Messaging.Examples;

public sealed class EventLog
{
    private readonly List<string> _events = [];
    private readonly Dictionary<string, int> _offsets = [];

    public void Append(string e) => _events.Add(e);

    public IReadOnlyList<string> Poll(string group, int max = 100)
    {
        int offset = _offsets.GetValueOrDefault(group);
        return _events.GetRange(offset, Math.Min(max, _events.Count - offset));
    }

    public void Commit(string group, int count) => _offsets[group] = _offsets.GetValueOrDefault(group) + count;

    // Replay: move the offset back and read history again.
    public void Seek(string group, int offset) => _offsets[group] = offset;

    public int Lag(string group) => _events.Count - _offsets.GetValueOrDefault(group);
}
```

The continuation of `Program.cs`:

```csharp
// 2. A log: reading does not remove; every group has its own offset.
var log = new EventLog();
foreach (var e in new[] { "OrderCreated", "OrderPaid", "OrderShipped", "OrderDelivered" }) log.Append(e);
var billing = log.Poll("billing");
log.Commit("billing", billing.Count);
var search = log.Poll("search", max: 2);
log.Commit("search", search.Count);
Console.WriteLine($"billing read {billing.Count}, lag {log.Lag("billing")}; search read {search.Count}, lag {log.Lag("search")}");
log.Seek("billing", 0);
Console.WriteLine($"billing replays from the start: {string.Join(", ", log.Poll("billing", max: 2))}");
```

```text
billing read 4, lag 0; search read 2, lag 2
billing replays from the start: OrderCreated, OrderPaid
```

Walk-through: reading does not remove events. The group `billing` read everything (the `lag` is 0), while `search` read two and is two behind: every group has its own position. After `Seek("billing", 0)` the group reads history again: this is how data is recovered after a bug or a new index is built. Messages live until the log's retention period expires.

## Overload and backpressure

If a producer writes faster than a consumer reads, the buffer grows until memory runs out. **Backpressure** is a mechanism that keeps the buffer from growing without limit: the buffer is bounded and it is decided what to do on overflow. The file `Ex01_Backpressure.cs` uses a bounded .NET channel:

```csharp
// Example: a bounded channel: wait (backpressure) or drop when the consumer is slow.
// Module: system-design/08-messaging-and-events (basics, advanced)
// Tests: dotnet test --filter "FullyQualifiedName~Backpressure"
using System.Threading.Channels;

namespace Messaging.Examples;

public static class Backpressure
{
    public static Channel<int> Create(int capacity, BoundedChannelFullMode mode) =>
        Channel.CreateBounded<int>(new BoundedChannelOptions(capacity) { FullMode = mode });

    // Writes 1..count without a consumer and reports what was kept.
    public static (int Accepted, int[] Buffered) Overflow(BoundedChannelFullMode mode, int capacity, int count)
    {
        Channel<int> channel = Create(capacity, mode);
        int accepted = Enumerable.Range(1, count).Count(i => channel.Writer.TryWrite(i));

        var buffered = new List<int>();
        while (channel.Reader.TryRead(out int item)) buffered.Add(item);
        return (accepted, [.. buffered]);
    }
}
```

The continuation of `Program.cs`:

```csharp
// 3. A bounded buffer: what to do when the consumer is slow.
foreach (var mode in new[] { BoundedChannelFullMode.Wait, BoundedChannelFullMode.DropOldest, BoundedChannelFullMode.DropWrite })
{
    var (accepted, buffered) = Backpressure.Overflow(mode, capacity: 3, count: 5);
    Console.WriteLine($"{mode,-10} accepted {accepted}, buffered [{string.Join(",", buffered)}]");
}
```

```text
Wait       accepted 3, buffered [1,2,3]
DropOldest accepted 5, buffered [3,4,5]
DropWrite  accepted 5, buffered [1,2,3]
```

Walk-through: five messages are written into a buffer of three places with no consumer.

- `Wait`: on overflow the writer waits (the example uses a non-blocking write attempt, so 3 were accepted and two did not fit): the producer is slowed until the consumer frees space. This is real "pressure back": load is not lost but slowed.
- `DropOldest`: all five were accepted, but the buffer kept the three freshest (3, 4, 5): the old ones were evicted. It suits data where the latest matters (a courier's position on a map).
- `DropWrite`: the write "succeeds" all five times, but the first three stayed in the buffer and the new ones were silently dropped. It suits cases where new data is less important or can be requested again.

The choice depends on the data: a payment must not be lost (wait or refuse the caller), a courier's position may be (the latest is enough).

## Poison messages and the dead-letter queue

A message that always causes an error (a broken format, a nonexistent order) is called **poison**. If it is delivered endlessly the consumer gets stuck. The solution is to limit the number of attempts and send the message to a **dead-letter queue** (DLQ) for a human to examine. The file `Ex04_DeadLetter.cs`:

```csharp
// Example: bounded redelivery and a dead-letter queue for poison messages.
// Module: system-design/08-messaging-and-events (advanced)
// Tests: dotnet test --filter "FullyQualifiedName~DeadLetter"
namespace Messaging.Examples;

public sealed class WorkQueue(int maxAttempts)
{
    private readonly Queue<(string Body, int Attempt)> _queue = new();

    public List<string> DeadLetters { get; } = [];
    public List<string> Done { get; } = [];

    public void Publish(string body) => _queue.Enqueue((body, 1));

    public void Drain(Action<string> handle)
    {
        while (_queue.TryDequeue(out var item))
        {
            try
            {
                handle(item.Body);
                Done.Add(item.Body);
            }
            catch (Exception)
            {
                // Requeue at the tail so a failing message does not block the others.
                if (item.Attempt < maxAttempts) _queue.Enqueue((item.Body, item.Attempt + 1));
                else DeadLetters.Add(item.Body);
            }
        }
    }
}
```

The end of `Program.cs`:

```csharp
// 4. A poison message goes to the dead-letter queue after three attempts.
var work = new WorkQueue(maxAttempts: 3);
foreach (var body in new[] { "ok-1", "poison", "ok-2" }) work.Publish(body);
int attempts = 0;
work.Drain(body =>
{
    if (body == "poison") { attempts++; throw new InvalidOperationException("cannot parse"); }
});
Console.WriteLine($"done: [{string.Join(",", work.Done)}], dead letters: [{string.Join(",", work.DeadLetters)}], poison attempts: {attempts}");
```

```text
done: [ok-1,ok-2], dead letters: [poison], poison attempts: 3
```

Walk-through: the good messages were processed, the poison one was tried three times and set aside in the DLQ without blocking the others (put back at the tail of the queue, it does not hold up those behind it). Monitoring the DLQ is mandatory: a growing dead-letter queue is a signal of a problem, and manual handling afterwards either fixes the message and returns it or discards it.

## When to use

| Situation | Does it fit |
|---|---|
| The operation can be done later (an email, a recomputation, indexing) | yes: the user's response does not wait |
| One event is needed by several independent services | yes: a log or publish-subscribe |
| An immediate answer with a result is needed (a password check) | no: a synchronous call |
| Load peaks must be smoothed | yes: the queue absorbs the spike, consumers work it off |
| Strict consistency between services "at once" | careful: messages give eventual consistency |

| Criterion | Queue (RabbitMQ) | Log (Kafka) | Direct call |
|---|---|---|---|
| Re-reading | no | yes | — |
| Order | within a queue | within a partition | as called |
| Decoupling in time | yes | yes | no |
| Complexity | medium | higher | low |
| Latency | low | low–medium | lowest |

Background tasks inside one .NET application are in the [recipe](../../../csharp/recipes/background-jobs/overview.en.md); a separate broker is needed when messages go between services or must survive a restart.

## Try it yourself

<details>
<summary>1. Change <code>crashOn</code> to <code>"m3"</code> in the "acknowledge after processing" variant. What is the balance?</summary>

The message 30 that crashed will be delivered again: the messages 10 and 20 are counted once and 30 twice, so 10 + 20 + 30 + 30 = 90. With `ApplyOnce` the balance is 60. A repeat is possible for any message the consumer crashed on.

</details>

<details>
<summary>2. What happens to <code>poison</code> if <code>maxAttempts</code> is raised to 100?</summary>

The message will be tried up to a hundred times before reaching the DLQ, spending the consumer's resources the whole time and delaying the retries of other messages. The number of attempts is kept small, with a pause between attempts (retry with delay, [module 09](../09-reliability-patterns/basics.en.md)).

</details>

<details>
<summary>3. The group <code>search</code> suddenly went down for a day. What happens in the log and in the queue?</summary>

In a log the events remain (until the retention period ends), and after returning the group reads everything from where it stopped; it matters that retention exceeds the possible downtime. In a queue the messages pile up in its queue, and the growing length is a signal for monitoring and a reason to apply backpressure.

</details>

## Beginner mistakes

- ❌ Acknowledging a message before processing → ✅ after processing, with an idempotent consumer.
- ❌ Assuming a message arrives exactly once → ✅ be ready for a repeat.
- ❌ Putting an object of tens of megabytes into a message → ✅ put a link to a file in object storage.
- ❌ Naming an event as an order (`SendEmail`) → ✅ past tense (`OrderPaid`).
- ❌ Leaving a buffer unbounded → ✅ bound the size and decide what to do on overflow.
- ❌ Not monitoring the DLQ → ✅ dead letters must raise an alarm.

## Summary

- Messages decouple services in time: the sender does not wait for receivers; a command is addressed to one owner, an event to any number of subscribers.
- A queue deletes a message after processing, a log keeps it and lets each group read repeatedly with its own position.
- Acknowledging before processing loses messages, after causes repeats; exactly one effect comes from a repeat plus an idempotent consumer.
- Backpressure bounds the buffer: wait, evict the old or drop the new, by the meaning of the data.
- Poison messages go to the DLQ after several attempts without blocking the rest.

**Next:** messages solve decoupling, but synchronous calls between services remain, and they hang and fail. How to make them reliable is in [module 09 · Reliability patterns](../09-reliability-patterns/basics.en.md).

## Related materials

- Next level: [advanced theory](advanced.en.md) — delivery semantics, ordering, backpressure, dead letter
- Before: [07 · Consistency and CAP](../07-consistency-and-cap/basics.en.md)
- Next module: [09 · Reliability patterns](../09-reliability-patterns/basics.en.md)
- Analogue: [RabbitMQ](../../../rabbitmq/modules/01-messaging-basics/overview.en.md), [Kafka](../../../kafka/modules/01-kafka-basics/overview.en.md), [Background tasks in .NET](../../../csharp/recipes/background-jobs/overview.en.md)

## Sources

- [RabbitMQ: confirms](https://www.rabbitmq.com/docs/confirms)
- [Competing Consumers pattern](https://learn.microsoft.com/azure/architecture/patterns/competing-consumers)
