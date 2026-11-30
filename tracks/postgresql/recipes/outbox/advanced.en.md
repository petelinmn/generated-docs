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
status: verified
updated: 2026-11-30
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
