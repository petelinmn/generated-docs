---
title: "Упражнения: Transactional outbox"
lang: ru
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

# Упражнения: Transactional outbox

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Неотправленные

**Задача:** посчитайте неотправленные события.

**Ожидаемый результат:** `1` (заказ `o-5`).

<details><summary>Подсказка</summary>

`WHERE sent = 0`.

</details>

<details><summary>Решение</summary>

```python
print(db.execute("SELECT count(*) FROM outbox WHERE sent = 0").fetchone()[0])
```

```text
1
```

</details>

## 2. Дослать

**Задача:** отправьте накопившееся и убедитесь, что очередь пуста.

**Ожидаемый результат:** `1 0`.

<details><summary>Подсказка</summary>

`relay_once`.

</details>

<details><summary>Решение</summary>

```python
sent = relay_once()
print(sent, db.execute("SELECT count(*) FROM outbox WHERE sent = 0").fetchone()[0])
```

```text
1 0
```

</details>

## 3. Атомарность

**Задача:** убедитесь, что неудачный заказ не появился ни в одной таблице.

**Ожидаемый результат:** `0 0`.

<details><summary>Подсказка</summary>

`fail=True`.

</details>

<details><summary>Решение</summary>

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
