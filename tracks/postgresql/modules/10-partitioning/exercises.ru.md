---
title: "Упражнения: секционирование"
lang: ru
track: postgresql
kind: module
doc: exercises
slug: 10-partitioning
part: 3
tags: [partitioning, partition-pruning, retention, ddl]
versions: "PostgreSQL 17+"
status: verified
updated: 2026-11-30
---

# Упражнения: секционирование

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Работай в пустой базе; решения выполняются по порядку.

## 1. 🟢 Измерения по месяцам

**Задача:** создайте таблицу `readings(sensor_id int, at date, value numeric)`, секционированную по месяцам, с секциями за январь и февраль 2026 и первичным ключом. Вставьте по строке в каждую и выведите, где они лежат.

<details><summary>Подсказка</summary>

Первичный ключ должен содержать `at`. Верхняя граница января — `2026-02-01`.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE readings (
    sensor_id int NOT NULL, at date NOT NULL, value numeric NOT NULL,
    PRIMARY KEY (sensor_id, at)
) PARTITION BY RANGE (at);
CREATE TABLE readings_2026_01 PARTITION OF readings FOR VALUES FROM ('2026-01-01') TO ('2026-02-01');
CREATE TABLE readings_2026_02 PARTITION OF readings FOR VALUES FROM ('2026-02-01') TO ('2026-03-01');
INSERT INTO readings VALUES (1, '2026-01-31', 10), (1, '2026-02-01', 11);
SELECT tableoid::regclass AS partition, at FROM readings ORDER BY at;
```

31 января остаётся в январской секции, 1 февраля уходит в февральскую.

</details>

## 2. 🟢 Докажите отсечение

**Задача:** напишите запрос за февраль так, чтобы в плане осталась одна секция.

<details><summary>Подсказка</summary>

Диапазон по `at`, а не функция от него.

</details>

<details><summary>Решение</summary>

```sql
EXPLAIN (COSTS OFF)
SELECT * FROM readings WHERE at >= '2026-02-01' AND at < '2026-03-01';
```

В плане только `readings_2026_02`.

</details>

## 3. 🟡 Спасти строки из DEFAULT

**Задача:** добавьте секцию `DEFAULT`, вставьте строку за март, затем создайте мартовскую секцию и перенесите строку без потерь.

<details><summary>Подсказка</summary>

Отдельная таблица, `DELETE ... RETURNING` и `ATTACH` в одной транзакции.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE readings_default PARTITION OF readings DEFAULT;
INSERT INTO readings VALUES (1, '2026-03-10', 12);

BEGIN;
CREATE TABLE readings_2026_03 (LIKE readings INCLUDING DEFAULTS INCLUDING CONSTRAINTS);
WITH moved AS (
    DELETE FROM readings_default WHERE at >= '2026-03-01' AND at < '2026-04-01' RETURNING *
)
INSERT INTO readings_2026_03 SELECT * FROM moved;
ALTER TABLE readings ATTACH PARTITION readings_2026_03 FOR VALUES FROM ('2026-03-01') TO ('2026-04-01');
COMMIT;

SELECT tableoid::regclass AS partition, at FROM readings ORDER BY at;
```

Пока строка в `DEFAULT`, присоединить мартовскую секцию нельзя, поэтому перенос и `ATTACH` идут вместе.

</details>

## 4. 🟡 Индекс без блокировки записи

**Задача:** постройте индекс по `value` на всей таблице, не блокируя запись надолго, и проверьте, что он действителен.

<details><summary>Подсказка</summary>

`ON ONLY`, затем по индексу на каждую из четырёх секций.

</details>

<details><summary>Решение</summary>

```sql
CREATE INDEX readings_value ON ONLY readings (value);
CREATE INDEX CONCURRENTLY r01_value ON readings_2026_01 (value);
CREATE INDEX CONCURRENTLY r02_value ON readings_2026_02 (value);
CREATE INDEX CONCURRENTLY r03_value ON readings_2026_03 (value);
CREATE INDEX CONCURRENTLY rdef_value ON readings_default (value);
ALTER INDEX readings_value ATTACH PARTITION r01_value;
ALTER INDEX readings_value ATTACH PARTITION r02_value;
ALTER INDEX readings_value ATTACH PARTITION r03_value;
ALTER INDEX readings_value ATTACH PARTITION rdef_value;
SELECT indisvalid FROM pg_index WHERE indexrelid = 'readings_value'::regclass;
```

Результат `t`: присоединены индексы всех секций.

</details>

## 5. 🔴 Архивировать месяц

**Задача:** уберите январь из таблицы с минимальной блокировкой, сохранив данные в отдельной таблице. Учтите, что есть `DEFAULT`.

<details><summary>Подсказка</summary>

`CONCURRENTLY` при `DEFAULT` запрещён. Что можно сделать с пустой `DEFAULT`?

</details>

<details><summary>Решение</summary>

```sql
SELECT count(*) FROM readings_default;             -- must be 0 before dropping it
DROP TABLE readings_default;                       -- brief ACCESS EXCLUSIVE lock
ALTER TABLE readings DETACH PARTITION readings_2026_01 CONCURRENTLY;
ALTER TABLE readings_2026_01 RENAME TO readings_archive_2026_01;
SELECT count(*) FROM readings_archive_2026_01;
```

Удаление пустой `DEFAULT` стоит короткой блокировки, зато дальше отсоединение идёт без остановки запросов. Альтернатива — обычный `DETACH` в окно обслуживания.

</details>
