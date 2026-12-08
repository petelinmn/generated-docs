---
title: "Потребитель с повторами и dead-letter-темой: продвинутая теория"
lang: ru
track: kafka
kind: recipe
doc: advanced
slug: consumer-with-retries
part: 2
tags: [kafka, retry, dead-letter-queue, error-handling, idempotency]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2"
status: draft
updated: 2026-12-08
---

# Потребитель с повторами и dead-letter-темой: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

Опирается на [базовую теорию](basics.ru.md).

## Темы повторов с задержкой

Вместо `sleep` в основном потоке сообщение перекладывают в тему повторов (`orders.retry.5s`, `orders.retry.1m`, …) с временем «не раньше». Потребитель этой темы приостанавливает партиции до срока:

```python
DELAY = 5.0
send("orders.retry.5s", '{"id": "b1", "total": 1}', headers={"not-before": str(time.time() + DELAY)})

consumer = make_consumer("billing-retry", "orders.retry.5s")
paused_until, started = None, time.time()
while True:
    msg = consumer.poll(0.5)                       # keep polling, even while paused
    if paused_until and time.time() >= paused_until:
        consumer.resume(consumer.assignment())
        paused_until = None
    if msg is None or msg.error():
        continue
    not_before = float(dict(msg.headers())["not-before"])
    if time.time() < not_before:
        consumer.pause(consumer.assignment())
        consumer.seek(TopicPartition(msg.topic(), msg.partition(), msg.offset()))   # read it again later
        paused_until = not_before
        print("paused")
        continue
    print("processed", handle(msg.value()), "after the delay:", time.time() - started >= DELAY - 0.5)
    consumer.commit(message=msg, asynchronous=False)
    break
consumer.close()
```

```text
paused
processed b1 after the delay: True
```

`pause` вместе с продолжающимися `poll` сохраняет членство в группе; долгий `sleep` мог бы превысить `max.poll.interval.ms`. В одной теме все задержки одинаковы, поэтому первое в очереди всегда истекает первым.

## Идемпотентный обработчик

```python
import sqlite3

db = sqlite3.connect(":memory:")
db.execute("CREATE TABLE processed (event_id TEXT PRIMARY KEY)")
db.execute("CREATE TABLE balance (amount INTEGER)")
db.execute("INSERT INTO balance VALUES (0)")


def apply(event_id, amount):
    with db:                                     # one transaction: both writes or neither
        inserted = db.execute("INSERT OR IGNORE INTO processed VALUES (?)", (event_id,)).rowcount
        if inserted:
            db.execute("UPDATE balance SET amount = amount + ?", (amount,))
    return bool(inserted)


for event_id, amount in (("e1", 10), ("e2", 5), ("e1", 10)):
    print(event_id, "applied" if apply(event_id, amount) else "duplicate skipped")
print("balance:", db.execute("SELECT amount FROM balance").fetchone()[0])
```

```text
e1 applied
e2 applied
e1 duplicate skipped
balance: 15
```

Отметка об обработке и эффект записываются в одной транзакции базы. Идентификатор события должен задавать отправитель; смещение для этого не годится, потому что у повторно отправленной копии оно другое.

## Возврат из DLT

```python
consumer = make_consumer("dlt-replay", "orders.dlt")
moved, skipped = 0, 0
for msg in read(consumer):
    headers = {name: value.decode() for name, value in msg.headers()}
    if headers["error"].startswith("exhausted"):          # the warehouse is back: replay these only
        send("orders", msg.value(), key=msg.key(), headers={"replayed": "1"})
        moved += 1
    else:
        skipped += 1
    consumer.commit(message=msg, asynchronous=False)
print("replayed:", moved, "left:", skipped)
consumer.close()
```

```text
replayed: 1 left: 2
```

Возвращайте выборочно и после устранения причины. Порядок относительно более новых сообщений уже потерян: обработчик не должен затирать свежее состояние старым событием (сравнивайте версию).

## Связанные материалы

- [Экспертная теория](expert.ru.md)
- [03 · Потребители и группы](../../modules/03-consumers-and-groups/overview.ru.md)
- [05 · Семантика доставки](../../modules/05-delivery-semantics/overview.ru.md)
- [confluent-kafka](../../libraries/confluent-kafka/overview.ru.md)
- [RabbitMQ: очередь задач с повторами](../../../rabbitmq/recipes/task-queue-with-retries/overview.ru.md)
- [System design: ретраи и таймауты](../../../system-design/modules/09-reliability-patterns/overview.ru.md)

## Источники

- [Consumer configuration](https://kafka.apache.org/43/documentation/#consumerconfigs)
- [confluent-kafka Consumer API](https://docs.confluent.io/platform/current/clients/confluent-kafka-python/html/index.html#pythonclient-consumer)
- [Kafka Connect error handling](https://kafka.apache.org/43/documentation/#sinkconnectorconfigs_errors.deadletterqueue.topic.name)
