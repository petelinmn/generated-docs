---
title: "Практикум: Основы ClickHouse"
lang: ru
track: clickhouse
kind: module
doc: practice
slug: 01-clickhouse-basics
part: 1
tags: [clickhouse, olap, columnar-storage, sql, async-insert, aggregations]
versions: "ClickHouse 26.8"
status: draft
updated: 2027-01-02
---

# Практикум: Основы ClickHouse

🌐 **Русский** · [English](practice.en.md)

От пустого терминала до первого отчёта на миллионе строк: таблица, вставка, запрос, HTTP и файлы столбцов на диске.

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

## Часть 1. Первая таблица

```bash
q <<'SQL'
CREATE TABLE visits (day Date, page String, user_id UInt32, seconds UInt16, note String)
ENGINE = MergeTree ORDER BY (page, day);
INSERT INTO visits VALUES
    ('2026-12-01', '/home', 1, 30, ''), ('2026-12-01', '/home', 2, 10, ''),
    ('2026-12-01', '/price', 1, 95, ''), ('2026-12-02', '/home', 1, 5, '');
SELECT page, count() AS visits, uniqExact(user_id) AS users, sum(seconds) AS seconds
FROM visits GROUP BY page ORDER BY page;
SQL
```

```text
   ┌─page───┬─visits─┬─users─┬─seconds─┐
1. │ /home  │      3 │     2 │      45 │
2. │ /price │      1 │     1 │      95 │
   └────────┴────────┴───────┴─────────┘
```

**Проверка:** две страницы, у `/home` три посещения двух пользователей.

## Часть 2. Миллион строк

Данные создаёт сам сервер функцией `numbers`, файл не нужен.

```bash
q <<'SQL'
INSERT INTO visits
SELECT toDate('2026-12-01') + number % 30, ['/home', '/price', '/docs', '/blog'][1 + number % 4],
       cityHash64(number) % 50000, number % 300, toString(cityHash64(number, 1))
FROM numbers(1000000);
SELECT page, count() AS visits, uniq(user_id) AS users, round(avg(seconds), 1) AS avg_seconds
FROM visits GROUP BY page ORDER BY visits DESC;
SQL
q --time -q "SELECT sum(seconds) FROM visits FORMAT Null"       # the time in seconds
```

```text
   ┌─page───┬─visits─┬─users─┬─avg_seconds─┐
1. │ /home  │ 250003 │ 49690 │         148 │
2. │ /price │ 250001 │ 49643 │         149 │
3. │ /blog  │ 250000 │ 49704 │         151 │
4. │ /docs  │ 250000 │ 49652 │         150 │
   └────────┴────────┴───────┴─────────────┘
0.007
```

**Проверка:** отчёт по миллиону строк занял сотые доли секунды.

## Часть 3. Столбцы на диске

Размер каждого столбца виден в системной таблице. Отчёт по `seconds` не читает тяжёлый столбец `note`.

```bash
q <<'SQL'
SELECT name, formatReadableSize(data_uncompressed_bytes) AS raw, formatReadableSize(data_compressed_bytes) AS on_disk
FROM system.columns WHERE database = 'default' AND table = 'visits' ORDER BY data_compressed_bytes DESC;
SELECT sum(seconds) FROM visits FORMAT Null SETTINGS log_comment = 'one column';
SELECT * FROM visits FORMAT Null SETTINGS log_comment = 'all columns';
SYSTEM FLUSH LOGS;
SELECT log_comment, read_rows, formatReadableSize(read_bytes) AS read FROM system.query_log
WHERE type = 'QueryFinish' AND log_comment != '' ORDER BY read_bytes;
SQL
```

```text
   ┌─name────┬─raw───────┬─on_disk───┐
1. │ note    │ 26.13 MiB │ 19.24 MiB │
2. │ user_id │ 3.81 MiB  │ 3.70 MiB  │
3. │ page    │ 12.64 MiB │ 57.87 KiB │
4. │ seconds │ 1.91 MiB  │ 9.76 KiB  │
5. │ day     │ 1.91 MiB  │ 9.01 KiB  │
   └─────────┴───────────┴───────────┘
   ┌─log_comment─┬─read_rows─┬─read──────┐
1. │ one column  │   1000004 │ 1.91 MiB  │
2. │ all columns │   1000004 │ 36.86 MiB │
   └─────────────┴───────────┴───────────┘
```

**Проверка:** строк прочитано одинаково, а байтов — в разы меньше, когда нужен один столбец.

## Часть 4. HTTP-интерфейс

Приложения обращаются к порту 8123. Здесь запрос идёт изнутри контейнера.

```bash
docker exec ch-practice wget -qO- 'http://127.0.0.1:8123/?query=SELECT+page,count()+FROM+visits+GROUP+BY+page+ORDER+BY+page+FORMAT+JSONEachRow'
docker exec ch-practice wget -qO- 'http://127.0.0.1:8123/ping'
```

```text
{"page":"\/blog","count()":250000}
{"page":"\/docs","count()":250000}
{"page":"\/home","count()":250003}
{"page":"\/price","count()":250001}
Ok.
```

## Часть 5. Ошибка в запросе

```bash
q -q "SELECT pages FROM visits" 2>&1 | grep -oE 'Code: [0-9]+|Unknown expression identifier `[a-z]+`|Maybe you meant: .*\]' | sort -u
```

```text
Code: 47
Maybe you meant: ['page']
Unknown expression identifier `pages`
```

Код ошибки (`Code: 47`) ищут в документации, а сервер сам подсказывает похожее имя.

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
