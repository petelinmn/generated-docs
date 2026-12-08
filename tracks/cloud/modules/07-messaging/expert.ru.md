---
title: "07 · Обмен сообщениями: экспертная теория"
lang: ru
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

# 07 · Обмен сообщениями: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

Опирается на [базовую](basics.ru.md) и [продвинутую теорию](advanced.ru.md).

## Event Hubs как журнал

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

- Каждая consumer group читает поток независимо и хранит свои позиции (checkpoint) — это обязанность потребителя, обычно в Blob Storage.
- Порядок есть только внутри партиции: события одного объекта отправляйте с одним ключом партиции.
- Число партиций задаётся при создании; в Standard изменить нельзя, в Premium и Dedicated — только увеличить.
- Удержание в Standard — до 7 дней, в Premium и Dedicated — до 90.
- Один активный читатель на партицию в группе — предел параллелизма равен числу партиций.

Это та же модель, что у [Kafka](../../../kafka/modules/03-consumers-and-groups/overview.ru.md).

## Outbox и согласованность

Записать в базу и отправить сообщение атомарно нельзя: между двумя действиями возможен сбой. Приём **transactional outbox**: в одной транзакции сохраняются изменение и запись «отправить сообщение», а отдельный процесс отправляет такие записи и помечает их. Он может отправить дважды — получатель идемпотентен.

## Эксплуатация и соответствия

- Мониторьте длину очереди и возраст самого старого сообщения: это раннее сообщение о проблеме.
- Масштабируйте обработчики по очереди, но с учётом того, что выдержит база за ними.
- Версионируйте формат сообщений: старые сообщения живут дольше деплоя.

| Azure | AWS | Google Cloud |
|---|---|---|
| Service Bus queues | SQS | Cloud Tasks |
| Service Bus topics | SNS | Pub/Sub |
| Event Grid | EventBridge, SNS | Eventarc, Pub/Sub |
| Event Hubs | Kinesis Data Streams | Pub/Sub |

> ⚠️ Проверить: 

## Вопросы с собеседований

<details><summary>1. Чем команда отличается от события?</summary>

Команду выполняет один получатель, о событии узнают все желающие.

→ [основы](basics.ru.md#три-вида-сообщений)

</details>

<details><summary>2. Что получает каждая подписка топика?</summary>

Свою копию сообщения.

→ [основы](basics.ru.md#очереди-и-топики-service-bus)

</details>

<details><summary>3. Что будет с сообщением, если получатель упал в peek-lock?</summary>

Блокировка истечёт, и оно вернётся.

→ [продвинутая](advanced.ru.md#peek-lock-и-dead-letter)

</details>

<details><summary>4. Когда сообщение уходит в DLQ?</summary>

Превышено число доставок, истёк TTL или явно.

→ [продвинутая](advanced.ru.md#peek-lock-и-dead-letter)

</details>

<details><summary>5. Заменяет ли обнаружение дубликатов идемпотентность?</summary>

Нет.

→ [продвинутая](advanced.ru.md#дубликаты-и-идемпотентность)

</details>

<details><summary>6. Как сохранить порядок по заказу?</summary>

Сессия с идентификатором заказа.

→ [продвинутая](advanced.ru.md#порядок-и-сессии)

</details>

<details><summary>7. Что теряется без dead-letter в Event Grid?</summary>

Недоставленные события.

→ [продвинутая](advanced.ru.md#доставка-event-grid)

</details>

<details><summary>8. Чем ограничен параллелизм consumer group?</summary>

Числом партиций.

→ [эксперт](expert.ru.md#event-hubs-как-журнал)

</details>

<details><summary>9. Кто хранит позицию чтения?</summary>

Потребитель, через checkpoint.

→ [эксперт](expert.ru.md#event-hubs-как-журнал)

</details>

<details><summary>10. Зачем outbox?</summary>

Чтобы не потерять сообщение между записью в базу и отправкой.

→ [эксперт](expert.ru.md#outbox-и-согласованность)

</details>


## Связанные материалы

- [Квиз](quiz.ru.md)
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
