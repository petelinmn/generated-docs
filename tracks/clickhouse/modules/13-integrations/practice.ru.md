---
title: "Практикум: Интеграции"
lang: ru
track: clickhouse
kind: module
doc: practice
slug: 13-integrations
part: 3
tags: [clickhouse, kafka, postgresql, s3, table-functions, named-collections, ingestion]
versions: "ClickHouse 26.8, PostgreSQL 17"
status: draft
updated: 2027-01-02
---

# Практикум: Интеграции

🌐 **Русский** · [English](practice.en.md)

ClickHouse читает чужие данные без загрузки: файлы CSV и Parquet, таблицу PostgreSQL. В конце данные переносятся к себе и сравнивается, что быстрее.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужен Docker. В одной сети работают ClickHouse и PostgreSQL с таблицей клиентов.

```bash
docker network create ch-net >/dev/null
docker run -d --name ch-practice --network ch-net -e CLICKHOUSE_SKIP_USER_SETUP=1 clickhouse/clickhouse-server:26.8 >/dev/null
docker run -d --name pg-practice --network ch-net -e POSTGRES_PASSWORD=learn postgres:17-alpine >/dev/null
q() { docker exec -i ch-practice clickhouse-client --default_format PrettyCompactMonoBlock "$@"; }
pg() { docker exec -i pg-practice psql -q -h 127.0.0.1 -U postgres "$@"; }
until q -q "SELECT 1" >/dev/null 2>&1; do sleep 1; done
until docker exec pg-practice pg_isready -q -h 127.0.0.1; do sleep 1; done
pg <<'SQL'
CREATE TABLE customers (id int PRIMARY KEY, name text NOT NULL, city text);
INSERT INTO customers SELECT i, 'customer ' || i, (ARRAY['Oslo','Riga','Rome',NULL])[1 + i % 4] FROM generate_series(1, 20000) AS i;
SELECT count(*) FROM customers;
SQL
```

```text
 count
-------
 20000
(1 row)
```

## Часть 1. Файлы

```bash
q <<'SQL'
INSERT INTO FUNCTION file('orders.parquet') SELECT number AS id, number % 20000 + 1 AS customer_id, toDecimal64(number % 500, 2) AS amount FROM numbers(200000);
INSERT INTO FUNCTION file('orders.csv', 'CSVWithNames') SELECT * FROM file('orders.parquet');
DESCRIBE file('orders.parquet') SETTINGS describe_compact_output = 1;
SELECT * FROM (
SELECT 'parquet' AS format, count() AS rows, sum(amount) AS total FROM file('orders.parquet')
UNION ALL SELECT 'csv', count(), sum(amount) FROM file('orders.csv')) ORDER BY format;
SQL
docker exec ch-practice sh -c 'cd /var/lib/clickhouse/user_files && ls -l orders.* | awk "{print \$5, \$9}"'
```

```text
   ┌─name────────┬─type───────────┐
1. │ id          │ UInt64         │
2. │ customer_id │ UInt32         │
3. │ amount      │ Decimal(18, 2) │
   └─────────────┴────────────────┘
   ┌─format──┬───rows─┬────total─┐
1. │ csv     │ 200000 │ 49900000 │ -- 49.90 million
2. │ parquet │ 200000 │ 49900000 │ -- 49.90 million
   └─────────┴────────┴──────────┘
3133858 orders.csv
892054 orders.parquet
```

**Проверка:** типы столбцов взяты из самого Parquet, файл меньше CSV, суммы совпали.

## Часть 2. Таблица PostgreSQL

```bash
q <<'SQL'
CREATE NAMED COLLECTION pg AS host = 'pg-practice', port = 5432, database = 'postgres', user = 'postgres', password = 'learn';
SELECT city, count() AS customers FROM postgresql(pg, table = 'customers') GROUP BY city ORDER BY customers DESC, city;
SELECT c.city, sum(o.amount) AS total FROM file('orders.parquet') AS o JOIN postgresql(pg, table = 'customers') AS c ON c.id = o.customer_id
WHERE c.city IS NOT NULL GROUP BY c.city ORDER BY total DESC;
SQL
```

