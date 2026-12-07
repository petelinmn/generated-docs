---
title: "Exercises: Transactional outbox"
lang: en
track: kafka
kind: recipe
doc: exercises
slug: outbox
part: 3
tags: [kafka, outbox, dual-write, change-data-capture, idempotency]
versions: "Apache Kafka 4.3.1; Python confluent-kafka 2.16.2; SQLite"
status: draft
updated: 2026-12-07
---

# Exercises: Transactional outbox

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Unsent rows

**Task:** count unsent events.

**Expected result:** `1` (order `o-5`).

<details><summary>Hint</summary>

`WHERE sent = 0`.

</details>

<details><summary>Solution</summary>

```python
print(db.execute("SELECT count(*) FROM outbox WHERE sent = 0").fetchone()[0])
```

```text
1
```

</details>

## 2. Flush the backlog

**Task:** publish the backlog and check the queue is empty.

**Expected result:** `1 0`.

<details><summary>Hint</summary>

`relay_once`.

</details>

<details><summary>Solution</summary>

```python
sent = relay_once()
print(sent, db.execute("SELECT count(*) FROM outbox WHERE sent = 0").fetchone()[0])
```

```text
1 0
```

</details>

## 3. Atomicity

**Task:** check that a failed order appears in neither table.

**Expected result:** `0 0`.

<details><summary>Hint</summary>

`fail=True`.

</details>

<details><summary>Solution</summary>

```python
try:
    place_order("o-9", 1, fail=True)
except RuntimeError:
    pass
print(db.execute("SELECT count(*) FROM orders WHERE id = 'o-9'").fetchone()[0],
      db.execute("SELECT count(*) FROM outbox WHERE key = 'o-9'").fetchone()[0])
```

```text
0 0
```

</details>
