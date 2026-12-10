---
title: "Exercises: clickhouse-client and clickhouse-local"
lang: en
track: clickhouse
kind: library
doc: exercises
slug: clickhouse-client
part: 2
tags: [clickhouse-client, clickhouse-local, clickhouse, cli]
status: draft
updated: 2026-12-10
---

# Exercises: clickhouse-client and clickhouse-local

🌐 [Русский](exercises.ru.md) · **English**

> The exercises run in the shell of the `clickhouse` container from the [track overview](../../overview.en.md): `docker exec -it clickhouse bash`. Hints and solutions are under spoilers.

Setup — an API access log and an empty table:

```bash
cd /tmp
printf 'ts,path,status,ms\n2026-12-01 10:00:00,/orders,200,35\n2026-12-01 10:00:01,/orders,500,410\n2026-12-01 10:00:02,/users,200,12\n2026-12-01 10:00:03,/orders,200,48\n2026-12-01 10:00:04,/users,404,5\n' > access.csv
clickhouse-client -q "DROP DATABASE IF EXISTS ex; CREATE DATABASE ex"
clickhouse-client -d ex -q "CREATE TABLE access (ts DateTime, path LowCardinality(String), status UInt16, ms UInt32) ENGINE = MergeTree ORDER BY (path, ts)"
```

## 1. Loading and a first report

Load `access.csv` into the table `ex.access` and print the number of requests and the average time (to one decimal place) per path in the `PrettyCompactMonoBlock` format without row numbers.

<details><summary>Hint</summary>

`INSERT ... FORMAT CSVWithNames` from stdin; the format is `-f`, and the `--output_format_pretty_row_numbers=0` setting turns off row numbers. See [loading from stdin](basics.en.md#loading-data-from-stdin).

</details>

<details><summary>Solution</summary>

```bash
clickhouse-client -d ex -q "INSERT INTO access FORMAT CSVWithNames" < /tmp/access.csv
clickhouse-client -d ex -f PrettyCompactMonoBlock --output_format_pretty_row_numbers=0 \
  -q "SELECT path, count() AS hits, round(avg(ms), 1) AS avg_ms FROM access GROUP BY path ORDER BY path"
```

```text
┌─path────┬─hits─┬─avg_ms─┐
│ /orders │    3 │  164.3 │
│ /users  │    2 │    8.5 │
└─────────┴──────┴────────┘
```

</details>

## 2. A parameterized report

Write a command that prints the requests to a given path with a status at least a given value; the path and status are passed as parameters. Check it with `/orders` and 500.

<details><summary>Hint</summary>

`{path:String}`, `{min_status:UInt16}` and `--param_...` flags. See [query parameters](basics.en.md#query-parameters).

</details>

<details><summary>Solution</summary>

```bash
clickhouse-client -d ex --param_path=/orders --param_min_status=500 \
  -q "SELECT ts, status, ms FROM access WHERE path = {path:String} AND status >= {min_status:UInt16}"
```

```text
2026-12-01 10:00:01	500	410
```

</details>

## 3. Analyzing a file without a server

Using `clickhouse-local`, find the share of errors (status ≥ 400) per path in `access.csv` and print it as `JSONEachRow`, rounded to two decimal places.

<details><summary>Hint</summary>

`countIf(status >= 400) / count()` and `round(..., 2)`. See [clickhouse-local](advanced.en.md#clickhouse-local).

</details>

<details><summary>Solution</summary>

```bash
cd /tmp
clickhouse-local -q "SELECT path, round(countIf(status >= 400) / count(), 2) AS error_rate FROM file('access.csv') GROUP BY path ORDER BY path FORMAT JSONEachRow"
```

```text
{"path":"\/orders","error_rate":0.33}
{"path":"\/users","error_rate":0.5}
```

The slash is escaped in JSON (`\/`), which the JSON standard allows; the `output_format_json_escape_forward_slashes = 0` setting turns it off.

</details>

## 4. CSV → Parquet → server

Convert `access.csv` to `access.parquet` with `clickhouse-local`, keeping only successful requests (status 200), and load the file into `ex.access` through `FROM INFILE`. How many rows will the table have?

<details><summary>Hint</summary>

`INTO OUTFILE ... TRUNCATE FORMAT Parquet`, then `INSERT INTO access FROM INFILE '...' FORMAT Parquet`. See [converting formats](advanced.en.md#converting-formats-and-file-globs).

</details>

<details><summary>Solution</summary>

```bash
cd /tmp
clickhouse-local -q "SELECT * FROM file('access.csv') WHERE status = 200 INTO OUTFILE 'access.parquet' TRUNCATE FORMAT Parquet"
clickhouse-client -d ex -q "INSERT INTO access FROM INFILE '/tmp/access.parquet' FORMAT Parquet"
clickhouse-client -d ex -q "SELECT count(), countIf(status = 200) FROM access"
```

```text
8	6
```

Five rows from exercise 1 and three successful ones from the Parquet file.

</details>

## 5. Filtering by a local list

The file `/tmp/watch.csv` lists the paths to watch. Without creating a table on the server, print the number of requests to these paths.

```bash
printf '/users\n/admin\n' > /tmp/watch.csv
```

<details><summary>Hint</summary>

An external table: `--external --file=... --name=... --structure='path String'`. See [the reference](expert.en.md#external-tables).

</details>

<details><summary>Solution</summary>

```bash
clickhouse-client -d ex --external --file=/tmp/watch.csv --name=watch --structure='path String' --format=CSV \
  -q "SELECT path, count() FROM access WHERE path IN watch GROUP BY path"
```

```text
/users	3
```

Two rows from exercise 1 and one from the Parquet file. The file travels to the server with the query as a temporary table and disappears after it.

</details>
