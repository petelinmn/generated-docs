---
title: "Интеграции: экспертная теория"
lang: ru
track: clickhouse
kind: module
doc: expert
slug: 13-integrations
part: 3
tags: [clickhouse, kafka, postgresql, s3, table-functions, named-collections, ingestion]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14; Kafka 4.3.1; PostgreSQL 17"
status: draft
updated: 2026-12-08
---

# Интеграции: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

## Под капотом

Таблица `Kafka` запускает фоновые задачи, пока на неё подписано хотя бы одно представление. Они набирают блок до `kafka_max_block_size` строк или `kafka_flush_interval_ms`, проталкивают его во все представления и только затем фиксируют смещение. Поэтому сбой между вставкой и фиксацией даёт **повтор**, а не потерю. Оговорка: часть считается записанной раньше, чем гарантированно сброшена на диск (`fsync_after_insert = 0`), и потеря питания в этот момент может стоить строк.

Табличные функции и движки-ссылки не хранят статистику и индексы ClickHouse: планировщик не может отсечь гранулы, а параллелизм ограничен тем, что даёт источник (для S3 — файлы и диапазоны внутри них).

## Справочник

### Источники

| Что | Табличная функция | Движок таблицы или базы |
|---|---|---|
| Локальные файлы, HTTP | `file`, `url` | `File`, `URL` |
| Объектные хранилища | `s3`, `s3Cluster`, `azureBlobStorage`, `hdfs` | `S3`, `S3Queue`, `AzureQueue` |
| Табличные форматы озёр | `iceberg`, `deltaLake` | — |
| Реляционные СУБД | `postgresql`, `mysql`, `sqlite`, `odbc`, `jdbc` | `PostgreSQL`, `MySQL` |
| NoSQL | `mongodb`, `redis` | `MongoDB`, `Redis` |
| Очереди | — | `Kafka`, `RabbitMQ`, `NATS` |
| Другой ClickHouse | `remote` | `Distributed` |

Движок **базы данных** `PostgreSQL` показывает все таблицы источника сразу:

```sql
DROP DATABASE IF EXISTS demo_pgdb;
CREATE DATABASE demo_pgdb ENGINE = PostgreSQL('learn-postgres:5432', 'learn', 'postgres', 'learn');
SHOW TABLES FROM demo_pgdb LIKE 'ch\_%';
SELECT count() FROM demo_pgdb.ch_customers;
DROP DATABASE demo_pgdb;
```

```text
┌─name───────────┐
│ ch_city_totals │
│ ch_customers   │
└────────────────┘
┌─count()─┐
│       3 │
└─────────┘
```

### Настройки подключения PostgreSQL

| Настройка | По умолчанию |
|---|---|
| `postgresql_connection_pool_size` | 16 |
| `postgresql_connection_pool_wait_timeout` | 5000 мс |
| `postgresql_connection_pool_retries` | 2 |
| `postgresql_connection_attempt_timeout` | 2 с |

Нужен PostgreSQL 12 или новее. `PREWHERE` не поддерживается. Реплики источника перечисляют через `|` в адресе.

### S3 и S3Queue

| Что | Значение |
|---|---|
| Маски пути | `*`, `**`, `?`, `{a,b}`, `{1..9}` |
| Виртуальные колонки | `_path`, `_file`, `_size`, `_time`; у `S3Queue` ещё `_etag`, `_tags` |
| Повторная запись объекта | ошибка; `s3_truncate_on_insert` или `s3_create_new_file_on_insert` |
| Режимы очереди | `unordered`, `ordered`, `exclusive` |
| `loading_retries` | 10 |
| `tracked_files_limit` (`unordered`) | 1000 |

При лимите `tracked_files_limit` старые записи забываются: если файлы из префикса не удалять, увеличьте лимит.

### Изменения из PostgreSQL (CDC)

Движок базы `MaterializedPostgreSQL` делает начальный снимок и читает логическую репликацию (`wal_level = logical`). Он **экспериментальный** (включается `allow_experimental_database_materialized_postgresql`), изменения схемы не переносит. В ClickHouse Cloud его нет: там для этого есть ClickPipes.

## Подвохи

### Отсоединили одно из двух представлений

