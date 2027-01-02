---
title: "Практикум: MergeTree и первичный ключ"
lang: ru
track: clickhouse
kind: module
doc: practice
slug: 03-mergetree-and-primary-key
part: 1
tags: [clickhouse, mergetree, primary-key, sparse-index, partitioning, lsm-tree]
versions: "ClickHouse 26.8"
status: draft
updated: 2027-01-02
---

# Практикум: MergeTree и первичный ключ

🌐 **Русский** · [English](practice.en.md)

Каждая вставка создаёт часть, фоновое слияние собирает части, а первичный ключ решает, сколько строк придётся прочитать. Всё это видно в системных таблицах.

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

## Часть 1. Части

```bash
q <<'SQL'
CREATE TABLE hits (ts DateTime, site LowCardinality(String), user_id UInt32, url String) ENGINE = MergeTree ORDER BY (site, ts);
SYSTEM STOP MERGES hits;
INSERT INTO hits VALUES ('2026-12-01 10:00:00', 'b', 1, '/x');
INSERT INTO hits VALUES ('2026-12-01 09:00:00', 'a', 2, '/y');
INSERT INTO hits VALUES ('2026-12-01 08:00:00', 'b', 3, '/z');
SELECT name, rows, level FROM system.parts WHERE table = 'hits' AND active ORDER BY name;
SQL
docker exec ch-practice sh -c 'ls /var/lib/clickhouse/data/default/hits/ | sort'
```

```text
   ┌─name──────┬─rows─┬─level─┐
1. │ all_1_1_0 │    1 │     0 │
2. │ all_2_2_0 │    1 │     0 │
3. │ all_3_3_0 │    1 │     0 │
   └───────────┴──────┴───────┘
all_1_1_0
all_2_2_0
all_3_3_0
detached
format_version.txt
```

**Проверка:** три вставки — три части, и каждая из них — папка на диске.

## Часть 2. Слияние

```bash
q <<'SQL'
SYSTEM START MERGES hits;
OPTIMIZE TABLE hits FINAL;
SELECT name, rows, level FROM system.parts WHERE table = 'hits' AND active;
SELECT * FROM hits;
SQL
```

```text
   ┌─name──────┬─rows─┬─level─┐
1. │ all_1_3_1 │    3 │     1 │
   └───────────┴──────┴───────┘
   ┌──────────────────ts─┬─site─┬─user_id─┬─url─┐
1. │ 2026-12-01 09:00:00 │ a    │       2 │ /y  │
2. │ 2026-12-01 08:00:00 │ b    │       3 │ /z  │
3. │ 2026-12-01 10:00:00 │ b    │       1 │ /x  │
   └─────────────────────┴──────┴─────────┴─────┘
```

**Проверка:** осталась одна часть уровня 1, строки в ней лежат в порядке `(site, ts)`, а не в порядке вставки.

## Часть 3. Разреженный индекс

```bash
q <<'SQL'
INSERT INTO hits SELECT toDateTime('2026-12-01 00:00:00') + number, ['a','b','c','d','e'][1 + number % 5], cityHash64(number) % 10000, concat('/p', toString(number % 100)) FROM numbers(2000000);
OPTIMIZE TABLE hits FINAL;
SELECT rows, marks, formatReadableSize(primary_key_size) AS key_on_disk FROM system.parts WHERE table = 'hits' AND active;
SQL
```

```text
   ┌────rows─┬─marks─┬─key_on_disk─┐
1. │ 2000003 │   246 │ 517.00 B    │
   └─────────┴───────┴─────────────┘
```

На две миллиона строк хранится всего пара сотен меток — по одной на гранулу в 8192 строки.

## Часть 4. Какой фильтр помогает

```bash
q <<'SQL'
SELECT 'site and ts' AS filter, rows, marks FROM (EXPLAIN ESTIMATE SELECT count() FROM hits WHERE site = 'c' AND ts < '2026-12-02 00:00:00')
UNION ALL SELECT 'site', rows, marks FROM (EXPLAIN ESTIMATE SELECT count() FROM hits WHERE site = 'c' AND user_id > 0)
UNION ALL SELECT 'ts only', rows, marks FROM (EXPLAIN ESTIMATE SELECT count() FROM hits WHERE ts < '2026-12-02 00:00:00' AND user_id > 0)
UNION ALL SELECT 'user_id only', rows, marks FROM (EXPLAIN ESTIMATE SELECT count() FROM hits WHERE user_id = 42)
ORDER BY marks;
SQL
```

```text
   ┌─filter───────┬────rows─┬─marks─┐
1. │ site and ts  │   16384 │     2 │
2. │ site         │  409600 │    50 │
3. │ ts only      │  122880 │    15 │
4. │ user_id only │ 2000003 │   245 │
   └──────────────┴─────────┴───────┘
```

**Проверка:** фильтр по началу ключа читает малую часть таблицы, по `user_id` — всю. Фильтр только по `ts` тоже помогает: значений `site` мало, и внутри каждого строки упорядочены по времени.

## Часть 5. Другой порядок ключа

```bash
q <<'SQL'
CREATE TABLE hits_bad ENGINE = MergeTree ORDER BY (user_id, ts) AS SELECT * FROM hits;
OPTIMIZE TABLE hits_bad FINAL;
SELECT table, formatReadableSize(sum(bytes_on_disk)) AS size FROM system.parts WHERE active AND table IN ('hits', 'hits_bad') GROUP BY table;
SELECT rows, marks FROM (EXPLAIN ESTIMATE SELECT count() FROM hits_bad WHERE site = 'c' AND user_id >= 0);
SQL
```

```text
   ┌─table────┬─size──────┐
1. │ hits_bad │ 13.85 MiB │
2. │ hits     │ 15.31 MiB │
   └──────────┴───────────┘
   ┌────rows─┬─marks─┐
1. │ 2000003 │   245 │
   └─────────┴───────┘
```

**Проверка:** с ключом `(user_id, ts)` таблица даже немного меньше, но отчёт по сайту читает её целиком. Ключ выбирают по фильтрам частых запросов, а размер смотрят во вторую очередь.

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
