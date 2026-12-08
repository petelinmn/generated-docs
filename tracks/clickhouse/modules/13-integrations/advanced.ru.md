---
title: "Интеграции: продвинутая теория"
lang: ru
track: clickhouse
kind: module
doc: advanced
slug: 13-integrations
part: 3
tags: [clickhouse, kafka, postgresql, s3, table-functions, named-collections, ingestion]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14; Kafka 4.3.1; PostgreSQL 17"
status: draft
updated: 2026-12-08
---

# Интеграции: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

## Что уходит в PostgreSQL

ClickHouse читает PostgreSQL командой `COPY (SELECT …) TO STDOUT` и передаёт в неё только часть запроса. Сравнения `=`, `!=`, `>`, `>=`, `<`, `<=` и `IN` выполняются на стороне PostgreSQL; остальное, а также соединения, агрегация и сортировка — в ClickHouse. Проверено по журналу PostgreSQL: на запрос `WHERE id > 1 AND name LIKE 'A%'` пришло:

```text
COPY (SELECT "id", "name" FROM "ch_customers" WHERE "id" > 1) TO STDOUT
```

Фильтр `LIKE` применён уже в ClickHouse. `ORDER BY id LIMIT 1` тоже не передаётся: PostgreSQL отдаёт таблицу целиком. `LIMIT` передаётся только с настройкой `external_storage_push_down_limit`. Начиная с 26.7 вместо имени таблицы можно передать запрос — тогда он выполнится в PostgreSQL как есть.

```sql
SELECT * FROM postgresql('learn-postgres:5432', 'learn',
    query('SELECT name FROM ch_customers WHERE name LIKE ''A%'' ORDER BY id LIMIT 1'),
    'postgres', 'learn');
```

```text
┌─name─┐
│ Ann  │
└──────┘
```

## Именованные коллекции

**Именованная коллекция** хранит параметры подключения на сервере. В запросах остаётся имя, а `NOT OVERRIDABLE` запрещает подменить значение. Создавать коллекции может пользователь с правом `named_collection_control`.

```python
import re

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("DROP NAMED COLLECTION IF EXISTS demo_pg")
client.command("CREATE NAMED COLLECTION demo_pg AS host = 'learn-postgres', port = 5432, "
               "database = 'learn', user = 'postgres', password = 'learn' NOT OVERRIDABLE")

print(client.command("SELECT count() FROM postgresql(demo_pg, table = 'ch_customers')"))
try:
    client.query("SELECT count() FROM postgresql(demo_pg, table = 'ch_customers', password = 'x')")
except Exception as error:
    print(re.search(r"\(([A-Z_]+)\)", str(error)).group(1))
client.command("DROP NAMED COLLECTION demo_pg")
```

```text
3
BAD_ARGUMENTS
```

Таблица движка `PostgreSQL` копирует значения коллекции при создании: последующее изменение коллекции на неё не влияет.

## Постоянные ссылки и словари

Движок `PostgreSQL` даёт таблицу, которая ничего не хранит: каждое чтение идёт к источнику. Если справочник нужен в каждом запросе, выгоднее [словарь](../07-joins-and-dictionaries/basics.ru.md): он держит копию в памяти и обновляет её по расписанию `LIFETIME`.

```sql
CREATE TABLE customers_link (id Int32, name String, city Nullable(String))
ENGINE = PostgreSQL('learn-postgres:5432', 'learn', 'ch_customers', 'postgres', 'learn');

CREATE DICTIONARY customers (id UInt64, name String, city Nullable(String))
PRIMARY KEY id
SOURCE(POSTGRESQL(host 'learn-postgres' port 5432 db 'learn' table 'ch_customers'
                  user 'postgres' password 'learn'))
LIFETIME(MIN 60 MAX 120)
LAYOUT(HASHED());

SELECT name FROM customers_link WHERE id = 2;
SELECT dictGet('customers', 'city', 1);
```

```text
┌─name─┐
│ Bob  │
└──────┘
┌─dictGet('cus⋯ 'city', 1)─┐
│ Oslo                     │
└──────────────────────────┘
```

## Ошибки разбора в Kafka

По умолчанию сообщение, которое не разбирается, останавливает конвейер: потребитель читает его снова и снова. С `kafka_handle_error_mode = 'stream'` такие сообщения приходят с заполненными колонками `_error` и `_raw_message`, и второе представление складывает их в отдельную таблицу.

```sql
-- a producer-only table sends any text to the same topic
CREATE TABLE raw_out (line String)
ENGINE = Kafka
SETTINGS kafka_broker_list = 'learn-kafka:19092', kafka_topic_list = 'ch_errors',
         kafka_group_name = 'ch_producer_only', kafka_format = 'RawBLOB';

INSERT INTO raw_out VALUES ('{"id": 1}');
INSERT INTO raw_out VALUES ('oops');
INSERT INTO raw_out VALUES ('{"id": 2}');

CREATE TABLE queue (id UInt32)
ENGINE = Kafka
SETTINGS kafka_broker_list = 'learn-kafka:19092',
         kafka_topic_list = 'ch_errors',
         kafka_group_name = 'ch_errors_{uuid}',
         kafka_format = 'JSONEachRow',
         kafka_flush_interval_ms = 500,
         kafka_handle_error_mode = 'stream';

CREATE TABLE good (id UInt32, offset UInt64) ENGINE = MergeTree ORDER BY id;
CREATE TABLE dead (raw String) ENGINE = MergeTree ORDER BY raw;
CREATE MATERIALIZED VIEW good_mv TO good AS
    SELECT id, _offset AS offset FROM queue WHERE _error = '';
CREATE MATERIALIZED VIEW dead_mv TO dead AS
    SELECT _raw_message AS raw FROM queue WHERE _error != '';

-- give the background consumer a few seconds
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;

SELECT id, offset FROM good ORDER BY id;
SELECT raw FROM dead;
```

