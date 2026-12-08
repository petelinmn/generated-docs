---
title: "Transactional outbox: basics"
lang: en
track: kafka
kind: recipe
doc: basics
slug: outbox
part: 3
tags: [kafka, outbox, dual-write, change-data-capture, idempotency]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2; SQLite"
status: draft
updated: 2026-12-08
---

# Transactional outbox: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The problem and a minimal solution. The database is SQLite so the example runs without a server.

## The dual write

```python
import sqlite3
from confluent_kafka import Producer

db = sqlite3.connect(":memory:")
db.execute("CREATE TABLE orders (id TEXT PRIMARY KEY)")
producer = Producer({"bootstrap.servers": "localhost:9092"})
delivered = []
try:
    with db:
        db.execute("INSERT INTO orders VALUES ('o-0')")
        producer.produce("naive", value="o-0 created", on_delivery=lambda err, msg: delivered.append(msg.value()))
        producer.flush()                        # the event is already published
        raise RuntimeError("database commit failed")
except RuntimeError as e:
    print(e)

print("rows in the database:", db.execute("SELECT count(*) FROM orders").fetchone()[0])
print("events published:    ", len(delivered))
```

```text
database commit failed
rows in the database: 0
events published:     1
```

An event about an order that does not exist. Reversing the order does not help: sending after the commit, the process may die and the event is lost.

## The outbox table

```python
import json
import sqlite3
import uuid
from confluent_kafka import Consumer, Producer, TopicPartition

BOOTSTRAP = "localhost:9092"

db = sqlite3.connect("shop.db")
db.executescript("""
CREATE TABLE IF NOT EXISTS orders (id TEXT PRIMARY KEY, total INTEGER NOT NULL);
CREATE TABLE IF NOT EXISTS outbox (
    seq        INTEGER PRIMARY KEY AUTOINCREMENT,
    event_id   TEXT NOT NULL UNIQUE,
    topic      TEXT NOT NULL,
    key        TEXT NOT NULL,
    payload    TEXT NOT NULL,
    sent       INTEGER NOT NULL DEFAULT 0
);
""")


def place_order(order_id, total, fail=False):
    with db:                                   # one database transaction
        db.execute("INSERT INTO orders VALUES (?, ?)", (order_id, total))
        db.execute("INSERT INTO outbox (event_id, topic, key, payload) VALUES (?, ?, ?, ?)",
                   (str(uuid.uuid4()), "orders", order_id, json.dumps({"order": order_id, "total": total})))
        if fail:
            raise RuntimeError("business rule failed")
```

```python
place_order("o-1", 100)
place_order("o-2", 250)
try:
    place_order("o-3", 999, fail=True)
except RuntimeError as e:
    print(e)

print("orders:", [r[0] for r in db.execute("SELECT id FROM orders ORDER BY id")])
print("outbox:", [r[0] for r in db.execute("SELECT key FROM outbox ORDER BY seq")])
```

```text
business rule failed
orders: ['o-1', 'o-2']
outbox: ['o-1', 'o-2']
```

The failed order `o-3` left neither a row nor an event.

## The relay

```python
producer = Producer({"bootstrap.servers": BOOTSTRAP, "enable.idempotence": True, "partitioner": "murmur2_random"})


def relay_once(batch=100, crash_before_mark=False):
    rows = db.execute("SELECT seq, event_id, topic, key, payload FROM outbox WHERE sent = 0 ORDER BY seq LIMIT ?",
                      (batch,)).fetchall()
    delivered = []
    for seq, event_id, topic, key, payload in rows:
        producer.produce(topic, key=key, value=payload, headers={"event-id": event_id},
                         on_delivery=lambda err, msg, seq=seq: err is None and delivered.append(seq))
    producer.flush(10)
    if crash_before_mark:
        raise RuntimeError("relay crashed after publishing")
    with db:
        db.executemany("UPDATE outbox SET sent = 1 WHERE seq = ?", [(s,) for s in delivered])
    return len(delivered)


def read(topic="orders"):
    consumer = Consumer({"bootstrap.servers": BOOTSTRAP, "group.id": "reader"})
    consumer.assign([TopicPartition(topic, 0, 0)])
    out = []
    while True:
        msg = consumer.poll(3.0)
        if msg is None:
            break
        out.append((dict(msg.headers())["event-id"].decode(), msg.value().decode()))
    consumer.close()
    return out
```

```python
print("published:", relay_once())
print("again:    ", relay_once())
for _, value in read():
    print(value)
```

```text
published: 2
again:     0
{"order": "o-1", "total": 100}
{"order": "o-2", "total": 250}
```

A row is marked sent only after delivery is confirmed.

## Related materials

- [Advanced theory](advanced.en.md)
- [05 · Delivery semantics](../../modules/05-delivery-semantics/overview.en.md)
- [08 · Kafka Connect](../../modules/08-kafka-connect/overview.en.md)
- [Exactly-once pipeline](../../recipes/exactly-once-pipeline/overview.en.md)
- [RabbitMQ: outbox](../../../rabbitmq/recipes/outbox/overview.en.md)
- [System design: distributed transactions](../../../system-design/modules/10-distributed-transactions/overview.en.md)

## Sources

- [Debezium outbox event router](https://debezium.io/documentation/reference/stable/transformations/outbox-event-router.html)
- [PostgreSQL SELECT: the locking clause](https://www.postgresql.org/docs/current/sql-select.html#SQL-FOR-UPDATE-SHARE)
- [Message delivery semantics](https://kafka.apache.org/43/documentation/#semantics)
