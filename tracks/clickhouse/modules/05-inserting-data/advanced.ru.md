---
title: "Загрузка данных: продвинутая теория"
lang: ru
track: clickhouse
kind: module
doc: advanced
slug: 05-inserting-data
part: 2
tags: [clickhouse, async-insert, batching, deduplication, idempotency, formats, ingestion]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-08
---

# Загрузка данных: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Асинхронные вставки

С `async_insert = 1` (по умолчанию с 26.3) сервер складывает мелкие вставки в буфер и пишет их одной частью, когда буфер набрал `async_insert_max_data_size` (10 МиБ), накопил `async_insert_max_query_number` запросов (450) или истёк адаптивный таймаут (от 50 до 200 мс).

| Настройка клиента | Ответ приходит | Ошибки |
|---|---|---|
| `wait_for_async_insert = 1` | после записи части | возвращаются клиенту |
| `wait_for_async_insert = 0` | сразу после приёма в буфер | клиент о них не узнает |

```python
import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_wait (x UInt8) "
               "ENGINE = MergeTree ORDER BY tuple()")

client.command("INSERT INTO demo_wait VALUES ('abc')",
               settings={"wait_for_async_insert": 0})
print("the insert returned without an error")
client.command("SYSTEM FLUSH ASYNC INSERT QUEUE")
print("rows:", client.query("SELECT count() FROM demo_wait").result_rows[0][0])
```

```text
the insert returned without an error
rows: 0
```

Ошибки асинхронных вставок попадают в `system.asynchronous_insert_log`.

## Некорректные и лишние данные

Умолчания разбора снисходительны: неизвестные поля JSON пропускаются, а `null` в колонке без `Nullable` заменяется значением по умолчанию.

```python
import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_lenient (id UInt32, name String, qty UInt8 DEFAULT 7) "
               "ENGINE = MergeTree ORDER BY tuple()")

data = '{"id": 1, "nmae": "typo", "qty": null}\n'
client.raw_insert("demo_lenient", insert_block=data, fmt="JSONEachRow")
print(client.query("SELECT id, name = '', qty FROM demo_lenient").result_rows[0])

try:
    client.raw_insert("demo_lenient", insert_block=data, fmt="JSONEachRow",
                      settings={"input_format_skip_unknown_fields": 0})
except Exception as error:
    print("rejected:", "Unknown field" in str(error))
```

```text
(1, 1, 7)
rejected: True
```

Обратная задача — пропустить несколько испорченных строк большого файла. Для этого есть допуски `input_format_allow_errors_num` и `input_format_allow_errors_ratio` (по умолчанию 0):

```python
import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_errors (id UInt32, name String) "
               "ENGINE = MergeTree ORDER BY tuple()")

data = "id,name\n1,a\nbad,b\n3,c\n"
client.raw_insert("demo_errors", insert_block=data, fmt="CSVWithNames",
                  settings={"input_format_allow_errors_num": 1})
print(client.query("SELECT groupArray(id) FROM (SELECT id FROM demo_errors ORDER BY id)").result_rows[0][0])
```

```text
[1, 3]
```

## Что атомарно

Сервер пишет данные блоками, и атомарен только блок (одной партиции). Если большой `INSERT SELECT` упал на середине, уже записанные блоки остаются:

```python
import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_partial (x UInt64) "
               "ENGINE = MergeTree ORDER BY tuple()")

settings = {"max_threads": 1, "max_block_size": 100_000, "max_insert_block_size": 100_000,
            "min_insert_block_size_rows": 100_000, "min_insert_block_size_bytes": 0}
try:
    client.command("INSERT INTO demo_partial "
                   "SELECT number + throwIf(number = 900000) FROM numbers(1000000)",
                   settings=settings)
except Exception:
    print("the insert failed")
print("rows left:", client.query("SELECT count() FROM demo_partial").result_rows[0][0])
```

```text
the insert failed
rows left: 800000
```

Поэтому большие переносы делают порциями, которые можно повторить целиком: по партиции или диапазону, через временную таблицу и `ALTER TABLE … ATTACH PARTITION FROM`.

## Дедупликация повторов

Клиент не получил ответ и повторил пакет — записался ли первый? Сервер может запоминать хеши последних блоков и отбрасывать повтор. Для `Replicated`-таблиц это включено (окно 10 000 блоков), для обычного `MergeTree` — выключено, пока не задано `non_replicated_deduplication_window`.

```python
import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_plain (x UInt8) "
               "ENGINE = MergeTree ORDER BY tuple()")
client.command("CREATE OR REPLACE TABLE demo_dedup (x UInt8) "
               "ENGINE = MergeTree ORDER BY tuple() SETTINGS non_replicated_deduplication_window = 100")

for name in ["demo_plain", "demo_dedup"]:
    client.insert(name, [[1], [2]], column_names=["x"])
    client.insert(name, [[1], [2]], column_names=["x"])  # a retry of the same batch
    print(name, client.query(f"SELECT count() FROM {name}").result_rows[0][0])
```

```text
demo_plain 4
demo_dedup 2
```

Дедупликация сравнивает блок целиком: другой порядок строк или другое разбиение на пакеты — это уже новые данные. Надёжнее передавать свой идентификатор пакета `insert_deduplication_token`:

```python
import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("CREATE OR REPLACE TABLE demo_token (x UInt8) "
               "ENGINE = MergeTree ORDER BY tuple() SETTINGS non_replicated_deduplication_window = 100")

token = {"insert_deduplication_token": "orders-2026-12-08-001"}
client.insert("demo_token", [[1], [2]], column_names=["x"], settings=token)
client.insert("demo_token", [[3]], column_names=["x"], settings=token)
print(client.query("SELECT groupArray(x) FROM (SELECT x FROM demo_token ORDER BY x)").result_rows[0][0])
```

```text
[1, 2]
```

Второй пакет с тем же токеном отброшен, хотя данные в нём другие: за уникальность токена отвечает отправитель.

## Лучшие практики

- Пакетировать у источника, асинхронные вставки — как страховку.
- Повторять тот же самый пакет с тем же токеном.
- Включать строгий разбор там, где опечатка в поле недопустима.
- Переносить историю порциями, пригодными для повтора.
- Следить за числом активных частей и журналом асинхронных вставок.

## Частые ошибки

- Считать упавший `INSERT` отменённым целиком.
- Повторять пакет, перемешав строки или добавив новые.
- Использовать `now()` в данных пакета: повтор получит другой блок.
- Оставить допуск ошибок разбора и не замечать теряемые строки.

## Сравнение с другими треками

| | ClickHouse | PostgreSQL | Kafka |
|---|---|---|---|
| Единица атомарности | блок вставки | транзакция | пакет в партиции, транзакция |
| Защита от повтора | хеш блока или токен | уникальный ключ, `ON CONFLICT` | идемпотентный producer |
| Мелкие записи | асинхронные вставки | нормальны | `linger.ms`, пакеты |

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Семантика доставки в Kafka](../../../kafka/modules/05-delivery-semantics/advanced.ru.md)

## Источники

- [ClickHouse: Asynchronous inserts](https://clickhouse.com/docs/optimize/asynchronous-inserts)
- [ClickHouse: Deduplicating inserts on retries](https://clickhouse.com/docs/guides/developer/deduplicating-inserts-on-retries)
- [ClickHouse: Input and output formats](https://clickhouse.com/docs/interfaces/formats)
- [ClickHouse: INSERT INTO](https://clickhouse.com/docs/sql-reference/statements/insert-into)