```text
┌─id─┬─offset─┐
│  1 │      0 │
│  2 │      2 │
└────┴────────┘
┌─raw──┐
│ oops │
└──────┘
```

Другие варианты: `kafka_skip_broken_messages = N` пропускает до N плохих сообщений в блоке, а режим `dead_letter_queue` складывает их в `system.dead_letter_queue`. Виртуальные колонки `_topic`, `_partition`, `_offset`, `_key`, `_timestamp` позволяют сохранить происхождение строки.

## Остановка и настройка потребления

Чтобы изменить целевую таблицу или остановить загрузку, отсоединяют представления (`DETACH TABLE имя`), а затем присоединяют обратно (`ATTACH TABLE имя`): чтение продолжается с зафиксированного смещения. Отсоединить нужно **все** представления очереди (см. подвохи).

| Настройка | По умолчанию | Зачем |
|---|---|---|
| `kafka_num_consumers` | 1 | параллелизм; не больше числа партиций |
| `kafka_max_block_size` | `max_insert_block_size` | размер блока, то есть части |
| `kafka_flush_interval_ms` | 7500 | как долго копить блок |
| `kafka_commit_every_batch` | 0 | фиксировать после каждой порции чтения |
| `kafka_thread_per_consumer` | 0 | свой поток на потребителя |

Состояние потребителей видно в `system.kafka_consumers`: назначенные партиции, число прочитанных сообщений, последние исключения.

## Поток файлов: S3Queue

`S3Queue` следит за префиксом и отдаёт новые файлы представлению, помня обработанные в Keeper (поэтому нужен Keeper; в стенде он есть). Режим задаётся обязательно: `unordered` запоминает каждый файл, `ordered` — только наибольшее имя.

```sql
INSERT INTO FUNCTION s3('http://learn-s3:8333/lab/queue/a.csv', 'learn', 'learn-secret', 'CSV')
SELECT number FROM numbers(3) SETTINGS s3_truncate_on_insert = 1;

CREATE TABLE files_queue (n UInt64)
ENGINE = S3Queue('http://learn-s3:8333/lab/queue/*.csv', 'learn', 'learn-secret', 'CSV')
SETTINGS mode = 'unordered', polling_max_timeout_ms = 1000, polling_backoff_ms = 0;

CREATE TABLE loaded (n UInt64, file String) ENGINE = MergeTree ORDER BY (file, n);
CREATE MATERIALIZED VIEW files_mv TO loaded AS SELECT n, _file AS file FROM files_queue;

-- give the background consumer a few seconds
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;

INSERT INTO FUNCTION s3('http://learn-s3:8333/lab/queue/b.csv', 'learn', 'learn-secret', 'CSV')
SELECT number FROM numbers(2) SETTINGS s3_truncate_on_insert = 1;

-- give the background consumer a few seconds
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;

SELECT file, count() FROM loaded GROUP BY file ORDER BY file;
```

```text
┌─file──┬─count()─┐
│ a.csv │       3 │
│ b.csv │       2 │
└───────┴─────────┘
```

Настройка `after_processing` (`keep` по умолчанию, `delete`, `move`, `tag`) решает, что делать с обработанным файлом.

## Лучшие практики

- Секреты — в именованных коллекциях, у пользователя источника — минимум прав.
- Хранить `_topic`, `_partition`, `_offset` или `_file` рядом с данными: по ним ищут дубликаты и пропуски.
- Всегда предусматривать путь для неразобранных сообщений.
- Для надёжности при потере питания включать на целевой таблице `fsync_after_insert` и `fsync_part_directory`.
- Следить за отставанием группы потребителей.

## Частые ошибки

- Ставить `kafka_num_consumers` больше числа партиций.
- Ожидать ровно одну доставку и не устранять дубликаты.
- Писать сложные преобразования в представление над очередью: его ошибка останавливает поток.
- Читать большую таблицу PostgreSQL целиком на каждый запрос.

## Сравнение с другими треками

| | Табличная функция | Движок-ссылка | Словарь | Конвейер (Kafka, S3Queue) |
|---|---|---|---|---|
| Где данные | в источнике | в источнике | копия в памяти | копия в `MergeTree` |
| Свежесть | на момент запроса | на момент запроса | по `LIFETIME` | секунды |
| Нагрузка на источник | на каждый запрос | на каждый запрос | периодическая | один раз на запись |
| Подходит | разовые задачи | редкие чтения | справочники | постоянная загрузка |

## Связанные материалы

- Дальше: [экспертная теория](expert.ru.md)
- [Kafka: семантика доставки](../../../kafka/modules/05-delivery-semantics/overview.ru.md)

## Источники

- [ClickHouse: PostgreSQL table engine](https://clickhouse.com/docs/engines/table-engines/integrations/postgresql)
- [ClickHouse: postgresql table function](https://clickhouse.com/docs/sql-reference/table-functions/postgresql)
- [ClickHouse: Named collections](https://clickhouse.com/docs/operations/named-collections)
- [ClickHouse: Kafka table engine](https://clickhouse.com/docs/engines/table-engines/integrations/kafka)
- [ClickHouse: S3Queue table engine](https://clickhouse.com/docs/engines/table-engines/integrations/s3queue)
