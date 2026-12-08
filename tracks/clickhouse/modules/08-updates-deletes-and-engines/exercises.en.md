---
title: "Exercises: changing data and MergeTree engines"
lang: en
track: clickhouse
kind: module
doc: exercises
slug: 08-updates-deletes-and-engines
part: 2
tags: [clickhouse, mutations, lightweight-delete, replacingmergetree, collapsingmergetree, final]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Exercises: changing data and MergeTree engines

🌐 [Русский](exercises.ru.md) · **English**

> Solve it yourself before opening the hints. Solutions are under spoilers.

## 1. 🟢 The latest device state

**Task:** Sensors report their state. Build a table that yields the latest state of every device even when messages arrive out of order.

**Expected result:**

```text
┌─id─┬─temp─┐
│  1 │   22 │
│  2 │    5 │
└────┴──────┘
```

<details><summary>Hint</summary>

`ReplacingMergeTree` with the measurement time as the version.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE sensor (id UInt32, at DateTime('UTC'), temp Int16)
ENGINE = ReplacingMergeTree(at) ORDER BY id;

INSERT INTO sensor VALUES (1, '2026-12-08 10:05:00', 22), (2, '2026-12-08 10:00:00', 5);
INSERT INTO sensor VALUES (1, '2026-12-08 10:00:00', 20);

SELECT id, temp FROM sensor FINAL ORDER BY id;
```

```text
┌─id─┬─temp─┐
│  1 │   22 │
│  2 │    5 │
└────┴──────┘
```

The late measurement with an earlier time did not overwrite the newer one.

</details>

## 2. 🟡 A balance without FINAL

**Task:** Shopping carts change. Compute the total of all carts without `FINAL` so that the result is right before any merge.

**Expected result:**

```text
┌─total─┬─carts─┐
│   130 │     1 │
└───────┴───────┘
```

<details><summary>Hint</summary>

`CollapsingMergeTree`: before the new version insert the old one with sign `-1`.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE cart (id UInt32, total Int64, sign Int8)
ENGINE = CollapsingMergeTree(sign) ORDER BY id;

INSERT INTO cart VALUES (1, 100, 1), (2, 50, 1);
INSERT INTO cart VALUES (1, 100, -1), (1, 130, 1);
INSERT INTO cart VALUES (2, 50, -1);

SELECT sum(total * sign) AS total, sum(sign) AS carts FROM cart;
```

```text
┌─total─┬─carts─┐
│   130 │     1 │
└───────┴───────┘
```

Deleting a cart is a row with sign `-1` only.

</details>

## 3. 🔴 Really delete a user

**Task:** Delete all events of a user so that they disappear from the files too, and verify it.

**Expected result:**

```text
┌─rows─┬─of_user─┐
│  900 │       0 │
└──────┴─────────┘
```

<details><summary>Hint</summary>

`ALTER TABLE … DELETE` with `mutations_sync`, then check with `apply_deleted_mask = 0`.

</details>

<details><summary>Solution</summary>

```sql
CREATE TABLE audit (user_id UInt32, n UInt32) ENGINE = MergeTree ORDER BY (user_id, n);
INSERT INTO audit SELECT number % 10, number FROM numbers(1000);

ALTER TABLE audit DELETE WHERE user_id = 3 SETTINGS mutations_sync = 2;

SELECT count() AS rows, countIf(user_id = 3) AS of_user
FROM audit
SETTINGS apply_deleted_mask = 0;
```

```text
┌─rows─┬─of_user─┐
│  900 │       0 │
└──────┴─────────┘
```

The old inactive parts are removed from disk a bit later; the data also remains in backups and view targets.

</details>
