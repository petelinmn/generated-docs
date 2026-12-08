---
title: "Transactional outbox: advanced"
lang: en
track: kafka
kind: recipe
doc: advanced
slug: outbox
part: 3
tags: [kafka, outbox, dual-write, change-data-capture, idempotency]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2; SQLite"
status: draft
updated: 2026-12-08
---

# Transactional outbox: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Builds on the [basics](basics.en.md). Duplicates, the consumer, ordering and cleanup.

## A relay crash

```python
place_order("o-4", 40)
try:
    relay_once(crash_before_mark=True)
except RuntimeError as e:
    print(e)
print("retry published:", relay_once())

events = read()
print("messages:", len(events), "distinct event ids:", len({event_id for event_id, _ in events}))
```

```text
relay crashed after publishing
retry published: 1
messages: 4 distinct event ids: 3
```

The relay died between publishing and marking: after the retry there are more messages than distinct events. The idempotent producer does not help here — it is a new send from a new call.

## An idempotent consumer

```python
warehouse = sqlite3.connect(":memory:")
warehouse.executescript("""
CREATE TABLE processed (event_id TEXT PRIMARY KEY);
CREATE TABLE shipments (order_id TEXT);
""")


def handle(event_id, payload):
    with warehouse:
        if warehouse.execute("INSERT OR IGNORE INTO processed VALUES (?)", (event_id,)).rowcount:
            warehouse.execute("INSERT INTO shipments VALUES (?)", (json.loads(payload)["order"],))


for event_id, payload in read():
    handle(event_id, payload)
print([r[0] for r in warehouse.execute("SELECT order_id FROM shipments")])
```

```text
['o-1', 'o-2', 'o-4']
```

Each order is shipped once although one message arrived twice.

## Ordering

- Send in `seq` order and use the entity id as the key: events of one order go to one partition.
- After a failed delivery do not mark or skip rows in a way that lets later events of the same key go first.
- `seq` is assigned at insert, not at commit: in a server database a transaction with a lower number may commit later. Select by the "not sent" flag, not by "greater than the last number".

## Cleanup

```python
with db:
    removed = db.execute("DELETE FROM outbox WHERE sent = 1").rowcount
print("removed:", removed, "left:", db.execute("SELECT count(*) FROM outbox").fetchone()[0])
place_order("o-5", 5)
print("next seq:", db.execute("SELECT seq FROM outbox").fetchone()[0])
```

```text
removed: 3 left: 0
next seq: 4
```

Delete sent rows (immediately or on a schedule), or the table keeps growing. `AUTOINCREMENT` does not reuse numbers after deletion.

## Related materials

- [Expert theory](expert.en.md)
- [05 · Delivery semantics](../../modules/05-delivery-semantics/overview.en.md)
- [08 · Kafka Connect](../../modules/08-kafka-connect/overview.en.md)
- [Exactly-once pipeline](../../recipes/exactly-once-pipeline/overview.en.md)
- [RabbitMQ: outbox](../../../rabbitmq/recipes/outbox/overview.en.md)
- [System design: distributed transactions](../../../system-design/modules/10-distributed-transactions/overview.en.md)

## Sources

- [Debezium outbox event router](https://debezium.io/documentation/reference/stable/transformations/outbox-event-router.html)
- [PostgreSQL SELECT: the locking clause](https://www.postgresql.org/docs/current/sql-select.html#SQL-FOR-UPDATE-SHARE)
- [Message delivery semantics](https://kafka.apache.org/43/documentation/#semantics)
