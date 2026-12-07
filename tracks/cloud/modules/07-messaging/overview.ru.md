---
title: "07 · Обмен сообщениями"
lang: ru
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

# 07 · Обмен сообщениями

🌐 **Русский** · [English](overview.en.md)

> Три сервиса Azure решают разные задачи: Service Bus — надёжные команды и очереди, Event Grid — уведомления о событиях, Event Hubs — поток большого объёма.

## Коротко

Выбор начинается с вопроса: это поручение, которое должен выполнить кто-то один, или факт, о котором могут узнать многие. Брокеры здесь не запускались: поведение описано по документации, код — модели на .NET 11.

## Ключевые идеи

- Команда — в очередь, событие — подписчикам, телеметрия — в поток.
- Доставка at-least-once: обработчик обязан быть идемпотентным.
- Peek-lock удаляет сообщение только после подтверждения.
- Dead-letter очередь сама не очищается: за ней следят.
- Порядок гарантируется только в пределах сессии или партиции.

## Минимальный пример

```csharp
await using var client = new ServiceBusClient("<namespace>.servicebus.windows.net", new ManagedIdentityCredential(ManagedIdentityId.SystemAssigned));
await client.CreateSender("orders").SendMessageAsync(new ServiceBusMessage("order-1") { MessageId = "order-1" });
```

## Когда использовать и когда нет

| Задача | Сервис |
|---|---|
| Заказ, платёж, команда с гарантиями | Service Bus |
| «Файл загружен», «ресурс изменился» | Event Grid |
| Телеметрия, клики, журналы потоком | Event Hubs |
| Очень простая дешёвая очередь | Storage Queues |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | какой брокер для чего, очереди и топики, события и потоки |
| [2. Продвинутая теория](advanced.ru.md) | peek-lock, dead-letter, сессии, дубликаты, повторы доставки |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn cloud 07-messaging level 5` |
| 6. Тесты | пока не создан — `/learn cloud 07-messaging level 6` |

## Связанные материалы

- [04 · Хранилище](../../modules/04-storage/overview.ru.md)
- [Сообщения и события](../../../system-design/modules/08-messaging-and-events/overview.ru.md)
- [RabbitMQ: надёжность](../../../rabbitmq/modules/05-reliability/overview.ru.md)
- [Kafka: потребители и группы](../../../kafka/modules/03-consumers-and-groups/overview.ru.md)
- [Облака: serverless](../08-serverless/overview.ru.md)
