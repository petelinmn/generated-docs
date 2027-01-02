---
title: "Practicum: ClickHouse basics"
lang: en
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

# Practicum: ClickHouse basics

🌐 [Русский](practice.ru.md) · **English**

From an empty terminal to the first report over a million rows: a table, an insert, a query, HTTP and the column files on disk.

> Run the blocks top to bottom in one terminal (Git Bash, Linux or WSL). Lines after `#` are comments: do not type them. Output is trimmed; identifiers, times and addresses will differ on another computer.

## Part 0. Preparation

Docker is needed. The server runs in its own `ch-practice` container with no published ports. The `q` function passes SQL from the terminal to `clickhouse-client` inside the container.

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

## Part 1. The first table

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

**Check:** two pages, `/home` has three visits by two users.

## Part 2. A million rows

The server makes the data itself with the `numbers` function, so no file is needed.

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

**Check:** the report over a million rows took a few hundredths of a second.

## Part 3. Columns on disk

The size of each column is in a system table. A report on `seconds` does not read the heavy `note` column.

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

**Check:** the same rows were read, but many times fewer bytes when one column is needed.

## Part 4. The HTTP interface

Applications use port 8123. Here the request comes from inside the container.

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

## Part 5. An error in a query

```bash
q -q "SELECT pages FROM visits" 2>&1 | grep -oE 'Code: [0-9]+|Unknown expression identifier `[a-z]+`|Maybe you meant: .*\]' | sort -u
```

```text
Code: 47
Maybe you meant: ['page']
Unknown expression identifier `pages`
```

The error code (`Code: 47`) is what to search for in the documentation, and the server itself suggests a similar name.

## Cleaning up

```bash
docker rm -f -v ch-practice
```

```text
ch-practice
```

## Related materials

- [Overview](overview.en.md)
- [Basic theory](basics.en.md)
- [Advanced theory](advanced.en.md)
- [Expert theory](expert.en.md)
- [Exercises](exercises.en.md)
