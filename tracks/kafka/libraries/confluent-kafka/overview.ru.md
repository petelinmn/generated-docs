---
title: "confluent-kafka"
lang: ru
track: kafka
kind: library
doc: overview
slug: confluent-kafka
part: 2
levels: [1, 2, 3, 4]
tags: [kafka, python, confluent-kafka, librdkafka, client-library]
versions: "Apache Kafka 4.3.1; confluent-kafka 2.16.2 (librdkafka 2.16.0)"
status: draft
updated: 2026-12-07
---

# confluent-kafka

🌐 **Русский** · [English](overview.en.md)

> Python-клиент Apache Kafka на базе C-библиотеки librdkafka: продюсер, потребитель, администрирование и транзакции.

## Коротко

Клиент асинхронный внутри: `produce` кладёт сообщение в локальную очередь, а результат приходит в callback, который выполняется только когда вы вызываете `poll` или `flush`. Настройки называются как в librdkafka, и их значения по умолчанию отличаются от Java-клиента. Примеры выполнены на confluent-kafka 2.16.2 и Kafka 4.3.1.

## Ключевые идеи

- Один продюсер на процесс; потребитель — по одному на поток.
- Без `flush` перед выходом сообщения теряются.
- Проверяйте ошибки в callback доставки и в `msg.error()`.
- Идемпотентность по умолчанию выключена.
- Партиционирование по ключу отличается от Java.

## Минимальный пример

```python
from confluent_kafka import Producer

producer = Producer({"bootstrap.servers": "localhost:9092", "enable.idempotence": True})
producer.produce("payments", key="ann", value="10", on_delivery=lambda err, msg: err and print(err))
producer.flush()
```

## Когда использовать и когда нет

| Ситуация | Выбор |
|---|---|
| Производительность, транзакции, поддержка Confluent | confluent-kafka |
| Нельзя ставить бинарные пакеты | чистый Python-клиент (`kafka-python`) |
| Полностью asyncio-приложение | `AIOProducer`/`AIOConsumer` или `aiokafka` |
| Скрипт на пару сообщений | консольные утилиты |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | продюсер, потребитель и админ-клиент |
| [2. Продвинутая теория](advanced.ru.md) | подтверждения доставки, переполнение очереди, фиксация позиций, ребалансировка и ошибки |
| [3. Экспертная теория](expert.ru.md) | справочник, внутреннее устройство, подвохи, вопросы с собеседований |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn kafka confluent-kafka level 5` |
| 6. Тесты | пока не создан — `/learn kafka confluent-kafka level 6` |

## Связанные материалы

- [02 · Продюсеры](../../modules/02-producers/overview.ru.md)
- [03 · Потребители и группы](../../modules/03-consumers-and-groups/overview.ru.md)
- [05 · Семантика доставки](../../modules/05-delivery-semantics/overview.ru.md)
- [Kafka CLI](../../tools/kafka-cli/overview.ru.md)
- [Python: asyncio](../../../python/modules/14-asyncio/overview.ru.md)
