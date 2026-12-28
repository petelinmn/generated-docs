---
title: "Темы, хранение и компактация"
lang: ru
track: kafka
kind: module
doc: overview
slug: 04-topics-and-retention
part: 1
levels: [1, 2, 3, 4]
tags: [kafka, retention, log-compaction, tombstone, segment, topic-config]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-28
---

# Темы, хранение и компактация

🌐 **Русский** · [English](overview.en.md)

## Коротко

Записи в Kafka удаляет не чтение, а политика очистки темы. По умолчанию это **срок хранения** (`retention.ms`, в образе 168 ч): журнал состоит из сегментов, и удаляются целые сегменты. Альтернатива — **компактация** (`cleanup.policy=compact`): остаётся последнее значение каждого ключа, ключ удаляют записью `None` (tombstone). Число партиций можно увеличить, но уменьшить нельзя, и увеличение меняет отображение ключей.

## Ключевые идеи

- **Сегменты — единица удаления;** срок — верхняя граница: в опыте журнал опустел целиком, включая последние записи.
- **Смещения не переиспользуются:** после очистки нумерация продолжается.
- **`kafka-delete-records.sh`** сдвигает `low_watermark`.
- **`segment.bytes` не меньше 1 МиБ.**
- **Компактация** сохраняет смещения (с пропусками); активный сегмент не очищается.
- **Tombstone** — запись с ключом и значением `None`; потребитель обрабатывает его как удаление.
- **Добавление партиций:** часть ключей меняет партицию; старый производитель не сразу узнаёт о новых.

## Минимальный пример

```python
fresh("ret", retention_ms=4000, segment_ms=1500)   # topic with a 4 s retention
```

Всё запускалось на настоящем Apache Kafka 4.3.1 в Docker с ускоренными проверками очистки (см. [базовую теорию](basics.ru.md)).

## Когда применять и когда нет

| Задача | Политика |
|---|---|
| История событий за период | `delete` и `retention.ms` |
| Текущее состояние по ключу | `compact` |
| Нужно «вечное» хранение | хранилище вне Kafka |

- ❌ Не рассчитывайте, что последняя запись переживёт срок.
- ❌ Не добавляйте партиции без оценки влияния на порядок по ключам.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [Практикум](practice.ru.md) | все команды модуля подряд с комментариями: от пустого терминала до очистки |
| [1. Базовая теория](basics.ru.md) | срок хранения, ручное удаление, настройки, поиск по времени |
| [2. Продвинутая теория](advanced.ru.md) | компактация, tombstone, добавление партиций |
| [3. Экспертная теория](expert.ru.md) | справочник настроек и инструментов, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn kafka 04-topics-and-retention level 5` |
| 6. Тесты | пока не созданы — `/learn kafka 04-topics-and-retention level 6` |

## Связанные материалы

- Пререквизиты: [01 · Основы Kafka](../01-kafka-basics/overview.ru.md), [03 · Потребители и группы](../03-consumers-and-groups/overview.ru.md)
- Дальше: [05 · Семантика доставки](../05-delivery-semantics/overview.ru.md)
- Аналоги в других треках: [RabbitMQ: очереди и доставка](../../../rabbitmq/modules/03-queues-and-delivery/overview.ru.md)
- [Жизненный цикл индексов в OpenSearch](../../../opensearch/modules/08-index-lifecycle/overview.ru.md)
- [System design: event sourcing и CQRS](../../../system-design/modules/13-event-sourcing-and-cqrs/overview.ru.md)
- [Секционирование PostgreSQL](../../../postgresql/modules/10-partitioning/overview.ru.md)
- [Модуль 12: потоковая обработка](../../modules/12-stream-processing/overview.ru.md)
- [Модуль 13: внутреннее устройство](../../modules/13-internals/overview.ru.md)
- ReplacingMergeTree в ClickHouse — аналог compaction: [Изменение данных и движки семейства MergeTree](../../../clickhouse/modules/08-updates-deletes-and-engines/overview.ru.md)
