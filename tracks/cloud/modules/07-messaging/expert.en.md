---
title: "07 · Messaging: expert"
lang: en
track: cloud
kind: module
doc: expert
slug: 07-messaging
part: 2
tags: [messaging, service-bus, event-grid, event-hubs, idempotency]
versions: "Azure Service Bus; Azure Event Grid; Azure Event Hubs; .NET 11"
status: draft
updated: 2026-12-08
---

# 07 · Messaging: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

Builds on the [basic](basics.en.md) and [advanced theory](advanced.en.md). Streams, architectural techniques and equivalents.

## Event Hubs as a log

```csharp
var log = new List<string>[] { [], [] }; // two partitions, nothing is removed on read
foreach (var (device, value) in new[] { ("a", 1), ("b", 1), ("a", 2), ("b", 2), ("a", 3) })
    log[device == "a" ? 0 : 1].Add($"{device}{value}");

var checkpoints = new Dictionary<string, int[]> { ["alerts"] = [0, 0], ["archive"] = [0, 0] };

Read("alerts", 0, 2);
Read("archive", 0, 3);
Read("alerts", 0, 2);

void Read(string group, int partition, int max)
{
    var batch = log[partition].Skip(checkpoints[group][partition]).Take(max).ToList();
    checkpoints[group][partition] += batch.Count; // checkpoint after processing
    Console.WriteLine($"{group,-7} p{partition}: {string.Join(" ", batch)}");
}
```

```text
alerts  p0: a1 a2
archive p0: a1 a2 a3
alerts  p0: a3
```

- Each consumer group reads the stream independently and keeps its own positions (checkpoints) — the consumer's job, usually in Blob Storage.
- Order exists only within a partition: send events of one object with one partition key.
- The partition count is set at creation; in Standard it cannot change, in Premium and Dedicated it can only grow.
- Retention is up to 7 days in Standard, up to 90 in Premium and Dedicated.
- One active reader per partition in a group — parallelism is bounded by the partition count.

This is the same model as [Kafka](../../../kafka/modules/03-consumers-and-groups/overview.en.md).

## The outbox and consistency

Writing to a database and sending a message cannot be atomic: a failure may strike between them. The **transactional outbox**: the change and a "send this message" record are saved in one transaction, and a separate process sends such records and marks them. It may send twice — the receiver is idempotent.

## Operations and equivalents

- Monitor queue length and the age of the oldest message: an early sign of trouble.
- Scale handlers by the queue, but mind what the database behind them can take.
- Version message formats: old messages outlive a deployment.

| Azure | AWS | Google Cloud |
|---|---|---|
| Service Bus queues | SQS | Cloud Tasks |
| Service Bus topics | SNS | Pub/Sub |
| Event Grid | EventBridge, SNS | Eventarc, Pub/Sub |
| Event Hubs | Kinesis Data Streams | Pub/Sub |

> ⚠️ Check: The mappings are approximate: the services differ in guarantees and model.

## Interview questions

<details><summary>1. A command versus an event?</summary>

One receiver executes a command; anyone may learn of an event.

→ [basics](basics.en.md#three-kinds-of-messaging)

</details>

<details><summary>2. What does each topic subscription get?</summary>

Its own copy of the message.

→ [basics](basics.en.md#service-bus-queues-and-topics)

</details>

<details><summary>3. What if a receiver crashes in peek-lock?</summary>

The lock expires and the message returns.

→ [advanced](advanced.en.md#peek-lock-and-dead-lettering)

</details>

<details><summary>4. When does a message go to the DLQ?</summary>

Delivery count exceeded, TTL expired, or explicitly.

→ [advanced](advanced.en.md#peek-lock-and-dead-lettering)

</details>

<details><summary>5. Does duplicate detection replace idempotency?</summary>

No.

→ [advanced](advanced.en.md#duplicates-and-idempotency)

</details>

<details><summary>6. How to keep order per order?</summary>

A session keyed by the order id.

→ [advanced](advanced.en.md#ordering-and-sessions)

</details>

<details><summary>7. What is lost without Event Grid dead-lettering?</summary>

Undelivered events.

→ [advanced](advanced.en.md#event-grid-delivery)

</details>

<details><summary>8. What limits a consumer group's parallelism?</summary>

The partition count.

→ [expert](expert.en.md#event-hubs-as-a-log)

</details>

<details><summary>9. Who stores the read position?</summary>

The consumer, via checkpoints.

→ [expert](expert.en.md#event-hubs-as-a-log)

</details>

<details><summary>10. Why an outbox?</summary>

To not lose a message between the database write and the send.

→ [expert](expert.en.md#the-outbox-and-consistency)

</details>


## Related materials

- [Quiz](quiz.en.md)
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
