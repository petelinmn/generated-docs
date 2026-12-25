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
updated: 2026-12-24
---

# Загрузка данных: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [основы ClickHouse](../01-clickhouse-basics/basics.ru.md), Python · **Время:** ~1 ч

## О чём этот модуль

В [модуле 03](../03-mergetree-and-primary-key/basics.ru.md) каждая вставка создавала часть, которую позже сливают. Модуль объясняет, как вставлять данные так, чтобы частей не было слишком много. К концу модуля читатель умеет:

- вставлять данные пачками из консоли и из Python;
- переносить данные внутри сервера через `INSERT … SELECT`;
- загружать данные в разных форматах и понимать роль асинхронной вставки.

## Модель: вставка — это запись части

Каждый `INSERT` записывает отдельную часть на диск, и чем меньше пачка, тем больше частей и работы у слияний. Аналогия — доставка в магазин: одна фура с тысячей коробок лучше тысячи курьеров с одной коробкой. Поэтому данные собирают в **пачку** (batch) на стороне клиента, либо включают **асинхронную вставку** (async insert): сервер сам собирает мелкие вставки в буфер и записывает их одной частью. Если слияния отстают, сервер сначала замедляет вставки, а затем отвечает ошибкой `TOO_MANY_PARTS`.

```mermaid
flowchart LR
  C1["client: small inserts"] --> B["server buffer (async insert)"]
  C2["client: one big batch"] --> P["one part"]
  B --> P
  P --> M["merges"]
```

## Подготовка

Нужен сервер ClickHouse 26.8 и `clickhouse-client` из [обзора трека](../../overview.ru.md). Примеры выполняются в отдельной базе, блоки одного документа идут по порядку и используют ранее созданные таблицы.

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

## Сценарий: слишком много мелких частей

Таблице задан низкий порог частей (`parts_to_throw_insert = 5`), слияния остановлены, и в неё по одной строке вставляются шесть значений. Затем слияния включаются, вставляется крупная пачка, и части объединяются. В конце — привязка столбцов по позиции в `INSERT … SELECT`.

```sql
CREATE TABLE small (x UInt32) ENGINE = MergeTree ORDER BY x SETTINGS parts_to_throw_insert = 5, parts_to_delay_insert = 4;

SYSTEM STOP MERGES small;

INSERT INTO small VALUES (1);

INSERT INTO small VALUES (2);

INSERT INTO small VALUES (3);

INSERT INTO small VALUES (4);

INSERT INTO small VALUES (5);

INSERT INTO small VALUES (6);

SELECT count() AS parts, sum(rows) AS rows FROM system.parts WHERE database = 'learn05' AND table = 'small' AND active;

SYSTEM START MERGES small;

INSERT INTO small SELECT number + 100 FROM numbers(50000);

OPTIMIZE TABLE small FINAL;

SELECT count() AS parts, sum(rows) AS rows FROM system.parts WHERE database = 'learn05' AND table = 'small' AND active;

CREATE TABLE sq (n UInt32, s UInt64) ENGINE = MergeTree ORDER BY n;

INSERT INTO sq (s, n) SELECT number, number * 10 FROM numbers(3);

SELECT * FROM sq ORDER BY n;

INSERT INTO sq SELECT number AS s, number * 10 AS n FROM numbers(3);

SELECT * FROM sq ORDER BY n, s;
```

```text
CREATE TABLE small (x UInt32) ENGINE = MergeTree ORDER BY x SETTINGS parts_to_throw_insert = 5, parts_to_delay_insert = 4;

SYSTEM STOP MERGES small;

INSERT INTO small VALUES (1);

INSERT INTO small VALUES (2);

INSERT INTO small VALUES (3);

INSERT INTO small VALUES (4);

INSERT INTO small VALUES (5);

INSERT INTO small VALUES (6);
Code: 252. DB::Exception: Too many parts (5 with average size of 457.00 B) in table 'learn05.small (de627399-e0af-4462-b2ed-1ffe185b8cb3)'. Merges are processing significantly slower than inserts: While executing WaitForAsyncInsert. (TOO_MANY_PARTS)

SELECT count() AS parts, sum(rows) AS rows FROM system.parts WHERE database = 'learn05' AND table = 'small' AND active;
   ┌─parts─┬─rows─┐
1. │     5 │    5 │
   └───────┴──────┘

SYSTEM START MERGES small;

INSERT INTO small SELECT number + 100 FROM numbers(50000);

OPTIMIZE TABLE small FINAL;

SELECT count() AS parts, sum(rows) AS rows FROM system.parts WHERE database = 'learn05' AND table = 'small' AND active;
   ┌─parts─┬──rows─┐
1. │     1 │ 50005 │
   └───────┴───────┘

CREATE TABLE sq (n UInt32, s UInt64) ENGINE = MergeTree ORDER BY n;

INSERT INTO sq (s, n) SELECT number, number * 10 FROM numbers(3);

SELECT * FROM sq ORDER BY n;
   ┌──n─┬─s─┐
1. │  0 │ 0 │
2. │ 10 │ 1 │
3. │ 20 │ 2 │
   └────┴───┘

INSERT INTO sq SELECT number AS s, number * 10 AS n FROM numbers(3);

SELECT * FROM sq ORDER BY n, s;
   ┌──n─┬──s─┐
1. │  0 │  0 │
2. │  0 │  0 │
3. │  1 │ 10 │
4. │  2 │ 20 │
5. │ 10 │  1 │
6. │ 20 │  2 │
   └────┴────┘
```