```text
   ┌─city─┬─customers─┐
1. │ Oslo │      5000 │
2. │ Riga │      5000 │
3. │ Rome │      5000 │
4. │ ᴺᵁᴸᴸ │      5000 │
   └──────┴───────────┘
   ┌─city─┬────total─┐
1. │ Oslo │ 12550000 │ -- 12.55 million
2. │ Rome │ 12450000 │ -- 12.45 million
3. │ Riga │ 12400000 │ -- 12.40 million
   └──────┴──────────┘
```

**Проверка:** файл и таблица другой СУБД соединены одним запросом. Пароль хранится в именованной коллекции, а не в каждом запросе.

## Часть 3. Что уходит в PostgreSQL

```bash
pg -c "ALTER SYSTEM SET log_statement = 'all'" -c "SELECT pg_reload_conf()" >/dev/null; sleep 1
q -q "SELECT count() FROM postgresql(pg, table = 'customers') WHERE id < 100"
q -q "SELECT count() FROM postgresql(pg, table = 'customers') WHERE upper(city) = 'OSLO'"
docker logs pg-practice 2>&1 | grep -o 'COPY (SELECT.*"customers".*' | tail -2
```

```text
   ┌─count()─┐
1. │      99 │
   └─────────┘
   ┌─count()─┐
1. │    5000 │
   └─────────┘
COPY (SELECT "id" FROM "customers" WHERE "id" < 100) TO STDOUT
COPY (SELECT "city" FROM "customers") TO STDOUT
```

**Проверка:** простое условие `id < 100` ушло в PostgreSQL, а с функцией — нет: во втором случае по сети передана вся таблица.

## Часть 4. Свои данные или чужие

```bash
q <<'SQL'
CREATE TABLE customers (id UInt32, name String, city LowCardinality(String)) ENGINE = MergeTree ORDER BY id AS SELECT id, name, ifNull(city, 'unknown') FROM postgresql(pg, table = 'customers');
SELECT city, count() FROM postgresql(pg, table = 'customers') GROUP BY city FORMAT Null SETTINGS log_comment = 'remote';
SELECT city, count() FROM customers GROUP BY city FORMAT Null SETTINGS log_comment = 'local';
SYSTEM FLUSH LOGS;
SELECT log_comment, read_rows, query_duration_ms AS ms FROM system.query_log WHERE type = 'QueryFinish' AND log_comment != '' ORDER BY ms DESC;
SQL
```

```text
   ┌─log_comment─┬─read_rows─┬─ms─┐
1. │ remote      │     20000 │ 24 │
2. │ local       │     20000 │  2 │
   └─────────────┴───────────┴────┘
```

## Часть 5. Запись обратно

```bash
pg -c "CREATE TABLE city_totals (city text PRIMARY KEY, total numeric(14, 2))"
q -q "INSERT INTO FUNCTION postgresql(pg, table = 'city_totals') SELECT c.city, sum(o.amount) FROM file('orders.parquet') AS o JOIN customers AS c ON c.id = o.customer_id GROUP BY c.city"
pg -c "SELECT * FROM city_totals ORDER BY total DESC"
```

```text
  city   |    total
---------+-------------
 Oslo    | 12550000.00
 unknown | 12500000.00
 Rome    | 12450000.00
 Riga    | 12400000.00
(4 rows)
```

**Проверка:** итоги посчитаны в ClickHouse, а лежат в PostgreSQL, где их читает приложение.

## Убрать за собой

```bash
docker rm -f -v ch-practice pg-practice
docker network rm ch-net
```

```text
ch-practice
pg-practice
ch-net
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [Экспертная теория](expert.ru.md)
- [Упражнения](exercises.ru.md)
