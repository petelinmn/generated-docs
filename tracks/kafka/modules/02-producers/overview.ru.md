---
title: "Производители"
lang: ru
track: kafka
kind: module
doc: overview
slug: 02-producers
part: 1
levels: [1, 2, 3, 4]
tags: [kafka, producer, partitioning, acks, idempotence, batching, compression]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-28
---

# Производители

🌐 **Русский** · [English](overview.en.md)

## Коротко

Производитель выбирает партицию записи (по явному номеру, по хешу ключа или сам), собирает записи в пакеты и отправляет их лидеру партиции. Надёжность задают `acks` и идемпотентность, задержку и пропускную способность — `linger.ms` и сжатие. Результат каждой записи приходит в обратном вызове.

## Ключевые идеи

- **Партиция:** явная > хеш ключа > выбор клиента; без ключа нет порядка и равномерности.
- **`acks`:** `0` — не ждать (смещение неизвестно), `1` — лидер, `all` — лидер и синхронные реплики.
- **`produce` асинхронна:** результат — в `on_delivery`, нужен `flush()`; ошибки: `MSG_SIZE_TOO_LARGE` при `produce`, `_MSG_TIMED_OUT` в обратном вызове.
- **Идемпотентность** требует `acks=all`; иначе `_INVALID_ARG`.
- **`linger.ms`** добавляет задержку (≈100 мс при `100`).
- **Сжатие** применяется к пакету; на реальных данных выигрыш в разы.

## Минимальный пример

```python
p = Producer({"bootstrap.servers": "localhost:9092", "acks": "all", "enable.idempotence": True})
p.produce("orders", key=b"user1", value=b"order-1", on_delivery=lambda err, msg: print(err, msg.offset()))
p.flush()
```

Всё запускалось на настоящем Apache Kafka 4.3.1 в Docker (см. [базовую теорию](basics.ru.md)).

## Когда применять и когда нет

| Задача | Настройка |
|---|---|
| Порядок записей клиента | ключ — идентификатор клиента |
| Нельзя терять и дублировать | `acks=all`, идемпотентность, проверка `err` |
| Низкая задержка | малый `linger.ms` |
| Экономия диска и сети | сжатие `lz4`/`zstd` |

- ❌ Не используйте `acks=0` для важных данных.
- ❌ Не забывайте `flush()` и проверку `err`.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | выбор партиции, обратный вызов, `acks`, ошибки |
| [2. Продвинутая теория](advanced.ru.md) | идемпотентность, `linger.ms`, сжатие, таймауты |
| [3. Экспертная теория](expert.ru.md) | справочник параметров и ошибок, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn kafka 02-producers level 5` |
| 6. Тесты | пока не созданы — `/learn kafka 02-producers level 6` |

## Связанные материалы

- Пререквизиты: [01 · Основы Kafka](../01-kafka-basics/overview.ru.md)
- Дальше: [03 · Потребители и группы](../03-consumers-and-groups/overview.ru.md)
- Аналоги в других треках: [RabbitMQ: надёжность и подтверждения издателя](../../../rabbitmq/modules/05-reliability/overview.ru.md)
- [10 · Производительность](../10-performance/overview.ru.md) — пакеты, `linger.ms`, сжатие
- [Библиотека confluent-kafka](../../libraries/confluent-kafka/overview.ru.md)
- Пакетирование на стороне приёмника: ClickHouse: [Загрузка данных](../../../clickhouse/modules/05-inserting-data/overview.ru.md)
