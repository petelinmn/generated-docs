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
updated: 2026-12-24
---

# Интеграции: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [материализованные представления](../06-materialized-views-and-projections/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В [модуле 05](../05-inserting-data/basics.ru.md) данные попадали в ClickHouse вставкой, а в [модуле 06](../06-materialized-views-and-projections/basics.ru.md) материализованные представления переносили строки между таблицами. Теперь источниками и приёмниками становятся внешние системы: файлы, объектное хранилище, PostgreSQL, Kafka. К концу модуля читатель умеет:

- читать и писать файлы и объекты через табличные функции;
- соединять таблицу ClickHouse с таблицей PostgreSQL;
- построить конвейер из Kafka в `MergeTree` с помощью движка `Kafka` и представления.

## Модель: внешняя система как таблица

**Табличная функция** (table function) подставляется в `FROM` вместо таблицы: `file()`, `s3()`, `postgresql()`, `url()` читают внешний источник так, будто это таблица, а `INSERT INTO FUNCTION` пишет в него. Аналогия — розетка-переходник: прибор остаётся прежним, меняется источник питания. **Движок-интеграция** (например, `Kafka`) делает источник постоянной таблицей. Конвейер из Kafka состоит из трёх объектов: таблицы с движком `Kafka` (потребитель), таблицы `MergeTree` (хранилище) и материализованного представления между ними — в той самой роли триггера на вставку из [модуля 06](../06-materialized-views-and-projections/basics.ru.md).

```mermaid
flowchart LR
  K["Kafka topic"] --> Q["table ENGINE = Kafka"]
  Q --> V["materialized view"]
  V --> M["MergeTree table"]
  F["file / s3 / postgresql()"] -.->|"table function in FROM"| M
```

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

## Сценарий: Parquet-файл и таблица PostgreSQL как источники

Заказы `orders` выгружаются в файл Parquet и читаются обратно, а справочник клиентов берётся из PostgreSQL через табличную функцию `postgresql()` и соединяется с локальной таблицей. Итог записывается в PostgreSQL. Сервер PostgreSQL в примере — контейнер `learn-pgrw` с паролем, заменённым на `<password>`.

```text
CREATE TABLE orders (id UInt32, customer_id Int32, amount Decimal(12, 2)) ENGINE = MergeTree ORDER BY id;

INSERT INTO orders VALUES (1, 1, 10), (2, 2, 20), (3, 1, 30), (4, 3, 5), (5, 9, 7);

INSERT INTO FUNCTION file('c13/orders.parquet', 'Parquet') SELECT * FROM orders SETTINGS engine_file_truncate_on_insert = 1;

DESCRIBE file('c13/orders.parquet') FORMAT TSVRaw;
   ┌─name────────┬─type───────────┬─default_type─┬─default_expression─┬─comment─┬─codec_expression─┬─ttl_expression─┐
1. │ id          │ UInt32         │              │                    │         │                  │                │
2. │ customer_id │ Int32          │              │                    │         │                  │                │
3. │ amount      │ Decimal(12, 2) │              │                    │         │                  │                │
   └─────────────┴────────────────┴──────────────┴────────────────────┴─────────┴──────────────────┴────────────────┘

SELECT customer_id, sum(amount) AS total FROM file('c13/orders.parquet') GROUP BY customer_id ORDER BY customer_id;
   ┌─customer_id─┬─total─┐
1. │           1 │    40 │
2. │           2 │    20 │
3. │           3 │     5 │
4. │           9 │     7 │
   └─────────────┴───────┘

SELECT name, city FROM postgresql('learn-pgrw:5432', 'postgres', 'ch_customers', 'postgres', '<password>') ORDER BY id;
   ┌─name─┬─city─┐
1. │ Ann  │ Oslo │
2. │ Bob  │ Rome │
3. │ Eve  │ ᴺᵁᴸᴸ │
   └──────┴──────┘

SELECT ifNull(c.city, 'unknown') AS city, sum(o.amount) AS total
FROM orders AS o
LEFT JOIN postgresql('learn-pgrw:5432', 'postgres', 'ch_customers', 'postgres', '<password>') AS c ON c.id = o.customer_id
GROUP BY city
ORDER BY city;
   ┌─city────┬─total─┐
1. │ Oslo    │    40 │
2. │ Rome    │    20 │
3. │ unknown │    12 │
   └─────────┴───────┘

INSERT INTO FUNCTION postgresql('learn-pgrw:5432', 'postgres', 'ch_city_totals', 'postgres', '<password>')
SELECT ifNull(c.city, 'unknown') AS city, sum(o.amount) AS total
FROM orders AS o
LEFT JOIN postgresql('learn-pgrw:5432', 'postgres', 'ch_customers', 'postgres', '<password>') AS c ON c.id = o.customer_id
GROUP BY city;
Code: 1001. DB::Exception: pqxx::unique_violation: Failure during '[END COPY]': ERROR:  duplicate key value violates unique constraint "ch_city_totals_pkey"
DETAIL:  Key (city)=(unknown) already exists.
CONTEXT:  COPY ch_city_totals, line 1
. (STD_EXCEPTION)
SELECT ifNull(c.city, 'unknown') AS city, sum(o.amount) AS total
FROM orders AS o
LEFT JOIN postgresql('learn-pgrw:5432', 'postgres', 'ch_customers', 'postgres', '<password>') AS c ON c.id = o.customer_id
GROUP BY city;)

SELECT * FROM postgresql('learn-pgrw:5432', 'postgres', 'ch_city_totals', 'postgres', '<password>') ORDER BY city;
   ┌─city────┬─total─┐
1. │ Oslo    │    40 │
2. │ Rome    │    20 │
3. │ unknown │    12 │
   └─────────┴───────┘
```

