---
title: "Загрузка данных: базовая теория"
lang: ru
track: clickhouse
kind: module
doc: basics
slug: 05-inserting-data
part: 2
tags: [clickhouse, async-insert, batching, deduplication, idempotency, formats, ingestion]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Загрузка данных: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы ClickHouse](../01-clickhouse-basics/basics.ru.md), Python · **Время:** ~1 ч

## Пакеты

Каждый вставленный пакет становится частью на диске. Сравним три пакета и один при остановленных слияниях:

```sql
CREATE TABLE a (x UInt32) ENGINE = MergeTree ORDER BY x;
CREATE TABLE b (x UInt32) ENGINE = MergeTree ORDER BY x;
SYSTEM STOP MERGES a;
SYSTEM STOP MERGES b;

INSERT INTO a VALUES (1);
INSERT INTO a VALUES (2);
INSERT INTO a VALUES (3);
INSERT INTO b VALUES (1), (2), (3);

SELECT table, count() AS parts, sum(rows) AS rows
FROM system.parts
WHERE database = currentDatabase() AND active
GROUP BY table
ORDER BY table;
```

```text
┌─table─┬─parts─┬─rows─┐
│ a     │     3 │    3 │
│ b     │     1 │    3 │
└───────┴───────┴──────┘
```

Документация советует пакеты минимум в тысячу строк, а лучше 10 000–100 000.

## Из приложения

Клиент передаёт пакет в двоичном формате одним запросом:

```python
import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_batch (id UInt32, name String) "
               "ENGINE = MergeTree ORDER BY tuple()")

batch, parts = [], 0
for i in range(25_000):
    batch.append([i, f"item-{i}"])
    if len(batch) == 10_000:
        client.insert("demo_batch", batch, column_names=["id", "name"])
        batch, parts = [], parts + 1
if batch:  # do not forget the tail
    client.insert("demo_batch", batch, column_names=["id", "name"])
    parts += 1

print("requests:", parts)
print("rows:", client.query("SELECT count() FROM demo_batch").result_rows[0][0])
```

```text
requests: 3
rows: 25000
```

## INSERT SELECT

Данные, уже лежащие в ClickHouse или доступные табличной функцией, перекладывают без участия клиента:

```sql
CREATE TABLE squares (n UInt32, square UInt64) ENGINE = MergeTree ORDER BY n;
INSERT INTO squares SELECT number, number * number FROM numbers(5);
SELECT * FROM squares ORDER BY n;
```

```text
┌─n─┬─square─┐
│ 0 │      0 │
│ 1 │      1 │
│ 2 │      4 │
│ 3 │      9 │
│ 4 │     16 │
└───┴────────┘
```

Колонки сопоставляются **по позиции**, а не по именам.

## Форматы

После `FORMAT` в запросе идут данные в нужном формате. Часто используемые:

| Формат | Для чего |
|---|---|
| `Native` | самый эффективный, используют клиенты |
| `RowBinary` | двоичный, по строкам |
| `JSONEachRow` | объект JSON на строку |
| `CSVWithNames`, `TSV` | обмен файлами |
| `Parquet` | файлы из озёр данных |

```python
import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_json (id UInt32, name String) "
               "ENGINE = MergeTree ORDER BY tuple()")

data = '{"id": 1, "name": "mug"}\n{"id": 2, "name": "pen"}\n'
client.raw_insert("demo_json", insert_block=data, fmt="JSONEachRow")
print(client.raw_query("SELECT * FROM demo_json ORDER BY id FORMAT CSVWithNames").decode(), end="")
```

```text
"id","name"
1,"mug"
2,"pen"
```

Из консоли файл подают на вход клиенту:

```bash
docker exec -i clickhouse clickhouse-client -q "INSERT INTO t FORMAT CSVWithNames" < data.csv
```

## Ошибки новичка

- Забыть отправить неполный последний пакет.
- Перепутать порядок колонок в `INSERT SELECT`.
- Формировать `INSERT … VALUES` склейкой строк.
- Считать, что вставка по строке «и так работает»: части накапливаются.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [MergeTree и части](../03-mergetree-and-primary-key/basics.ru.md)

## Источники

- [ClickHouse: Selecting an insert strategy](https://clickhouse.com/docs/best-practices/selecting-an-insert-strategy)
- [ClickHouse: INSERT INTO](https://clickhouse.com/docs/sql-reference/statements/insert-into)
- [ClickHouse: Input and output formats](https://clickhouse.com/docs/interfaces/formats)
- [ClickHouse: Python client](https://clickhouse.com/docs/integrations/python)
