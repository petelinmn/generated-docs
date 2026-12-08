---
title: "07 · Messaging: basics"
lang: en
track: cloud
kind: module
doc: basics
slug: 07-messaging
part: 2
tags: [messaging, service-bus, event-grid, event-hubs, idempotency]
versions: "Azure Service Bus; Azure Event Grid; Azure Event Hubs; .NET 11"
status: draft
updated: 2026-12-08
---

# 07 · Messaging: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The services and how they differ.

## Three kinds of messaging

| | Service Bus | Event Grid | Event Hubs |
|---|---|---|---|
| Carries | commands and messages with important payloads | event notifications | a stream of events |
| Model | a queue, or a topic with subscriptions | push to subscribers (pull also exists) | a partitioned log |
| After reading | the message is removed | delivered and forgotten | kept until retention ends |
| Ordering | within a session | not guaranteed | within a partition |

Storage Queues from the [storage module](../04-storage/basics.en.md) are the simplest option, without topics, sessions or deduplication.

## Service Bus queues and topics

A queue: one of the competing receivers handles each message. A topic: every subscription gets its own copy, and filters decide what lands in it. Message size: up to 256 KB on Basic and Standard; on Premium up to 100 MB over AMQP. Basic supports neither sessions nor duplicate detection.

## Sending and receiving

This is the code with the `Azure.Messaging.ServiceBus` package:

```csharp
var sender = client.CreateSender("orders");
await sender.SendMessageAsync(new ServiceBusMessage("order-1") { MessageId = "order-1" });

var receiver = client.CreateReceiver("orders"); // peek-lock by default
var message = await receiver.ReceiveMessageAsync();
await Handle(message.Body.ToString());
await receiver.CompleteMessageAsync(message);
```

For continuous processing there is `ServiceBusProcessor`, which receives, calls your handler and renews locks itself.

> ⚠️ Check: This fragment was not run: it needs Service Bus or its emulator, and starting the emulator requires accepting a licence agreement.

## Related materials

- [Advanced theory](advanced.en.md)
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
