---
title: "Партиции, TTL и хранение: базовая теория"
lang: ru
track: clickhouse
kind: module
doc: basics
slug: 09-partitioning-ttl-and-storage
part: 2
tags: [clickhouse, partitioning, ttl, storage-tiers, object-storage, data-retention]
versions: "ClickHouse 26.8 LTS; clickhouse-connect 1.14"
status: draft
updated: 2026-12-24
---

# Партиции, TTL и хранение: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [MergeTree: части и слияния](../03-mergetree-and-primary-key/basics.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В [модуле 08](../08-updates-deletes-and-engines/basics.ru.md) старые данные удалялись через `DROP PARTITION`. Модуль объясняет, как задать партиции и срок жизни данных. К концу модуля читатель умеет:

- выбирать выражение `PARTITION BY` и понимать, для чего партиции нужны;
- выполнять `DETACH`, `ATTACH`, `DROP` для партиции;
- задавать TTL для строк и столбцов.

## Модель: партиция — единица управления данными

**Партиция** (partition) — группа частей с одним значением выражения `PARTITION BY` (обычно месяц). Части разных партиций не сливаются, а операции над партицией (`DROP`, `DETACH`) работают с целыми файлами и поэтому быстры. Аналогия — папки по месяцам в архиве: убрать месяц — вынуть папку, не перебирая документы. Партиции — это инструмент **управления** данными, а не ускорения запросов: быстрый поиск обеспечивает `ORDER BY`. **TTL** (time to live) — правило, по которому данные удаляются или обнуляются по истечении срока; срабатывает при слияниях.

```mermaid
flowchart LR
  I["insert"] --> P1["partition 202610"]
  I --> P2["partition 202611"]
  I --> P3["partition 202612"]
  P1 -->|"DROP PARTITION 202610"| X["removed whole"]
```

## Подготовка

Нужен сервер ClickHouse 26.8 и `clickhouse-client` из [обзора трека](../../overview.ru.md). Примеры выполняются в отдельной базе, блоки одного документа идут по порядку и используют ранее созданные таблицы.

## Что такое партиция

`PARTITION BY` задаёт выражение. Строки с разными значениями всегда попадают в разные части, и эти части никогда не сливаются между собой.

```sql
CREATE TABLE logs (ts DateTime('UTC'), level LowCardinality(String), msg String)
ENGINE = MergeTree
PARTITION BY toYYYYMM(ts)
ORDER BY (level, ts);

INSERT INTO logs VALUES
    ('2026-10-05 10:00:00', 'info', 'a'), ('2026-11-05 10:00:00', 'error', 'b'),
    ('2026-12-05 10:00:00', 'info', 'c');

SELECT partition, sum(rows) AS rows
FROM system.parts
WHERE database = currentDatabase() AND table = 'logs' AND active
GROUP BY partition
ORDER BY partition;
```

```text
┌─partition─┬─rows─┐
│ 202610    │    1 │
│ 202611    │    1 │
│ 202612    │    1 │
└───────────┴──────┘
```

Партиции не нужно создавать заранее — они появляются при вставке. Если `PARTITION BY` не задан, вся таблица — одна партиция.

## Удалить, отсоединить, вернуть

Операции над партицией работают с файлами целиком и потому быстрые.

```sql
ALTER TABLE logs DETACH PARTITION 202610;
SELECT count() AS visible FROM logs;
SELECT partition_id, name FROM system.detached_parts
WHERE database = currentDatabase() AND table = 'logs';

ALTER TABLE logs ATTACH PARTITION 202610;
SELECT count() AS visible FROM logs;

ALTER TABLE logs DROP PARTITION 202610;
SELECT count() AS visible FROM logs;
```

```text
┌─visible─┐
│       2 │
└─────────┘
┌─partition_id─┬─name─────────┐
│ 202610       │ 202610_1_1_0 │
└──────────────┴──────────────┘
┌─visible─┐
│       3 │
└─────────┘
┌─visible─┐
│       2 │
└─────────┘
```

`DETACH` убирает данные из таблицы, но оставляет на диске в папке `detached`; `DROP` удаляет их.

## TTL: данные сами стареют

**TTL (time to live)** — правило «когда строка устаревает». Выражение должно давать дату или время.

```sql
CREATE TABLE sessions (started DateTime('UTC'), user_id UInt32)
ENGINE = MergeTree ORDER BY started
TTL started + INTERVAL 30 DAY;

INSERT INTO sessions VALUES ('2020-01-01 00:00:00', 1);
INSERT INTO sessions VALUES ('2100-01-01 00:00:00', 2);

OPTIMIZE TABLE sessions FINAL;
SELECT user_id FROM sessions;
```

```text
┌─user_id─┐
│       2 │
└─────────┘
```

