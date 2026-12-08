---
title: "Интеграции: базовая теория"
lang: ru
track: clickhouse
kind: module
doc: basics
slug: 13-integrations
part: 3
tags: [clickhouse, kafka, postgresql, s3, table-functions, named-collections, ingestion]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14; Kafka 4.3.1; PostgreSQL 17"
status: draft
updated: 2026-12-08
---

# Интеграции: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [материализованные представления](../06-materialized-views-and-projections/basics.ru.md) · **Время:** ~1 ч

## Стенд и данные

Примеры рассчитаны на стенд лаборатории: `python labs/lab.py up clickhouse 13` поднимает ClickHouse, PostgreSQL, Kafka и S3-совместимое хранилище в одной сети Docker, поэтому в запросах стоят имена `learn-postgres`, `learn-kafka` и `learn-s3`. Ключи и пароли учебные.

Таблицы в PostgreSQL для примеров (лаборатория создаёт их сама):

```bash
docker exec -i learn-postgres psql -U postgres -d learn <<'SQL'
DROP TABLE IF EXISTS ch_customers, ch_city_totals;
CREATE TABLE ch_customers (id int PRIMARY KEY, name text NOT NULL, city text);
INSERT INTO ch_customers VALUES (1, 'Ann', 'Oslo'), (2, 'Bob', 'Rome'), (3, 'Eve', NULL);
CREATE TABLE ch_city_totals (city text PRIMARY KEY, total numeric(12, 2) NOT NULL);
SQL
```

## Табличные функции

**Табличная функция** ставится в `FROM` вместо таблицы. Простейшая — `file()`: она читает и пишет файлы в каталоге `user_files` сервера. `DESCRIBE` показывает структуру, выведенную из файла.

```sql
INSERT INTO FUNCTION file('ch13/orders.csv', 'CSVWithNames')
SELECT number AS id, number % 3 + 1 AS customer_id, (number + 1) * 10 AS amount
FROM numbers(6)
SETTINGS engine_file_truncate_on_insert = 1;

DESCRIBE file('ch13/orders.csv');
```

```text
┌─name────────┬─type────────────┬─default_type─┬─default_expression─┬─comment─┬─codec_expression─┬─ttl_expression─┐
│ id          │ Nullable(Int64) │              │                    │         │                  │                │
│ customer_id │ Nullable(Int64) │              │                    │         │                  │                │
│ amount      │ Nullable(Int64) │              │                    │         │                  │                │
└─────────────┴─────────────────┴──────────────┴────────────────────┴─────────┴──────────────────┴────────────────┘
```

Так же устроены `url()`, `s3()`, `postgresql()`, `mysql()`, `remote()` и другие.

## Файлы в S3

`s3(url, ключ, секрет, формат)` читает объекты из S3-совместимого хранилища. Запись делает один объект на вставку; маска `*` читает сразу несколько, а виртуальная колонка `_file` говорит, откуда пришла строка. Настройка `s3_truncate_on_insert` разрешает перезаписать объект, чтобы пример можно было запускать повторно.

```sql
INSERT INTO FUNCTION s3('http://learn-s3:8333/lab/basics/2026-10.parquet', 'learn', 'learn-secret')
SELECT number AS id, 'oct' AS month FROM numbers(3)
SETTINGS s3_truncate_on_insert = 1;

INSERT INTO FUNCTION s3('http://learn-s3:8333/lab/basics/2026-11.parquet', 'learn', 'learn-secret')
SELECT number AS id, 'nov' AS month FROM numbers(2)
SETTINGS s3_truncate_on_insert = 1;

SELECT _file, month, count() AS rows
FROM s3('http://learn-s3:8333/lab/basics/*.parquet', 'learn', 'learn-secret')
GROUP BY _file, month
ORDER BY _file;
```

```text
┌─_file───────────┬─month─┬─rows─┐
│ 2026-10.parquet │ oct   │    3 │
│ 2026-11.parquet │ nov   │    2 │
└─────────────────┴───────┴──────┘
```

