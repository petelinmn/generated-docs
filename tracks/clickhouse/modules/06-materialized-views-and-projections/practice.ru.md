---
title: "Практикум: Материализованные представления и проекции"
lang: ru
track: clickhouse
kind: module
doc: practice
slug: 06-materialized-views-and-projections
part: 2
tags: [clickhouse, materialized-view, projections, aggregatingmergetree, pre-aggregation, backfill]
versions: "ClickHouse 26.8"
status: draft
updated: 2027-01-02
---

# Практикум: Материализованные представления и проекции

🌐 **Русский** · [English](practice.en.md)

Отчёт по миллиону событий ускоряется двумя способами: таблицей итогов, которую наполняет представление, и проекцией внутри самой таблицы.

> Блоки выполняются сверху вниз в одном терминале (Git Bash, Linux или WSL). Строки после `#` — комментарии, набирать их не нужно. Вывод сокращён; идентификаторы, времена и адреса на другом компьютере будут другими.

## Часть 0. Подготовка

Нужен Docker. Сервер работает в отдельном контейнере `ch-practice` без открытых портов. Функция `q` передаёт SQL из терминала в `clickhouse-client` внутри контейнера.

```bash
docker run -d --name ch-practice --ulimit nofile=262144:262144 clickhouse/clickhouse-server:26.8 >/dev/null
until docker exec ch-practice clickhouse-client -q "SELECT 1" >/dev/null 2>&1; do sleep 1; done
q() { docker exec -i ch-practice clickhouse-client --default_format PrettyCompactMonoBlock "$@"; }
q -q "SELECT version()"
```

```text
   ┌─version()─┐
1. │ 26.8.76.5 │
   └───────────┘
```

```bash
q <<'SQL'
CREATE TABLE events (ts DateTime, page LowCardinality(String), user_id UInt32) ENGINE = MergeTree ORDER BY (page, ts);
INSERT INTO events SELECT toDateTime('2026-12-01 00:00:00') + number % 259200, ['/home','/price','/docs','/blog'][1 + number % 4], cityHash64(number) % 50000 FROM numbers(1000000);
SELECT count() AS rows FROM events;
SQL
```

```text
   ┌────rows─┐
1. │ 1000000 │
   └─────────┘
```

## Часть 1. Представление — это триггер на вставку

```bash
q <<'SQL'
CREATE TABLE daily (day Date, page LowCardinality(String), users AggregateFunction(uniq, UInt32), views SimpleAggregateFunction(sum, UInt64))
ENGINE = AggregatingMergeTree ORDER BY (page, day);
CREATE MATERIALIZED VIEW daily_mv TO daily AS
SELECT toDate(ts) AS day, page, uniqState(user_id) AS users, count() AS views FROM events GROUP BY day, page;
SELECT count() AS rows_in_daily FROM daily;
INSERT INTO events VALUES ('2026-12-01 12:00:00', '/home', 1), ('2026-12-01 12:00:01', '/home', 2);
SELECT day, page, uniqMerge(users) AS users, sum(views) AS views FROM daily GROUP BY day, page;
SQL
```

```text
   ┌─rows_in_daily─┐
1. │             0 │
   └───────────────┘
   ┌────────day─┬─page──┬─users─┬─views─┐
1. │ 2026-12-01 │ /home │     2 │     2 │
   └────────────┴───────┴───────┴───────┘
```

**Проверка:** старый миллион строк в итоги не попал: представление видит только новые вставки.

## Часть 2. Заполнение истории

Тот же запрос выполняется один раз вручную для старых данных.

```bash
q <<'SQL'
TRUNCATE TABLE daily;
INSERT INTO daily SELECT toDate(ts) AS day, page, uniqState(user_id), count() FROM events GROUP BY day, page;
SELECT page, uniqMerge(users) AS users, sum(views) AS views FROM daily GROUP BY page ORDER BY page;
SELECT page, uniq(user_id) AS users, count() AS views FROM events GROUP BY page ORDER BY page;
SQL
```

```text
   ┌─page───┬─users─┬──views─┐
1. │ /blog  │ 49704 │ 250000 │
2. │ /docs  │ 49652 │ 250000 │
3. │ /home  │ 49690 │ 250002 │
4. │ /price │ 49643 │ 250000 │
   └────────┴───────┴────────┘
   ┌─page───┬─users─┬──views─┐
1. │ /blog  │ 49704 │ 250000 │
2. │ /docs  │ 49652 │ 250000 │
3. │ /home  │ 49690 │ 250002 │
4. │ /price │ 49643 │ 250000 │
   └────────┴───────┴────────┘
```

**Проверка:** итоги совпали с расчётом по исходной таблице. На рабочей системе историю заполняют до момента создания представления, иначе часть вставок посчитается дважды.

## Часть 3. Сколько строк читается

```bash
q <<'SQL'
SELECT page, uniq(user_id) FROM events GROUP BY page FORMAT Null SETTINGS log_comment = 'from events';
SELECT page, uniqMerge(users) FROM daily GROUP BY page FORMAT Null SETTINGS log_comment = 'from daily';
SYSTEM FLUSH LOGS;
SELECT log_comment, read_rows, formatReadableSize(read_bytes) AS read FROM system.query_log WHERE type = 'QueryFinish' AND log_comment != '' ORDER BY read_rows;
SQL
```

```text
   ┌─log_comment─┬─read_rows─┬─read─────┐
1. │ from daily  │        12 │ 1.10 KiB │
2. │ from events │   1000002 │ 4.77 MiB │
   └─────────────┴───────────┴──────────┘
```

## Часть 4. Проекция

Таблица упорядочена по странице, поэтому поиск пользователя читает её целиком. Проекция хранит вторую копию в другом порядке.

```bash
q <<'SQL'
SELECT 'before' AS state, sum(rows) AS rows FROM (EXPLAIN ESTIMATE SELECT * FROM events WHERE user_id = 42);
ALTER TABLE events ADD PROJECTION by_user (SELECT * ORDER BY user_id);
ALTER TABLE events MATERIALIZE PROJECTION by_user SETTINGS mutations_sync = 2;
SELECT count() AS found FROM events WHERE user_id = 42 SETTINGS log_comment = 'projection';
SYSTEM FLUSH LOGS;
SELECT read_rows, projections FROM system.query_log WHERE type = 'QueryFinish' AND log_comment = 'projection';
SELECT formatReadableSize(sum(bytes_on_disk)) AS table_with_projection FROM system.parts WHERE active AND table = 'events';
SELECT formatReadableSize(sum(bytes_on_disk)) AS projection FROM system.projection_parts WHERE active AND table = 'events';
SQL
```

```text
   ┌─state──┬────rows─┐
1. │ before │ 1000000 │
   └────────┴─────────┘
   ┌─found─┐
1. │    17 │
   └───────┘
   ┌─read_rows─┬─projections────────────────┐
1. │      8192 │ ['default.events.by_user'] │
   └───────────┴────────────────────────────┘
   ┌─table_with_projection─┐
1. │ 9.29 MiB              │
   └───────────────────────┘
   ┌─projection─┐
1. │ 4.53 MiB   │
   └────────────┘
```

**Проверка:** запрос сам выбрал проекцию и прочитал тысячи строк вместо миллиона; плата — место на диске.

## Убрать за собой

```bash
docker rm -f -v ch-practice
```

```text
ch-practice
```

## Связанные материалы

- [Обзор](overview.ru.md)
- [Базовая теория](basics.ru.md)
- [Продвинутая теория](advanced.ru.md)
- [Экспертная теория](expert.ru.md)
- [Упражнения](exercises.ru.md)
