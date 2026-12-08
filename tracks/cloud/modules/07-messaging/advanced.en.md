---
title: "07 · Messaging: advanced"
lang: en
track: cloud
kind: module
doc: advanced
slug: 07-messaging
part: 2
tags: [messaging, service-bus, event-grid, event-hubs, idempotency]
versions: "Azure Service Bus; Azure Event Grid; Azure Event Hubs; .NET 11"
status: draft
updated: 2026-12-08
---

# 07 · Messaging: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Delivery guarantees.

## Peek-lock and dead-lettering

| Mode | Behaviour |
|---|---|
| Receive-and-delete | removed on receipt; a failure loses the message |
| Peek-lock | locked; the receiver calls Complete, Abandon or DeadLetter |

The lock is 1 minute by default and 5 at most — renew it for longer work. Abandoning and lock expiry raise the delivery count; after 10 (by default) the message goes to the dead-letter queue. A model:

```csharp
const int maxDeliveryCount = 10;
var queue = new Queue<Message>([new("order-1", 0), new("broken", 0), new("order-2", 0)]);
var deadLetters = new List<string>();

while (queue.TryDequeue(out var message))
{
    var delivery = message with { DeliveryCount = message.DeliveryCount + 1 };
    try
    {
        if (delivery.Body == "broken") throw new FormatException();
        Console.WriteLine($"completed {delivery.Body}");
    }
    catch (FormatException) // abandon: the message becomes available again
    {
        if (delivery.DeliveryCount >= maxDeliveryCount) deadLetters.Add($"{delivery.Body} after {delivery.DeliveryCount} deliveries");
        else queue.Enqueue(delivery);
    }
}
Console.WriteLine($"dead-letter queue: {string.Join(", ", deadLetters)}");

record Message(string Body, int DeliveryCount);
```

```text
completed order-1
completed order-2
dead-letter queue: broken after 10 deliveries
```

Expired messages (when enabled) and those dead-lettered by the application land there too. Nothing leaves the DLQ by itself: set up an alert and a triage procedure.

## Duplicates and idempotency

Duplicate detection (Standard and Premium) discards a repeated **send** with the same `MessageId` within a window: 10 minutes by default, from 20 seconds to 7 days. It does not protect against repeated **delivery**: if a handler did the work and crashed before Complete, the message arrives again. Hence:

```csharp
var processed = new HashSet<string>(); // in production: a table updated in the same transaction
var balance = 0;
string[] deliveries = ["m1", "m2", "m1", "m1", "m3"]; // at-least-once delivery

foreach (var id in deliveries)
{
    if (!processed.Add(id)) { Console.WriteLine($"{id}: duplicate, skipped"); continue; }
    balance += 100;
}
Console.WriteLine($"balance: {balance}");
```

```text
m1: duplicate, skipped
m1: duplicate, skipped
balance: 300
```

## Ordering and sessions

Competing receivers process in parallel, so processing order is not guaranteed even when extraction order is kept. Sessions solve it: messages with one `SessionId` are handled by one receiver in order, while different sessions run in parallel. With sessions enabled on a queue, ordinary messages without a `SessionId` cannot be sent.

## Event Grid delivery

Event Grid delivers **at least once** with no ordering guarantee. Codes 200–204 count as success. Otherwise it retries with growing delays (10 s, 30 s, 1 min, 5, 10, 30 min, 1, 3, 6 h, then every 12 h) until 30 attempts or 24 hours are used up, whichever first. The arithmetic:

```csharp
TimeSpan[] schedule =
[
    TimeSpan.FromSeconds(10), TimeSpan.FromSeconds(30), TimeSpan.FromMinutes(1), TimeSpan.FromMinutes(5),
    TimeSpan.FromMinutes(10), TimeSpan.FromMinutes(30), TimeSpan.FromHours(1), TimeSpan.FromHours(3),
    TimeSpan.FromHours(6), TimeSpan.FromHours(12),
];
var elapsed = TimeSpan.Zero;
var attempts = 1;
foreach (var wait in schedule)
{
    elapsed += wait;
    if (elapsed > TimeSpan.FromHours(24)) break;
    attempts++;
}
Console.WriteLine($"attempts that fit into 24 hours: {attempts}");
```

```text
attempts that fit into 24 hours: 11
```

So with default settings the time limit comes first. Dead-lettering to storage is off by default: without it an undelivered event is lost. Some errors (such as `400` and `413`) are not retried at all.

> ⚠️ Check: The schedule follows the documentation and is approximate: the real service adds jitter and may skip attempts.

## Related materials

- [Expert theory](expert.en.md)
- [04 · Storage](../../modules/04-storage/overview.en.md)
- [Messaging and events](../../../system-design/modules/08-messaging-and-events/overview.en.md)
- [RabbitMQ reliability](../../../rabbitmq/modules/05-reliability/overview.en.md)
- [Kafka consumers and groups](../../../kafka/modules/03-consumers-and-groups/overview.en.md)

## Sources

- [Compare messaging services](https://learn.microsoft.com/en-us/azure/service-bus-messaging/compare-messaging-services)
- [Locks and settlement](https://learn.microsoft.com/en-us/azure/service-bus-messaging/message-transfers-locks-settlement)
- [Dead-letter queues](https://learn.microsoft.com/en-us/azure/service-bus-messaging/service-bus-dead-letter-queues)
- [Duplicate detection](https://learn.microsoft.com/en-us/azure/service-bus-messaging/duplicate-detection)
- [Message sessions](https://learn.microsoft.com/en-us/azure/service-bus-messaging/message-sessions)
- [Service Bus quotas](https://learn.microsoft.com/en-us/azure/service-bus-messaging/service-bus-quotas)
- [Event Grid delivery and retry](https://learn.microsoft.com/en-us/azure/event-grid/delivery-and-retry)
- [Event Hubs features](https://learn.microsoft.com/en-us/azure/event-hubs/event-hubs-features)