```sql
CREATE TABLE queue (id UInt32)
ENGINE = Kafka
SETTINGS kafka_broker_list = 'learn-kafka:19092',
         kafka_topic_list = 'ch_detach',
         kafka_group_name = 'ch_detach_{uuid}',
         kafka_format = 'JSONEachRow',
         kafka_flush_interval_ms = 500;

CREATE TABLE a (id UInt32) ENGINE = MergeTree ORDER BY id;
CREATE TABLE b (id UInt32) ENGINE = MergeTree ORDER BY id;
INSERT INTO queue VALUES (1);
CREATE MATERIALIZED VIEW a_mv TO a AS SELECT id FROM queue;
CREATE MATERIALIZED VIEW b_mv TO b AS SELECT id FROM queue;

-- give the background consumer a few seconds
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;

DETACH TABLE a_mv;
-- a block that is already being collected may still reach the view
SELECT sleep(3) FORMAT Null;
INSERT INTO queue VALUES (2);

-- give the background consumer a few seconds
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;

ATTACH TABLE a_mv;

-- give the background consumer a few seconds
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;

SELECT (SELECT arraySort(groupArray(id)) FROM a) AS a_ids,
       (SELECT arraySort(groupArray(id)) FROM b) AS b_ids;
```

```text
┌─a_ids─┬─b_ids─┐
│ [1]   │ [1,2] │
└───────┴───────┘
```

Пока `b_mv` было присоединено, потребление продолжалось, смещение зафиксировано, и сообщение 2 для `a` потеряно. Без паузы после `DETACH` блок, который уже набирался, ещё может попасть в отсоединяемое представление, так что результат зависит от момента.

### Прямое чтение из очереди запрещено

```python
import re

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
client.command("DROP TABLE IF EXISTS demo_queue")
client.command("CREATE TABLE demo_queue (id UInt32) ENGINE = Kafka SETTINGS "
               "kafka_broker_list = 'learn-kafka:19092', kafka_topic_list = 'ch_direct', "
               "kafka_group_name = 'ch_direct', kafka_format = 'JSONEachRow'")
try:
    client.query("SELECT * FROM demo_queue")
except Exception as error:
    print(re.search(r"\(([A-Z_]+)\)", str(error)).group(1))
client.command("DROP TABLE demo_queue")
```

```text
QUERY_NOT_ALLOWED
```

Разрешить можно настройкой `stream_like_engine_allow_direct_select`, но прочитанные так сообщения из очереди, как правило, уходят.

### ordered пропускает «опоздавший» файл

```sql
INSERT INTO FUNCTION s3('http://learn-s3:8333/lab/ordered/002.csv', 'learn', 'learn-secret', 'CSV')
SELECT 2 SETTINGS s3_truncate_on_insert = 1;

CREATE TABLE files_queue (n UInt64)
ENGINE = S3Queue('http://learn-s3:8333/lab/ordered/*.csv', 'learn', 'learn-secret', 'CSV')
SETTINGS mode = 'ordered', processing_threads_num = 1,
         polling_max_timeout_ms = 1000, polling_backoff_ms = 0;
CREATE TABLE loaded (n UInt64) ENGINE = MergeTree ORDER BY n;
CREATE MATERIALIZED VIEW files_mv TO loaded AS SELECT n FROM files_queue;

-- give the background consumer a few seconds
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;

INSERT INTO FUNCTION s3('http://learn-s3:8333/lab/ordered/001.csv', 'learn', 'learn-secret', 'CSV')
SELECT 1 SETTINGS s3_truncate_on_insert = 1;
INSERT INTO FUNCTION s3('http://learn-s3:8333/lab/ordered/003.csv', 'learn', 'learn-secret', 'CSV')
SELECT 3 SETTINGS s3_truncate_on_insert = 1;

-- give the background consumer a few seconds
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;
SELECT sleep(3) FORMAT Null;

SELECT n FROM loaded ORDER BY n;
```

```text
┌─n─┐
│ 2 │
│ 3 │
└───┘
```

Файл `001.csv` появился после обработки `002.csv` и никогда не загрузится (пример рассчитан на пустой префикс; лаборатория очищает хранилище перед запуском). С несколькими потоками наибольшее имя ведётся отдельно для частей очереди, и такой файл может как пройти, так и пропасть. Используйте `ordered` только когда имена строго растут (например, начинаются со времени).

### Объект в S3 не перезаписывается

```python
import re

import clickhouse_connect

client = clickhouse_connect.get_client(host="localhost", port=8123)
insert = ("INSERT INTO FUNCTION s3('http://learn-s3:8333/lab/once/data.csv', "
          "'learn', 'learn-secret', 'CSV') SELECT 1")
client.command(insert + " SETTINGS s3_truncate_on_insert = 1")
try:
    client.command(insert)
except Exception as error:
    print(re.search(r"\(([A-Z_]+)\)", str(error)).group(1))
```