Просроченные строки удаляются **при слиянии**. Здесь слияние запущено вручную, чтобы увидеть результат сразу; в обычной работе оно произойдёт само, но позже.

## Ошибки новичка

- Партиционировать по дню и часу «чтобы было быстрее».
- Партиционировать по `user_id`: тысячи мелких частей.
- Ждать, что TTL удалит строку точно в срок, и не фильтровать по времени в запросе.
- Путать `DETACH` и `DROP`.

## Сценарий: партиции по месяцам и ошибка избыточного партиционирования

Таблица `logs` на миллион строк разбита по месяцам. `EXPLAIN ESTIMATE` показывает, сколько частей читает запрос с условием по времени и без него. Затем таблица с `PARTITION BY user_id` не принимает вставку, а колоночный TTL очищает устаревший IP-адрес.

```sql
CREATE TABLE logs (ts DateTime, level LowCardinality(String), n UInt32)
ENGINE = MergeTree PARTITION BY toYYYYMM(ts) ORDER BY (level, ts);

INSERT INTO logs SELECT toDateTime('2026-10-01 00:00:00') + number * 7, ['info', 'warn', 'error'][1 + number % 3], number FROM numbers(1000000);

SELECT partition, sum(rows) AS rows, count() AS parts, formatReadableSize(sum(bytes_on_disk)) AS size
FROM system.parts
WHERE database = 'learn09' AND table = 'logs' AND active
GROUP BY partition
ORDER BY partition;

SELECT parts, rows FROM (EXPLAIN ESTIMATE SELECT count() FROM logs WHERE ts >= '2026-11-10' AND ts < '2026-11-20');

SELECT parts, rows FROM (EXPLAIN ESTIMATE SELECT count() FROM logs WHERE level = 'error');

CREATE TABLE per_user (user_id UInt32, v UInt8) ENGINE = MergeTree PARTITION BY user_id ORDER BY v;

INSERT INTO per_user SELECT number % 1000, 1 FROM numbers(100000);

SELECT value AS limit_partitions_per_insert FROM system.settings WHERE name = 'max_partitions_per_insert_block';

CREATE TABLE sessions (started DateTime, user_id UInt32, ip String TTL started + INTERVAL 30 DAY)
ENGINE = MergeTree ORDER BY started;

INSERT INTO sessions VALUES ('2020-01-01 00:00:00', 1, '10.0.0.1'), (now(), 2, '10.0.0.2');

OPTIMIZE TABLE sessions FINAL;

SELECT user_id, ip FROM sessions ORDER BY user_id;
```

```text
CREATE TABLE logs (ts DateTime, level LowCardinality(String), n UInt32)
ENGINE = MergeTree PARTITION BY toYYYYMM(ts) ORDER BY (level, ts);

INSERT INTO logs SELECT toDateTime('2026-10-01 00:00:00') + number * 7, ['info', 'warn', 'error'][1 + number % 3], number FROM numbers(1000000);

SELECT partition, sum(rows) AS rows, count() AS parts, formatReadableSize(sum(bytes_on_disk)) AS size
FROM system.parts
WHERE database = 'learn09' AND table = 'logs' AND active
GROUP BY partition
ORDER BY partition;
   ┌─partition─┬───rows─┬─parts─┬─size─────┐
1. │ 202610    │ 382629 │     1 │ 2.94 MiB │
2. │ 202611    │ 370286 │     1 │ 2.85 MiB │
3. │ 202612    │ 247085 │     1 │ 1.90 MiB │
   └───────────┴────────┴───────┴──────────┘

SELECT parts, rows FROM (EXPLAIN ESTIMATE SELECT count() FROM logs WHERE ts >= '2026-11-10' AND ts < '2026-11-20');
   ┌─parts─┬──rows─┐
1. │     1 │ 65536 │
   └───────┴───────┘

SELECT parts, rows FROM (EXPLAIN ESTIMATE SELECT count() FROM logs WHERE level = 'error');
   ┌─parts─┬──rows─┐
1. │     3 │ 24576 │
   └───────┴───────┘

CREATE TABLE per_user (user_id UInt32, v UInt8) ENGINE = MergeTree PARTITION BY user_id ORDER BY v;

INSERT INTO per_user SELECT number % 1000, 1 FROM numbers(100000);
Code: 252. DB::Exception: Too many partitions for single INSERT block (more than 100). The limit is controlled by 'max_partitions_per_insert_block' setting. Large number of partitions is a common misconception. It will lead to severe negative performance impact, including slow server startup, slow INSERT queries and slow SELECT queries. Recommended total number of partitions for a table is under 1000..10000. Please note, that partitioning is not intended to speed up SELECT queries (ORDER BY key is sufficient to make range queries fast). Partitions are intended for data manipulation (DROP PARTITION, etc).. (TOO_MANY_PARTS)

SELECT value AS limit_partitions_per_insert FROM system.settings WHERE name = 'max_partitions_per_insert_block';
   ┌─limit_partitions_per_insert─┐
1. │ 100                         │
   └─────────────────────────────┘

CREATE TABLE sessions (started DateTime, user_id UInt32, ip String TTL started + INTERVAL 30 DAY)
ENGINE = MergeTree ORDER BY started;

INSERT INTO sessions VALUES ('2020-01-01 00:00:00', 1, '10.0.0.1'), (now(), 2, '10.0.0.2');

OPTIMIZE TABLE sessions FINAL;

SELECT user_id, ip FROM sessions ORDER BY user_id;
   ┌─user_id─┬─ip───────┐
1. │       1 │          │
2. │       2 │ 10.0.0.2 │
   └─────────┴──────────┘
```