### Разбор

- Файл Parquet хранит схему: `DESCRIBE` показывает исходные типы (`UInt32`, `Int32`, `Decimal(12, 2)`), тогда как из CSV типы выводятся заново (`Nullable(Int64)`). Поэтому для обмена между системами выбирают Parquet, а не CSV.
- Запрос к файлу выглядит как запрос к таблице: суммы по `customer_id` совпадают с суммами по исходной таблице.
- `postgresql()` читает внешнюю таблицу по сети при каждом запросе. Столбец `city`, допускающий `NULL` в PostgreSQL, приходит как `Nullable(String)` — у Eve значение `ᴺᵁᴸᴸ`.
- В `LEFT JOIN` заказ клиента 9, которого нет в справочнике, и заказ Eve с пустым городом одинаково попали в `unknown`: 5 + 7 = 12. Для `Nullable`-столбца несовпадение даёт `NULL`, а не значение по умолчанию.
- `INSERT INTO FUNCTION postgresql(…)` записал агрегат в таблицу PostgreSQL, и обратное чтение вернуло те же три строки.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| разовая загрузка файла или выгрузка | `file()`, `s3()` с форматом Parquet | цикл вставок из скрипта |
| обмен с другими системами | Parquet с типами | CSV: типы выводятся заново |
| обогащение справочником из PostgreSQL | `postgresql()` или словарь | `JOIN` с `postgresql()` в каждом горячем запросе |
| поток событий | `Kafka` + представление + `MergeTree` | опрос брокера скриптом |
| точечные чтения из внешней базы | оставить в источнике | копировать всё в ClickHouse |

Сравнение с аналогами: Конвейер Kafka → ClickHouse встроен в сервер, тогда как для [OpenSearch](../../../opensearch/overview.ru.md) обычно ставят отдельный коннектор. Чтение файлов и объектов напрямую сближает ClickHouse с запросами к озеру данных. Для [PostgreSQL](../../../postgresql/overview.ru.md) аналогом служат внешние таблицы (foreign data wrappers); `postgresql()` в ClickHouse не кэширует данные и ходит по сети при каждом запросе, поэтому горячие справочники переносят в словарь (модуль 07) или локальную таблицу.

> ⚠️ Проверить: разделы про S3 и Kafka проверялись на учебном стенде `labs/` и в этом сеансе заново не запускались; сценарий ниже выполнен с файлом Parquet и PostgreSQL.

## Попробуйте сами

1. Чем Parquet лучше CSV для обмена данными?
2. Что делать, если запросы к `postgresql()` в отчёте слишком медленные?
3. Почему данные читают из таблицы `MergeTree`, а не из таблицы с движком `Kafka`?

<details>
<summary>Ответы</summary>

1. Parquet хранит схему и типы, CSV — только текст (сценарий).
2. Загрузить справочник в словарь или локальную таблицу: `postgresql()` обращается к внешней базе при каждом запросе (модуль 07).
3. Прочитанные из очереди сообщения повторно не выдаются: потребитель отдаёт их представлению, а хранилищем служит `MergeTree` (раздел «Первый конвейер из Kafka»).

</details>

## Итоги

- Табличные функции подключают файлы, S3, PostgreSQL и другие источники прямо в `FROM`.
- `INSERT INTO FUNCTION` записывает результат запроса во внешний приёмник.
- Parquet сохраняет типы, CSV — нет.
- Конвейер из Kafka — это три объекта: `Kafka`-таблица, представление и `MergeTree`.
- `postgresql()` читает по сети при каждом запросе; частые справочники кладут в словарь.

**Дальше:** на этом базовый уровень трека закончен: следующий шаг — [продвинутая теория](advanced.ru.md) по этим же темам.

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Kafka: producer и consumer](../../../kafka/modules/02-producers/overview.ru.md)

## Источники

- [ClickHouse: s3 table function](https://clickhouse.com/docs/sql-reference/table-functions/s3)
- [ClickHouse: postgresql table function](https://clickhouse.com/docs/sql-reference/table-functions/postgresql)
- [ClickHouse: Kafka table engine](https://clickhouse.com/docs/engines/table-engines/integrations/kafka)
