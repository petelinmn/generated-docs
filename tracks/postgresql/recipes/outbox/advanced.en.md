---
title: "Transactional outbox: production"
lang: en
track: postgresql
kind: recipe
doc: advanced
slug: outbox
part: 3
tags: [transactional-outbox,messaging,idempotency,skip-locked]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-12-25
---

# Transactional outbox: production

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

The tables are from [the minimal solution](basics.en.md).

## The relay

Several relay instances drain the queue without overlap using `FOR UPDATE SKIP LOCKED`:

```sql
BEGIN;
SELECT id, topic FROM outbox
WHERE published_at IS NULL
ORDER BY id
LIMIT 10
FOR UPDATE SKIP LOCKED;
-- publish to the broker here, then mark what was sent
UPDATE outbox SET published_at = now() WHERE id = 1;
COMMIT;
```

## At-least-once delivery

If the relay sends a message and dies before `COMMIT`, it sends it again after restart. So the guarantee is **at-least-once**, and the consumer must be idempotent:

```sql
CREATE TABLE processed (event_id uuid PRIMARY KEY);
INSERT INTO processed SELECT event_id FROM outbox WHERE id = 1 ON CONFLICT DO NOTHING;
INSERT INTO processed SELECT event_id FROM outbox WHERE id = 1 ON CONFLICT DO NOTHING;
```

```text
INSERT 0 1
INSERT 0 0
```

`INSERT 0 0` means the event was already handled, so skip the action. This insert and the processing effect must be in one consumer transaction.

## Retries and poison messages

A message that the broker always rejects must not spin at the head of the queue forever. The row gets an attempt counter, the time of the next attempt and a mark of final failure:

```sql
CREATE TABLE outbox (
    id bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    topic text NOT NULL,
    attempts int NOT NULL DEFAULT 0,
    next_attempt_at timestamptz NOT NULL DEFAULT now(),
    published_at timestamptz,
    failed_at timestamptz
);

-- after a failed publish
UPDATE outbox SET
    attempts = attempts + 1,
    next_attempt_at = now() + make_interval(secs => least(300, power(2, attempts))),
    failed_at = CASE WHEN attempts + 1 >= 3 THEN now() END
WHERE id = 1;
```

Three failures in a row give delays of 1, 2 and 4 seconds, after the third one the row gets `failed_at`. The relay selects `WHERE published_at IS NULL AND failed_at IS NULL AND next_attempt_at <= now()`. Rows with `failed_at` need an alert and a human. Skipping such a message breaks the order within an object: if the order matters, all events of that object are stopped.

## Best practices

- Monitor the age of the oldest unsent event.
- Delete or archive sent rows; at high volume use [partitioning](../../modules/10-partitioning/overview.en.md).
- Keep batches small and the send timeout short: rows stay locked all that time.
- Put a format version in the event.

## Common mistakes

- ❌ Publishing inside the business transaction → ✅ that is the same dual-write problem.
- ❌ Expecting exactly-once → ✅ an idempotent consumer.

## Sources

- [SELECT: locking clause](https://www.postgresql.org/docs/17/sql-select.html)
- [INSERT: ON CONFLICT](https://www.postgresql.org/docs/17/sql-insert.html)
