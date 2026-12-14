---
title: "Потоковая обработка: базовая теория"
lang: ru
track: kafka
kind: module
doc: basics
slug: 12-stream-processing
part: 3
tags: [kafka, stream-processing, kafka-streams, windowing, state-store]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-08
---

# Потоковая обработка: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

От преобразования записи — к состоянию. Вспомогательные функции `produce` и `read_all` используются во всех примерах на Python.

## Вспомогательные функции

```python
import json
from confluent_kafka import Consumer, Producer, TopicPartition, OFFSET_BEGINNING


def produce(topic, records):
    p = Producer({"bootstrap.servers": "localhost:9092"})
    for key, value, *ts in records:
        p.produce(topic, key=key, value=json.dumps(value), **({"timestamp": ts[0]} if ts else {}))
    p.flush()


def read_all(topic):
    c = Consumer({"bootstrap.servers": "localhost:9092", "group.id": "reader", "enable.auto.commit": False})
    c.assign([TopicPartition(topic, 0, OFFSET_BEGINNING)])
    end = c.get_watermark_offsets(TopicPartition(topic, 0), timeout=10)[1]
    out = []
    while len(out) < end:
        m = c.poll(1.0)
        if m is not None and m.error() is None:
            out.append((m.key().decode() if m.key() else None, json.loads(m.value()), m.timestamp()[1]))
    c.close()
    return out
```

`read_all` читает единственную партицию с начала и до конца: так вывод примеров воспроизводим. Настоящий обработчик подписывается группой и работает бесконечно.

## Обработка без состояния

```python
produce("orders", [("ann", {"total": 40}), ("bob", {"total": 900}), ("ann", {"total": 700})])

# stateless step: filter and enrich every record on its own
out = [(key, {**value, "flag": "big"}) for key, value, _ in read_all("orders") if value["total"] >= 500]
produce("big-orders", out)
for key, value, _ in read_all("big-orders"):
    print(key, value)
```

```text
bob {'total': 900, 'flag': 'big'}
ann {'total': 700, 'flag': 'big'}
```

Каждая запись обрабатывается независимо: можно запустить столько экземпляров, сколько партиций.

## Состояние

```python
def count_orders(records, state):
    for key, _, _ in records:
        state[key] = state.get(key, 0) + 1
    return state


records = read_all("orders")
state = count_orders(records[:2], {})
print("before restart:", state)
state = count_orders(records[2:], {})      # a new process, offsets were committed, memory is empty
print("after restart: ", state)
print("correct:       ", count_orders(records, {}))
```

```text
before restart: {'ann': 1, 'bob': 1}
after restart:  {'ann': 1}
correct:        {'ann': 2, 'bob': 1}
```

После перезапуска счётчик начался с нуля, потому что смещения уже зафиксированы, а состояние жило в памяти. Решения: пересчитывать с начала или сохранять состояние вместе со смещением.

## Kafka Streams

Это Java-библиотека, а не отдельный кластер: приложение само читает и пишет темы. В дистрибутив входит демонстрация WordCount. Во входную тему записаны три строки: `to be or not to be`, `kafka streams keeps state`, `to keep state`.

```console
$ kafka-run-class.sh org.apache.kafka.streams.examples.wordcount.WordCountDemo
```

```console
$ kafka-console-consumer.sh --bootstrap-server localhost:9092 --topic streams-wordcount-output --from-beginning \
    --formatter-property print.key=true \
    --formatter-property value.deserializer=org.apache.kafka.common.serialization.LongDeserializer
to	1
be	1
or	1
not	1
to	2
be	2
kafka	1
streams	1
keeps	1
state	1
to	3
keep	1
state	2
```

Выход — поток изменений таблицы: ключ — слово, значение — текущий счётчик (`to` прошёл путь 1, 2, 3). Из-за кэша и интервала фиксации промежуточные значения могут и схлопываться.

Подвох образа: `apache/kafka` построен на Alpine без `libstdc++`, и локальное хранилище RocksDB падает с `UnsatisfiedLinkError`. Для этого запуска библиотеку пришлось доставить в одноразовый контейнер: `docker exec -u root <broker> apk add --no-cache libstdc++`. В своих образах приложений на Alpine добавляйте её явно или берите образ на glibc.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [03 · Потребители и группы](../../modules/03-consumers-and-groups/overview.ru.md)
- [05 · Семантика доставки](../../modules/05-delivery-semantics/overview.ru.md)
- [04 · Темы и хранение](../../modules/04-topics-and-retention/overview.ru.md)
- модуль 13 дорожной карты (Внутреннее устройство)
- [Конвейер exactly-once](../../recipes/exactly-once-pipeline/overview.ru.md)

## Источники

- [Kafka Streams core concepts](https://kafka.apache.org/43/documentation/streams/core-concepts)
- [Kafka Streams DSL](https://kafka.apache.org/43/documentation/streams/developer-guide/dsl-api.html)
- [Kafka Streams quickstart](https://kafka.apache.org/43/documentation/streams/quickstart)
- [ksqlDB documentation](https://docs.confluent.io/platform/current/ksqldb/overview.html)
