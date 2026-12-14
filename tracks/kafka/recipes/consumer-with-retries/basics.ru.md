---
title: "Потребитель с повторами и dead-letter-темой: базовая теория"
lang: ru
track: kafka
kind: recipe
doc: basics
slug: consumer-with-retries
part: 2
tags: [kafka, retry, dead-letter-queue, error-handling, idempotency]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-08
---

# Потребитель с повторами и dead-letter-темой: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Минимальное решение: различать ошибки, повторять и сохранять неудавшееся. В топике `orders` одна партиция; DLT называется `orders.dlt`.

## Общий код

```python
import json
import time
from confluent_kafka import Consumer, Producer, TopicPartition

BOOTSTRAP = "localhost:9092"
producer = Producer({"bootstrap.servers": BOOTSTRAP, "enable.idempotence": True})


def send(topic, value, key=None, headers=None):
    errors = []
    producer.produce(topic, key=key, value=value, headers=headers, on_delivery=lambda e, m: e and errors.append(e))
    producer.flush(10)
    if errors:
        raise RuntimeError(errors[0])


def make_consumer(group, topic):
    consumer = Consumer({"bootstrap.servers": BOOTSTRAP, "group.id": group, "auto.offset.reset": "earliest",
                         "enable.auto.commit": False})
    consumer.subscribe([topic])
    return consumer


def read(consumer, idle=6.0):
    """Yield messages until nothing arrives for `idle` seconds."""
    deadline = time.monotonic() + idle
    while time.monotonic() < deadline:
        msg = consumer.poll(0.5)
        if msg is not None and msg.error() is None:
            yield msg
            deadline = time.monotonic() + idle


class TransientError(Exception):
    """Worth retrying: a timeout, a 503, a deadlock."""


class PermanentError(Exception):
    """Retrying cannot help: bad data, a broken contract."""
```

## Обработчик и политика повторов

```python
attempts = {}


def handle(value):
    order = json.loads(value)                      # may raise ValueError
    if order["total"] < 0:
        raise PermanentError("negative total")
    attempts[order["id"]] = attempts.get(order["id"], 0) + 1
    if order["id"] == "flaky" and attempts["flaky"] < 3:
        raise TransientError("payment gateway timeout")
    if order["id"] == "down":
        raise TransientError("warehouse unavailable")
    return order["id"]


def process(msg, retries=3):
    for attempt in range(1, retries + 1):
        try:
            handle(msg.value())
            return "ok", attempt
        except (PermanentError, ValueError, KeyError) as e:
            return f"permanent: {type(e).__name__}", attempt
        except TransientError as e:
            time.sleep(0.1 * 2 ** (attempt - 1))   # 0.1, 0.2, 0.4 s
            last = e
    return f"exhausted: {last}", retries
```

Обработчик имитирует: `flaky` проходит с третьей попытки, `down` не проходит никогда.

## Основной цикл

```python
for value in ('{"id": "a1", "total": 10}', '{"id": "flaky", "total": 20}', 'not json',
              '{"id": "a2", "total": -5}', '{"id": "down", "total": 7}', '{"id": "a3", "total": 30}'):
    send("orders", value, key="shop-1")
print("sent")
```

```text
sent
```

```python
consumer = make_consumer("billing", "orders")
for msg in read(consumer):
    outcome, attempt = process(msg)
    if outcome != "ok":
        send("orders.dlt", msg.value(), key=msg.key(), headers={
            "error": outcome, "source-topic": msg.topic(), "source-partition": str(msg.partition()),
            "source-offset": str(msg.offset()), "attempts": str(attempt)})
    consumer.commit(message=msg, asynchronous=False)      # only after the result or the DLT write is safe
    print(msg.offset(), outcome, f"(attempt {attempt})")
consumer.close()
```

```text
0 ok (attempt 1)
1 ok (attempt 3)
2 permanent: JSONDecodeError (attempt 1)
3 permanent: PermanentError (attempt 1)
4 exhausted: warehouse unavailable (attempt 3)
5 ok (attempt 1)
```

Плохие сообщения не остановили партицию: `a3` обработан. Смещение фиксируется только после успешной обработки или подтверждённой записи в DLT; при падении между ними сообщение придёт снова.

## Что в dead-letter-теме

```python
consumer = make_consumer("dlt-viewer", "orders.dlt")
for msg in read(consumer):
    headers = {name: value.decode() for name, value in msg.headers()}
    print(headers["source-offset"], headers["attempts"], headers["error"], "|", msg.value().decode())
consumer.close()
```

```text
2 1 permanent: JSONDecodeError | not json
3 1 permanent: PermanentError | {"id": "a2", "total": -5}
4 3 exhausted: warehouse unavailable | {"id": "down", "total": 7}
```

Исходное значение сохранено без изменений, а причина и координаты — в заголовках. Так сообщение можно отправить обратно как есть.

## Связанные материалы

- [Продвинутая теория](advanced.ru.md)
- [03 · Потребители и группы](../../modules/03-consumers-and-groups/overview.ru.md)
- [05 · Семантика доставки](../../modules/05-delivery-semantics/overview.ru.md)
- [confluent-kafka](../../libraries/confluent-kafka/overview.ru.md)
- [RabbitMQ: очередь задач с повторами](../../../rabbitmq/recipes/task-queue-with-retries/overview.ru.md)
- [System design: ретраи и таймауты](../../../system-design/modules/09-reliability-patterns/overview.ru.md)

## Источники

- [Consumer configuration](https://kafka.apache.org/43/documentation/#consumerconfigs)
- [confluent-kafka Consumer API](https://docs.confluent.io/platform/current/clients/confluent-kafka-python/html/index.html#pythonclient-consumer)
- [Kafka Connect error handling](https://kafka.apache.org/43/documentation/#sinkconnectorconfigs_errors.deadletterqueue.topic.name)
