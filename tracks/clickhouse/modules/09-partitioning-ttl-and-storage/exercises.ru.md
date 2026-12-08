---
title: "Упражнения: партиции, TTL и хранение"
lang: ru
track: clickhouse
kind: module
doc: exercises
slug: 09-partitioning-ttl-and-storage
part: 2
tags: [clickhouse, partitioning, ttl, storage-tiers, object-storage, data-retention]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Упражнения: партиции, TTL и хранение

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Список партиций

**Задача:** Создай таблицу с данными за три месяца и выведи по каждой партиции число строк и крайние даты. Затем удали самую старую.

**Ожидаемый результат:**

```text
┌─p──────┬─rows─┬──────first─┬───────last─┐
│ 202601 │   31 │ 2026-01-01 │ 2026-01-31 │
│ 202602 │   28 │ 2026-02-01 │ 2026-02-28 │
│ 202603 │   31 │ 2026-03-01 │ 2026-03-31 │
└────────┴──────┴────────────┴────────────┘
┌──────first─┐
│ 2026-02-01 │
└────────────┘
```

<details><summary>Подсказка</summary>

`_partition_id` — виртуальная колонка, доступная в запросе.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE inv (d Date) ENGINE = MergeTree PARTITION BY toYYYYMM(d) ORDER BY d;
INSERT INTO inv SELECT toDate('2026-01-01') + number FROM numbers(90);

SELECT _partition_id AS p, count() AS rows, min(d) AS first, max(d) AS last
FROM inv GROUP BY p ORDER BY p;

ALTER TABLE inv DROP PARTITION 202601;
SELECT min(d) AS first FROM inv;
```

```text
┌─p──────┬─rows─┬──────first─┬───────last─┐
│ 202601 │   31 │ 2026-01-01 │ 2026-01-31 │
│ 202602 │   28 │ 2026-02-01 │ 2026-02-28 │
│ 202603 │   31 │ 2026-03-01 │ 2026-03-31 │
└────────┴──────┴────────────┴────────────┘
┌──────first─┐
│ 2026-02-01 │
└────────────┘
```

Те же сведения по частям, без чтения данных, есть в `system.parts` (`min_date`, `max_date`).

</details>

## 2. 🟡 Обезличивание

**Задача:** Email пользователя должен исчезать через 30 дней, а факт регистрации — храниться.

**Ожидаемый результат:**

```text
┌─plan─┬─email─────────┐
│ free │               │
│ pro  │ b@example.com │
└──────┴───────────────┘
```

<details><summary>Подсказка</summary>

TTL колонки.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE signups (ts DateTime('UTC'), email String TTL ts + INTERVAL 30 DAY, plan String)
ENGINE = MergeTree ORDER BY ts;

INSERT INTO signups VALUES ('2020-01-01 00:00:00', 'a@example.com', 'free');
INSERT INTO signups VALUES ('2100-01-01 00:00:00', 'b@example.com', 'pro');
OPTIMIZE TABLE signups FINAL;

SELECT plan, email FROM signups ORDER BY ts;
```

```text
┌─plan─┬─email─────────┐
│ free │               │
│ pro  │ b@example.com │
└──────┴───────────────┘
```

Для юридических сроков не полагайся только на фоновые слияния: проверяй результат и выполняй `MATERIALIZE TTL`.

</details>

## 3. 🔴 Добавить TTL к существующей таблице

**Задача:** В таблице уже есть старые данные. Добавь хранение один год так, чтобы старое удалилось сразу, и проверь.

**Ожидаемый результат:**

```text
┌──────────d─┐
│ 2100-01-01 │
└────────────┘
```

<details><summary>Подсказка</summary>

`MODIFY TTL` с `mutations_sync = 2`.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE old_data (d Date) ENGINE = MergeTree ORDER BY d;
INSERT INTO old_data VALUES ('2000-01-01'), ('2100-01-01');

ALTER TABLE old_data MODIFY TTL d + INTERVAL 1 YEAR SETTINGS mutations_sync = 2;

SELECT * FROM old_data;
```

```text
┌──────────d─┐
│ 2100-01-01 │
└────────────┘
```

`materialize_ttl_after_modify = 1` запускает мутацию по имеющимся частям: на большой таблице планируй её заранее.

</details>