### Разбор

- Миллион строк распался на три партиции (`202610`, `202611`, `202612`), по одной части в каждой: части разных партиций никогда не сливаются.
- Запрос по диапазону 10–20 ноября читает одну часть и 65 536 строк: остальные партиции отброшены по условию. Запрос по `level = 'error'` не привязан к партиции, поэтому читает три части, но немного строк благодаря первичному ключу `(level, ts)`.
- Партиционирование по `user_id` дало 1000 партиций в одном блоке, а лимит `max_partitions_per_insert_block` — 100: вставка отвергнута с `TOO_MANY_PARTS`, и сообщение сервера напоминает, что партиции нужны для управления данными (`DROP PARTITION`), а не для ускорения запросов.
- Колоночный TTL `ip … TTL started + INTERVAL 30 DAY` после слияния (`OPTIMIZE … FINAL`) очистил `ip` у строки 2020 года (значение по умолчанию — пустая строка), а строка осталась: TTL столбца не удаляет строку.

## Когда что использовать

| Задача | Подходит | Не подходит, лучше |
|---|---|---|
| удалять данные целыми месяцами | `PARTITION BY toYYYYMM(ts)` и `DROP PARTITION` | `DELETE` по дате |
| срок хранения данных | TTL строки | периодический скрипт удаления |
| очистить персональные поля, но сохранить строку | TTL столбца | удалить всю строку |
| ускорить выборки по дате | первичный ключ с датой в `ORDER BY` | сотни партиций |
| много арендаторов | `ORDER BY tenant_id` | `PARTITION BY tenant_id` с тысячами значений |

Сравнение с аналогами: В [PostgreSQL](../../../postgresql/overview.ru.md) партиционирование прежде всего ускоряет запросы за счёт отсечения и упрощает обслуживание; в ClickHouse оно служит управлению данными, а скорость даёт ключ. В [MongoDB](../../../mongodb/overview.ru.md) срок жизни задаётся TTL-индексом, который удаляет документы фоновым процессом; в ClickHouse TTL применяется при слияниях и поэтому не мгновенен.

## Попробуйте сами

1. Что произойдёт при `PARTITION BY user_id` и вставке данных с 1000 разных `user_id`?
2. Удаляет ли TTL строки в момент истечения срока?
3. Чем `DETACH PARTITION` отличается от `DROP PARTITION`?

<details>
<summary>Ответы</summary>

1. Вставка отклонена: больше 100 партиций в блоке (`TOO_MANY_PARTS`, сценарий).
2. Нет: данные удаляются при слиянии; для проверки слияние можно запустить `OPTIMIZE … FINAL` (раздел «TTL»).
3. `DETACH` убирает данные из таблицы, но оставляет на диске, `ATTACH` вернёт их; `DROP` удаляет (раздел «DETACH, ATTACH, DROP»).

</details>

## Итоги

- Партиция — группа частей с одним значением выражения; их части не сливаются между собой.
- Партиции служат управлению данными, ускорение даёт `ORDER BY`.
- Месяц — типичный размер партиции; сотни и тысячи партиций вредны.
- `DROP PARTITION` удаляет период без перезаписи, `DETACH` оставляет данные на диске.
- TTL срабатывает при слияниях и может очищать столбец или удалять строки.

**Дальше:** как проверять и ускорять сами запросы — в [модуле 10](../10-query-performance/basics.ru.md).

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Изменения и удаления](../08-updates-deletes-and-engines/basics.ru.md)

## Источники

- [ClickHouse: Table partitions](https://clickhouse.com/docs/partitions)
- [ClickHouse: Manipulating partitions and parts](https://clickhouse.com/docs/sql-reference/statements/alter/partition)
- [ClickHouse: Managing data with TTL](https://clickhouse.com/docs/guides/developer/ttl)
