---
title: "Основы Kafka"
lang: ru
track: kafka
kind: module
doc: overview
slug: 01-kafka-basics
part: 1
levels: [1, 2, 3, 4]
tags: [kafka, topic, partition, offset, consumer-group, kraft, log]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-04
---

# Основы Kafka

🌐 **Русский** · [English](overview.en.md)

## Коротко

Kafka хранит записи в **журнале**: тема делится на партиции, каждая партиция — упорядоченная последовательность записей с возрастающими **смещениями**. Производитель дописывает записи, потребитель читает их, помня свою позицию; чтение ничего не удаляет, поэтому одни и те же данные читают многие независимые группы и перечитывают при необходимости.

## Ключевые идеи

- **Журнал, а не очередь:** запись остаётся до окончания срока хранения (по умолчанию 168 ч).
- **Тема → партиции:** порядок гарантирован только внутри партиции; партиции можно добавлять, но не убирать.
- **Ключ определяет партицию:** записи с одним ключом в одной партиции.
- **`produce` асинхронна:** результат — в обратном вызове, нужен `flush()`.
- **Позиция группы хранится в Kafka** (`__consumer_offsets`); `auto.offset.reset` действует, только если позиции нет.
- **KRaft:** метаданные хранит встроенный кворум контроллеров, без ZooKeeper.
- **Автосоздание тем включено** в этом образе: опечатка создаёт новую тему.

## Минимальный пример

```python
p = Producer({"bootstrap.servers": "localhost:9092"})
p.produce("orders", key=b"user1", value=b"order-1")
p.flush()
```

Всё запускалось на настоящем Apache Kafka 4.3.1 в Docker (см. [базовую теорию](basics.ru.md)).

## Когда применять и когда нет

| Задача | Kafka |
|---|---|
| Поток событий с повторным чтением и многими читателями | подходит |
| Журнал изменений, аудит, интеграция систем | подходит |
| Сложная маршрутизация и удаление после обработки | рассмотрите очередь ([RabbitMQ](../../../rabbitmq/overview.ru.md)) |

- ❌ Не ждите порядка по всей теме.
- ❌ Не полагайтесь на автосоздание тем в рабочей системе.

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | журнал, тема, партиции, запись, чтение, смещения, ключи |
| [2. Продвинутая теория](advanced.ru.md) | брокер и KRaft, конфигурация, внутренние темы, позиции групп |
| [3. Экспертная теория](expert.ru.md) | справочник модели и API, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn kafka 01-kafka-basics level 5` |
| 6. Тесты | пока не созданы — `/learn kafka 01-kafka-basics level 6` |

## Связанные материалы

- Пререквизиты: [трек Python](../../../python/overview.ru.md)
- Дальше: [02 · Производители](../02-producers/overview.ru.md)
- Аналоги в других треках: [RabbitMQ](../../../rabbitmq/modules/01-messaging-basics/overview.ru.md)
- [Масштабирование и consistent hashing](../../../system-design/modules/02-scalability-and-load-balancing/overview.ru.md)
- [System design: сообщения и события](../../../system-design/modules/08-messaging-and-events/overview.ru.md)
- [System design: event sourcing и CQRS](../../../system-design/modules/13-event-sourcing-and-cqrs/overview.ru.md)
- [Инструмент Kafka CLI](../../tools/kafka-cli/overview.ru.md)
