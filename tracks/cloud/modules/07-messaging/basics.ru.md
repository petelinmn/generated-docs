---
title: "07 · Обмен сообщениями: базовая теория"
lang: ru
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

# 07 · Обмен сообщениями: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Сервисы и чем они различаются.

## Три вида сообщений

| | Service Bus | Event Grid | Event Hubs |
|---|---|---|---|
| Что передаётся | команды и сообщения с важным содержимым | уведомления о событиях | поток событий |
| Модель | очередь или топик с подписками | push подписчикам (есть и pull) | журнал с партициями |
| После чтения | сообщение удаляется | доставлено — забыто | хранится до конца срока удержания |
| Порядок | в пределах сессии | не гарантирован | в пределах партиции |

Storage Queues из [модуля о хранилище](../04-storage/basics.ru.md) — самый простой вариант без топиков, сессий и дедупликации.

## Очереди и топики Service Bus

Очередь: каждое сообщение обрабатывает один из конкурирующих получателей. Топик: каждая подписка получает свою копию, фильтры решают, что в неё попадёт. Размер сообщения: до 256 КБ на Basic и Standard; на Premium до 100 МБ по AMQP. Basic не поддерживает сессии и обнаружение дубликатов.

## Отправка и получение

Так выглядит код с пакетом `Azure.Messaging.ServiceBus`:

```csharp
var sender = client.CreateSender("orders");
await sender.SendMessageAsync(new ServiceBusMessage("order-1") { MessageId = "order-1" });

var receiver = client.CreateReceiver("orders"); // peek-lock by default
var message = await receiver.ReceiveMessageAsync();
await Handle(message.Body.ToString());
await receiver.CompleteMessageAsync(message);
```

Для постоянной обработки есть `ServiceBusProcessor`, который сам получает сообщения, вызывает обработчик и продлевает блокировки.

> ⚠️ Проверить: 

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [04 · Хранилище](../../modules/04-storage/overview.ru.md)
- [Сообщения и события](../../../system-design/modules/08-messaging-and-events/overview.ru.md)
- [RabbitMQ: надёжность](../../../rabbitmq/modules/05-reliability/overview.ru.md)
- [Kafka: потребители и группы](../../../kafka/modules/03-consumers-and-groups/overview.ru.md)

## Источники

- [Compare messaging services](https://learn.microsoft.com/en-us/azure/service-bus-messaging/compare-messaging-services)
- [Locks and settlement](https://learn.microsoft.com/en-us/azure/service-bus-messaging/message-transfers-locks-settlement)
- [Dead-letter queues](https://learn.microsoft.com/en-us/azure/service-bus-messaging/service-bus-dead-letter-queues)
- [Duplicate detection](https://learn.microsoft.com/en-us/azure/service-bus-messaging/duplicate-detection)
- [Message sessions](https://learn.microsoft.com/en-us/azure/service-bus-messaging/message-sessions)
- [Service Bus quotas](https://learn.microsoft.com/en-us/azure/service-bus-messaging/service-bus-quotas)
- [Event Grid delivery and retry](https://learn.microsoft.com/en-us/azure/event-grid/delivery-and-retry)
- [Event Hubs features](https://learn.microsoft.com/en-us/azure/event-hubs/event-hubs-features)