Явные ключи здесь обязательны: по умолчанию запросы пользователей не могут пользоваться учётными данными самого сервера. Для открытого бакета вместо ключей пишут `NOSIGN`.

## Чтение и запись PostgreSQL

`postgresql('host:port', база, таблица, пользователь, пароль)` позволяет соединить внешнюю таблицу с локальной и записать результат обратно.

```sql
CREATE TABLE orders (id UInt32, customer_id Int32, amount Decimal(12, 2))
ENGINE = MergeTree ORDER BY id;

INSERT INTO orders VALUES (1, 1, 10), (2, 2, 20), (3, 1, 30), (4, 3, 5);

INSERT INTO FUNCTION postgresql('learn-postgres:5432', 'learn', 'ch_city_totals', 'postgres', 'learn')
SELECT ifNull(c.city, 'unknown') AS city, sum(o.amount) AS total
FROM orders AS o
INNER JOIN postgresql('learn-postgres:5432', 'learn', 'ch_customers', 'postgres', 'learn') AS c ON c.id = o.customer_id
GROUP BY city;

SELECT * FROM postgresql('learn-postgres:5432', 'learn', 'ch_city_totals', 'postgres', 'learn')
ORDER BY city;
```

```text
┌─city────┬─total─┐
│ Oslo    │    40 │
│ Rome    │    20 │
│ unknown │     5 │
└─────────┴───────┘
```

Колонка `city`, допускающая `NULL` в PostgreSQL, приходит как `Nullable(String)`.

## Первый конвейер из Kafka

Конвейер состоит из трёх объектов: **таблица `Kafka`** (потребитель), **таблица `MergeTree`** (хранилище) и **материализованное представление**, которое переливает строки из первой во вторую. `INSERT` в таблицу `Kafka` отправляет сообщения в топик — удобно для проверки.

```sql
CREATE TABLE events_queue (id UInt32, kind String)
ENGINE = Kafka
SETTINGS kafka_broker_list = 'learn-kafka:19092',
         kafka_topic_list = 'ch_basics',
         kafka_group_name = 'ch_basics_{uuid}',
         kafka_format = 'JSONEachRow',
         kafka_flush_interval_ms = 500;

INSERT INTO events_queue VALUES (1, 'view'), (2, 'buy'), (3, 'view');

CREATE TABLE events (id UInt32, kind String) ENGINE = MergeTree ORDER BY id;
CREATE MATERIALIZED VIEW events_mv TO events AS SELECT id, kind FROM events_queue;

-- give the background consumer a few seconds
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;

SELECT kind, count() FROM events GROUP BY kind ORDER BY kind;
```

```text
┌─kind─┬─count()─┐
│ buy  │       1 │
│ view │       2 │
└──────┴─────────┘
```

Смотреть данные нужно в `events`, а не в `events_queue`: прочитанное из очереди повторно не выдаётся. `{uuid}` в настройках заменяется на идентификатор таблицы. В имени группы он здесь нужен только для повторных запусков: пересозданный потребитель в прежней группе в стенде получал данные лишь примерно через 45 секунд. В production задавайте постоянное имя группы, иначе пересозданная таблица начнёт читать топик заново. По той же причине при повторном запуске вручную придут и старые сообщения топика; лаборатория перед запуском файла топики удаляет.

## Ошибки новичка

- Читать `SELECT` из таблицы `Kafka`, чтобы «посмотреть данные».
- Забыть представление: сообщения никто не заберёт.
- Писать пароли в каждый запрос и представление.
- Считать запрос через `postgresql()` таким же быстрым, как по своей таблице.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Kafka: producer и consumer](../../../kafka/modules/02-producers/overview.ru.md)

## Источники

- [ClickHouse: s3 table function](https://clickhouse.com/docs/sql-reference/table-functions/s3)
- [ClickHouse: postgresql table function](https://clickhouse.com/docs/sql-reference/table-functions/postgresql)
- [ClickHouse: Kafka table engine](https://clickhouse.com/docs/engines/table-engines/integrations/kafka)
