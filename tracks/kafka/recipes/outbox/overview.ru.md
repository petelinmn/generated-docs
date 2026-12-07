---
title: "Transactional outbox"
lang: ru
track: kafka
kind: recipe
doc: overview
slug: outbox
part: 3
levels: [1, 2, 3, 4]
tags: [kafka, outbox, dual-write, change-data-capture, idempotency]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2; SQLite"
status: draft
updated: 2026-12-07
---

# Transactional outbox

🌐 **Русский** · [English](overview.en.md)

> Как изменить данные в базе и опубликовать событие так, чтобы одно не произошло без другого.

## Коротко

Записать в базу и в Kafka атомарно нельзя: это две системы. Outbox решает это так: событие сохраняется в таблицу той же транзакцией, что и изменение, а отдельный отправитель переносит строки в Kafka с повторами. Доставка получается «не менее раза», поэтому получатель отсеивает дубликаты по идентификатору события. Примеры выполнены с SQLite и Kafka 4.3.1.

## Ключевые идеи

- Не публикуйте событие прямо из бизнес-транзакции.
- Событие и изменение — в одной транзакции базы.
- Отправитель может повторить: нужен `event-id`.
- Ключ сообщения — идентификатор сущности.
- Outbox нужно чистить и наблюдать.

## Минимальный пример

```python
with db:
    db.execute("INSERT INTO orders VALUES (?, ?)", (order_id, total))
    db.execute("INSERT INTO outbox (event_id, topic, key, payload) VALUES (?, ?, ?, ?)", event)
```

## Когда использовать и когда нет

| Ситуация | Решение |
|---|---|
| Событие обязано соответствовать данным | outbox |
| Потеря редкого события допустима (метрика, лог) | прямая отправка после коммита |
| Много таблиц и высокая нагрузка | outbox и CDC (Debezium) |
| Вся логика Kafka → Kafka | транзакции Kafka, outbox не нужен |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | проблема двойной записи, таблица outbox и отправитель |
| [2. Продвинутая теория](advanced.ru.md) | порядок, несколько отправителей, идемпотентный получатель и очистка |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn kafka outbox level 5` |
| 6. Тесты | пока не создан — `/learn kafka outbox level 6` |

## Связанные материалы

- [05 · Семантика доставки](../../modules/05-delivery-semantics/overview.ru.md)
- [08 · Kafka Connect](../../modules/08-kafka-connect/overview.ru.md)
- [Конвейер exactly-once](../../recipes/exactly-once-pipeline/overview.ru.md)
- [RabbitMQ: outbox](../../../rabbitmq/recipes/outbox/overview.ru.md)
- [System design: распределённые транзакции](../../../system-design/modules/10-distributed-transactions/overview.ru.md)
