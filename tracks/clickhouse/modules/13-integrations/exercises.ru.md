---
title: "Упражнения: интеграции"
lang: ru
track: clickhouse
kind: module
doc: exercises
slug: 13-integrations
part: 3
tags: [clickhouse, kafka, postgresql, s3, table-functions, named-collections, ingestion]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14; Kafka 4.3.1; PostgreSQL 17"
status: draft
updated: 2026-12-08
---

# Упражнения: интеграции

🌐 **Русский** · [English](exercises.en.md)

> Решай сам, прежде чем открывать подсказки. Решения — под спойлерами.

## 1. 🟢 Заказы и клиенты из PostgreSQL

**Задача:** Посчитай сумму заказов по каждому клиенту (имя из PostgreSQL) и выведи по убыванию.

**Ожидаемый результат:**

```text
┌─name─┬─total─┐
│ Ann  │    40 │
│ Bob  │    20 │
│ Eve  │     5 │
└──────┴───────┘
```

<details><summary>Подсказка</summary>

`INNER JOIN postgresql(…)`.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE orders (customer_id Int32, amount UInt32) ENGINE = MergeTree ORDER BY customer_id;
INSERT INTO orders VALUES (1, 10), (2, 20), (1, 30), (3, 5);

SELECT c.name, sum(o.amount) AS total
FROM orders AS o
INNER JOIN postgresql('learn-postgres:5432', 'learn', 'ch_customers', 'postgres', 'learn') AS c ON c.id = o.customer_id
GROUP BY c.name
ORDER BY total DESC;
```

```text
┌─name─┬─total─┐
│ Ann  │    40 │
│ Bob  │    20 │
│ Eve  │     5 │
└──────┴───────┘
```

Для частых отчётов клиента лучше брать из словаря, а не читать PostgreSQL каждый раз.

</details>

## 2. 🟡 Выгрузка по месяцам

**Задача:** Выгрузи данные двух месяцев в два Parquet-файла и посчитай строки по файлам одним запросом.

**Ожидаемый результат:**

```text
┌─_file───────┬─rows─┬──────first─┬───────last─┐
│ m10.parquet │   31 │ 2026-10-01 │ 2026-10-31 │
│ m11.parquet │   30 │ 2026-11-01 │ 2026-11-30 │
└─────────────┴──────┴────────────┴────────────┘
```

<details><summary>Подсказка</summary>

Маска `{10,11}` или `*` и колонка `_file`.

</details>

<details><summary>Решение</summary>

```sql
INSERT INTO FUNCTION s3('http://learn-s3:8333/lab/exercise/m10.parquet', 'learn', 'learn-secret')
SELECT toDate('2026-10-01') + number AS day FROM numbers(31)
SETTINGS s3_truncate_on_insert = 1;

INSERT INTO FUNCTION s3('http://learn-s3:8333/lab/exercise/m11.parquet', 'learn', 'learn-secret')
SELECT toDate('2026-11-01') + number AS day FROM numbers(30)
SETTINGS s3_truncate_on_insert = 1;

SELECT _file, count() AS rows, min(day) AS first, max(day) AS last
FROM s3('http://learn-s3:8333/lab/exercise/m{10,11}.parquet', 'learn', 'learn-secret')
GROUP BY _file
ORDER BY _file;
```

```text
┌─_file───────┬─rows─┬──────first─┬───────last─┐
│ m10.parquet │   31 │ 2026-10-01 │ 2026-10-31 │
│ m11.parquet │   30 │ 2026-11-01 │ 2026-11-30 │
└─────────────┴──────┴────────────┴────────────┘
```

Parquet хранит типы, поэтому `day` читается обратно как дата без описания структуры.

</details>

## 3. 🔴 Поток с таблицей ошибок

**Задача:** Построй конвейер, в котором правильные события попадают в одну таблицу, а неразобранные считаются в другой. Отправь два правильных сообщения и одно плохое.

**Ожидаемый результат:**

```text
┌─good─┬─dead─┐
│    2 │    1 │
└──────┴──────┘
```

<details><summary>Подсказка</summary>

`kafka_handle_error_mode = 'stream'` и таблица-производитель в формате `RawBLOB`.

</details>

<details><summary>Решение</summary>

```sql
CREATE TABLE raw_out (line String)
ENGINE = Kafka
SETTINGS kafka_broker_list = 'learn-kafka:19092', kafka_topic_list = 'ch_exercise',
         kafka_group_name = 'ch_producer_only', kafka_format = 'RawBLOB';

INSERT INTO raw_out VALUES ('{"id": 1}');
INSERT INTO raw_out VALUES ('{"id": "x"}');
INSERT INTO raw_out VALUES ('{"id": 2}');

CREATE TABLE queue (id UInt32)
ENGINE = Kafka
SETTINGS kafka_broker_list = 'learn-kafka:19092',
         kafka_topic_list = 'ch_exercise',
         kafka_group_name = 'ch_exercise_{uuid}',
         kafka_format = 'JSONEachRow',
         kafka_flush_interval_ms = 500,
         kafka_handle_error_mode = 'stream';
CREATE TABLE good (id UInt32) ENGINE = MergeTree ORDER BY id;
CREATE TABLE dead (raw String) ENGINE = MergeTree ORDER BY raw;
CREATE MATERIALIZED VIEW good_mv TO good AS SELECT id FROM queue WHERE _error = '';
CREATE MATERIALIZED VIEW dead_mv TO dead AS SELECT _raw_message AS raw FROM queue WHERE _error != '';

-- give the background consumer a few seconds
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;

SELECT (SELECT count() FROM good) AS good, (SELECT count() FROM dead) AS dead;
```

```text
┌─good─┬─dead─┐
│    2 │    1 │
└──────┴──────┘
```

Сохранённый `_raw_message` позволяет разобрать причину и переотправить сообщение.

</details>