### Разбор

- Пять вставок по одной строке дали пять частей; шестая завершилась ошибкой `TOO_MANY_PARTS` («Merges are processing significantly slower than inserts»): сервер защищает себя, когда слияния не успевают за потоком мелких вставок. В реальной таблице порог по умолчанию намного выше, но принцип тот же.
- В сообщении упомянут `WaitForAsyncInsert`: в этой версии настройка `async_insert` по умолчанию равна 1 (при `wait_for_async_insert = 1` клиент ждёт записи). Сервер накапливает мелкие вставки в буфер и сбрасывает их пачкой, но каждая вставка по одной строке из последовательного клиента всё равно дожидается сброса.
- После `SYSTEM START MERGES`, вставки 50 000 строк одним оператором и `OPTIMIZE … FINAL` осталась одна часть с 50 005 строками (5 прежних плюс 50 000).
- В `INSERT … SELECT` столбцы сопоставляются по позиции: запрос с псевдонимами `AS s`, `AS n` записал первое значение в `n`, а не в `s`. Явный список столбцов `INSERT INTO sq (s, n)` задаёт порядок, и первая вставка попала в нужные места.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| загрузка файла или миграция | одна большая вставка, `INSERT … SELECT` | построчные вставки |
| поток событий от многих клиентов | асинхронная вставка или буфер на стороне приложения | синхронные вставки по одной строке |
| перенос данных внутри кластера | `INSERT … SELECT` | выгрузка через клиента |
| обмен файлами | `CSV`, `JSONEachRow`, `Parquet` | форматы, которые клиент не понимает |
| очередь событий | потоковый приём из [Kafka](../../../kafka/overview.ru.md) (модуль 13) | самодельный цикл вставок |

Сравнение с аналогами: В [PostgreSQL](../../../postgresql/overview.ru.md) вставка по одной строке дешёва и безопасна внутри транзакции; в ClickHouse та же привычка создаёт много частей и замедляет сервер. Для потока событий часто ставят очередь ([Kafka](../../../kafka/overview.ru.md), [RabbitMQ](../../../rabbitmq/overview.ru.md)) перед ClickHouse, чтобы она собирала пачки. Поисковые движки ([OpenSearch](../../../opensearch/overview.ru.md)) принимают данные через bulk-запросы по тому же принципу: пачками.

## Попробуйте сами

1. Что произойдёт, если вставлять по одной строке при остановленных слияниях и низком пороге частей?
2. В каком порядке `INSERT … SELECT` сопоставляет столбцы?
3. Какой формат подходит для файла с одним JSON-объектом на строку?

<details>
<summary>Ответы</summary>

1. После достижения порога сервер вернёт `TOO_MANY_PARTS` (сценарий).
2. По позиции, а не по имени; порядок можно задать списком столбцов (сценарий).
3. `JSONEachRow` (раздел «Форматы»).

</details>

## Итоги

- Каждая вставка создаёт часть: вставляйте пачками (от тысяч строк).
- Слишком частые мелкие вставки приводят к `TOO_MANY_PARTS`.
- Асинхронная вставка собирает мелкие вставки в буфер на сервере.
- `INSERT … SELECT` переносит данные без клиента и сопоставляет столбцы по позиции.
- Формат данных (`JSONEachRow`, `CSV`, `Native`) задаётся после `FORMAT`.

**Дальше:** как заранее считать агрегаты при вставке и не пересчитывать их каждым запросом — в [модуле 06](../06-materialized-views-and-projections/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [MergeTree и части](../03-mergetree-and-primary-key/basics.ru.md)

## Источники

- [ClickHouse: Selecting an insert strategy](https://clickhouse.com/docs/best-practices/selecting-an-insert-strategy)
- [ClickHouse: INSERT INTO](https://clickhouse.com/docs/sql-reference/statements/insert-into)
- [ClickHouse: Input and output formats](https://clickhouse.com/docs/interfaces/formats)
- [ClickHouse: Python client](https://clickhouse.com/docs/integrations/python)
