---
title: "07 · Messaging"
lang: en
track: cloud
kind: module
doc: overview
slug: 07-messaging
part: 2
levels: [1, 2, 3, 4]
tags: [messaging, service-bus, event-grid, event-hubs, idempotency]
versions: "Azure Service Bus; Azure Event Grid; Azure Event Hubs; .NET 11"
status: draft
updated: 2026-12-04
---

# 07 · Messaging

🌐 [Русский](overview.ru.md) · **English**

> Three Azure services solve different problems: Service Bus for reliable commands and queues, Event Grid for event notifications, Event Hubs for high-volume streams.

## In short

Choosing starts with a question: is it an instruction one consumer must carry out, or a fact many may learn about? The brokers were not run here: behaviour follows the documentation, and the code is .NET 11 models.

## Key ideas

- A command goes to a queue, an event to subscribers, telemetry to a stream.
- Delivery is at-least-once: handlers must be idempotent.
- Peek-lock removes a message only after it is settled.
- The dead-letter queue never cleans itself: watch it.
- Order is guaranteed only within a session or a partition.

## Minimal example

```csharp
await using var client = new ServiceBusClient("<namespace>.servicebus.windows.net", new ManagedIdentityCredential(ManagedIdentityId.SystemAssigned));
await client.CreateSender("orders").SendMessageAsync(new ServiceBusMessage("order-1") { MessageId = "order-1" });
```

## When to use and when not

| Task | Service |
|---|---|
| An order, a payment, a command with guarantees | Service Bus |
| "File uploaded", "resource changed" | Event Grid |
| Telemetry, clicks, logs as a stream | Event Hubs |
| A very simple cheap queue | Storage Queues |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | which broker for what, queues and topics, events and streams |
| [2. Advanced theory](advanced.en.md) | peek-lock, dead-letter, sessions, duplicates, delivery retries |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cloud 07-messaging level 5` |
| 6. Tests | not created yet — `/learn cloud 07-messaging level 6` |

## Related materials

- [04 · Storage](../../modules/04-storage/overview.en.md)
- [Messaging and events](../../../system-design/modules/08-messaging-and-events/overview.en.md)
- [RabbitMQ reliability](../../../rabbitmq/modules/05-reliability/overview.en.md)
- [Kafka consumers and groups](../../../kafka/modules/03-consumers-and-groups/overview.en.md)
- [Cloud: serverless](../08-serverless/overview.en.md)
