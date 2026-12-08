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
updated: 2026-12-08
---

# Партиции, TTL и хранение: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [MergeTree: части и слияния](../03-mergetree-and-primary-key/basics.ru.md) · **Время:** ~1 ч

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

## Связанные материалы

- Дальше: [продвинутая теория](advanced.ru.md)
- [Изменения и удаления](../08-updates-deletes-and-engines/basics.ru.md)

## Источники

- [ClickHouse: Table partitions](https://clickhouse.com/docs/partitions)
- [ClickHouse: Manipulating partitions and parts](https://clickhouse.com/docs/sql-reference/statements/alter/partition)
- [ClickHouse: Managing data with TTL](https://clickhouse.com/docs/guides/developer/ttl)
