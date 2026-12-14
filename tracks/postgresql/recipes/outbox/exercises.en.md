---
title: "Exercises: outbox"
lang: en
track: postgresql
kind: recipe
doc: exercises
slug: outbox
part: 3
tags: [transactional-outbox,messaging,idempotency,skip-locked]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Exercises: outbox

🌐 [Русский](exercises.ru.md) · **English**

> In an empty database create the tables of [the minimal solution](basics.en.md) and insert an order.

## 1. 🟢 Queue age

**Task:** the number of unsent events and the age of the oldest.

<details><summary>Hint</summary>

`count(*)`, `min(created_at)`.

</details>

<details><summary>Solution</summary>

```sql
SELECT count(*) AS pending, now() - min(created_at) AS oldest_age
FROM outbox WHERE published_at IS NULL;
```

This is the main metric to alert on.

</details>

## 2. 🟡 Claim and mark in one statement

**Task:** mark up to 10 events as sent and return their data.

<details><summary>Hint</summary>

`UPDATE ... WHERE id IN (SELECT ... FOR UPDATE SKIP LOCKED) RETURNING`.

</details>

<details><summary>Solution</summary>

```sql
BEGIN;
UPDATE outbox SET published_at = now()
WHERE id IN (SELECT id FROM outbox WHERE published_at IS NULL
             ORDER BY id LIMIT 10 FOR UPDATE SKIP LOCKED)
RETURNING id, topic, payload;
-- publish, then COMMIT; on failure ROLLBACK keeps the rows pending
COMMIT;
```

`RETURNING` guarantees no row order: sort in the application.

</details>

## 3. 🔴 Clean up sent rows

**Task:** delete sent rows older than seven days in batches of 1000.

<details><summary>Hint</summary>

`DELETE` with a subquery and `LIMIT`.

</details>

<details><summary>Solution</summary>

```sql
DELETE FROM outbox WHERE id IN (
    SELECT id FROM outbox
    WHERE published_at < now() - interval '7 days'
    ORDER BY id LIMIT 1000
);
```

Repeat until `DELETE 0` comes back; for large volumes, date partitions work better.

</details>
