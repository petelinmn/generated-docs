---
title: "Transactional outbox: the minimal solution"
lang: en
track: postgresql
kind: recipe
doc: basics
slug: outbox
part: 3
tags: [transactional-outbox,messaging,idempotency,skip-locked]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Transactional outbox: the minimal solution

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [transactions](../../modules/06-transactions/basics.en.md), [JSON](../../modules/08-json-and-operators/basics.en.md) · **Time:** ~1 h

An order must be written to the database and an event sent to a broker. The two systems share no transaction: you can write and not send, or send and not write. The outbox stores the event in a table **in the same transaction**, and a separate relay process sends it later.

```sql
CREATE TABLE orders (id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY, total numeric NOT NULL);
CREATE TABLE outbox (
    id           bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    event_id     uuid NOT NULL DEFAULT gen_random_uuid(),
    topic        text NOT NULL,
    payload      jsonb NOT NULL,
    created_at   timestamptz NOT NULL DEFAULT now(),
    published_at timestamptz
);
CREATE INDEX outbox_unpublished ON outbox (id) WHERE published_at IS NULL;

BEGIN;
WITH o AS (INSERT INTO orders (total) VALUES (10) RETURNING id, total)
INSERT INTO outbox (topic, payload)
SELECT 'order.created', jsonb_build_object('order_id', id, 'total', total) FROM o;
COMMIT;

SELECT id, topic, payload, published_at FROM outbox;
```

```text
 id |     topic     |           payload            | published_at
----+---------------+------------------------------+--------------
  1 | order.created | {"total": 10, "order_id": 1} |
```

If the transaction rolls back, there is neither an order nor an event.

## Related materials

- [Messaging and events](../../../system-design/modules/08-messaging-and-events/overview.en.md)

## Sources

- [Transactions](https://www.postgresql.org/docs/17/tutorial-transactions.html)