```text
BAD_ARGUMENTS
```

Повторная задача выгрузки должна явно выбрать: перезаписать (`s3_truncate_on_insert`) или писать новый файл (`s3_create_new_file_on_insert`).

## Компромиссы и альтернативы

- Движок `Kafka` прост и не требует отдельного сервиса, но тратит ресурсы сервера и хуже наблюдаем; внешние загрузчики (Kafka Connect, свой потребитель, ClickPipes в Cloud) масштабируются отдельно.
- Чтение из источника всегда свежо и нагружает его; копия быстра и может отставать.
- `ordered` экономит Keeper, `unordered` не теряет опоздавшие файлы.
- Экспериментальный CDC удобен, но для production надёжнее выгрузка по расписанию или внешний инструмент репликации.

## Вопросы с собеседований

**1. Чем табличная функция отличается от движка таблицы?**

<details><summary>Ответ</summary>

Функция используется в одном запросе, движок создаёт постоянный объект; оба читают источник на месте.

</details>

**2. Зачем движку Kafka материализованное представление?**

<details><summary>Ответ</summary>

Движок только потребляет; представление переносит блоки в таблицу хранения.

</details>

**3. Какая семантика доставки у движка Kafka?**

<details><summary>Ответ</summary>

Фиксация после записи: возможны повторы; при потере питания без fsync возможна и потеря.

</details>

**4. Как бороться с дубликатами?**

<details><summary>Ответ</summary>

`ReplacingMergeTree` с ключом сообщения или смещением, агрегаты, устойчивые к повторам, или дедупликация при чтении.

</details>

**5. Что делать с неразбираемыми сообщениями?**

<details><summary>Ответ</summary>

`kafka_handle_error_mode = 'stream'` и отдельное представление в таблицу ошибок.

</details>

**6. Что выполняется на стороне PostgreSQL?**

<details><summary>Ответ</summary>

Простые сравнения и `IN`; соединения, агрегация, сортировка — в ClickHouse.

</details>

**7. Словарь или движок PostgreSQL для справочника?**

<details><summary>Ответ</summary>

Словарь, если читают часто и допустимо отставание; движок — если редко и нужна свежесть.

</details>

**8. Зачем S3Queue нужен Keeper?**

<details><summary>Ответ</summary>

Там хранится, какие файлы обработаны, чтобы несколько серверов не взяли один и тот же.

</details>

**9. Как изменить схему целевой таблицы конвейера?**

<details><summary>Ответ</summary>

Отсоединить все представления, изменить таблицу и представление, присоединить.

</details>

**10. Как хранить секреты подключения?**

<details><summary>Ответ</summary>

Именованные коллекции (в конфигурации или в зашифрованном хранилище) с ограничением переопределения и прав.

</details>

## Шпаргалка

| Хочу | Как |
|---|---|
| Прочитать файл в S3 | `s3(url, key, secret)` |
| Структуру источника | `DESCRIBE s3(…)` |
| Таблицу из PostgreSQL | `postgresql(host, db, table, user, password)` |
| Поток из Kafka | таблица `Kafka` + MV + `MergeTree` |
| Ошибки разбора | `kafka_handle_error_mode = 'stream'` |
| Остановить загрузку | `DETACH TABLE` всех представлений |
| Поток файлов | `S3Queue` + MV |
| Спрятать пароль | именованная коллекция |

## Связанные материалы

- [Transactional outbox](../../../postgresql/recipes/outbox/overview.ru.md)
- [Квиз](quiz.ru.md) и [упражнения](exercises.ru.md)

## Источники

- [ClickHouse: Kafka table engine](https://clickhouse.com/docs/engines/table-engines/integrations/kafka)
- [ClickHouse: PostgreSQL table engine](https://clickhouse.com/docs/engines/table-engines/integrations/postgresql)
- [ClickHouse: s3 table function](https://clickhouse.com/docs/sql-reference/table-functions/s3)
- [ClickHouse: S3Queue table engine](https://clickhouse.com/docs/engines/table-engines/integrations/s3queue)
- [ClickHouse: Named collections](https://clickhouse.com/docs/operations/named-collections)
- [ClickHouse: MaterializedPostgreSQL](https://clickhouse.com/docs/engines/database-engines/materialized-postgresql)
