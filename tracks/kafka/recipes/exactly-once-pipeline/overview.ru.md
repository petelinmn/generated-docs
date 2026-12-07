---
title: "Конвейер exactly-once"
lang: ru
track: kafka
kind: recipe
doc: overview
slug: exactly-once-pipeline
part: 3
levels: [1, 2, 3, 4]
tags: [kafka, exactly-once, transactions, consume-process-produce, zombie-fencing]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-07
---

# Конвейер exactly-once

🌐 **Русский** · [English](overview.en.md)

> Чтение из темы, обработка и запись в другую тему так, чтобы сбой не давал ни потерь, ни дубликатов в результате.

## Коротко

Результаты и смещения входа записываются одной транзакцией: либо видно и то и другое, либо ничего. Читатели результата используют `read_committed`, а `transactional.id` отсекает устаревшие экземпляры. Гарантия действует только внутри Kafka. Примеры выполнены на Kafka 4.3.1 с одним брокером.

## Ключевые идеи

- Смещения фиксируются продюсером внутри транзакции, а не потребителем.
- Авто-коммит выключен.
- Читатели должны быть `read_committed`.
- После отмены транзакции нужно перемотать потребителя.
- Внешние эффекты требуют своей идемпотентности.

## Минимальный пример

```python
producer.begin_transaction()
producer.produce("ledger", value=result)
producer.send_offsets_to_transaction(consumer.position(consumer.assignment()), consumer.consumer_group_metadata())
producer.commit_transaction()
```

## Когда использовать и когда нет

| Ситуация | Решение |
|---|---|
| Преобразование Kafka → Kafka, дубликаты недопустимы | транзакции, как здесь |
| Дубликаты допустимы или отсеиваются получателем | at-least-once: проще и быстрее |
| Приёмник — база данных | идемпотентная запись или смещения в той же транзакции базы |
| Агрегации и состояние | Kafka Streams с `exactly_once_v2` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | транзакция из результата и смещения, сбой без дубликатов |
| [2. Продвинутая теория](advanced.ru.md) | обработка ошибок транзакции, зомби-экземпляры, пакеты и масштабирование |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn kafka exactly-once-pipeline level 5` |
| 6. Тесты | пока не создан — `/learn kafka exactly-once-pipeline level 6` |

## Связанные материалы

- [05 · Семантика доставки](../../modules/05-delivery-semantics/overview.ru.md)
- [12 · Потоковая обработка](../../modules/12-stream-processing/overview.ru.md)
- [Потребитель с повторами и DLT](../../recipes/consumer-with-retries/overview.ru.md)
- [Transactional outbox](../outbox/overview.ru.md)
- [System design: распределённые транзакции](../../../system-design/modules/10-distributed-transactions/overview.ru.md)
