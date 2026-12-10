---
title: "clickhouse-client and clickhouse-local: basics"
lang: en
track: clickhouse
kind: library
doc: basics
slug: clickhouse-client
part: 2
tags: [clickhouse-client, clickhouse, cli, sql]
versions: "ClickHouse 26.8"
status: draft
updated: 2026-12-10
---

# clickhouse-client and clickhouse-local: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [01 · ClickHouse basics](../../modules/01-clickhouse-basics/overview.en.md) · **Time:** ~45 min

All output was captured on ClickHouse 26.8.54.12 in the `clickhouse` container from the [track overview](../../overview.en.md). Commands in `bash` blocks run in the container's shell: `docker exec -it clickhouse bash`.

## Why it matters

`clickhouse-client` is the standard ClickHouse console client: an interactive shell for running queries by hand and a batch mode for scripts. It talks to the server over the **native protocol** (TCP port 9000), not HTTP. Its sibling `clickhouse-local` runs the same SQL directly on files, with no server. Both are a single executable, `clickhouse`, and `clickhouse-client` and `clickhouse-local` are links to it (they can also be run as `clickhouse client` and `clickhouse local`).

## Interactive mode

With no query in its arguments the client opens a shell: it connects, shows the versions, highlights syntax and completes table and function names with Tab. Before each result it echoes the query and prints its `Query id`; after it, the row count and time:

```text
$ clickhouse-client
ClickHouse client version 26.8.54.12 (official build).
Connecting to localhost:9000 as user default.
Connected to ClickHouse server version 26.8.54.

:) SELECT 1 AS one

SELECT 1 AS one

Query id: 8e43b175-2cf8-4963-9326-a0668974bde3

   ┌─one─┐
1. │   1 │
   └─────┘

1 row in set. Elapsed: 0.001 sec.
```

A query ends with a semicolon or a line break; with the `-m` (`--multiline`) flag Enter does not send the query until there is a `;`. The `\G` suffix instead of `;` prints the result vertically — handy for wide rows. Exit with `exit`, `quit` or Ctrl-D.

## Batch mode: `--query`

A query in `-q` (`--query`) runs and the client exits. Without a format, the result is printed as `TabSeparated` — one line per row, columns separated by tabs, no header:

```bash
clickhouse-client -q "SELECT version()"
clickhouse-client -q "SELECT number, number * 2 AS double FROM numbers(3)"
```

```text
26.8.54.12
0	0
1	2
2	4
```

The format is set with the `-f` (`--format`) flag or the `FORMAT` keyword at the end of the query. In `Pretty*` formats the client numbers the rows by default:

```bash
clickhouse-client -f PrettyCompact -q "SELECT number, number * 2 AS double FROM numbers(3)"
clickhouse-client -q "SELECT 1 AS a, 'x' AS b FORMAT JSONEachRow"
```

```text
   ┌─number─┬─double─┐
1. │      0 │      0 │
2. │      1 │      2 │
3. │      2 │      4 │
   └────────┴────────┘
{"a":1,"b":"x"}
```

Several queries are separated by semicolons: `-q "SELECT 1; SELECT 'two'"`. The `-n` (`--multiquery`) flag is obsolete and does nothing — the mode is always on.

## Connecting

| Flag | What it sets | Default |
|---|---|---|
| `-h`, `--host` | server | `localhost` |
| `--port` | native protocol port | `9000` (`9440` with TLS) |
| `-u`, `--user` | user | `default` |
| `--password`, `--ask-password` | password; the second asks for it without echo | — |
| `-d`, `--database` | default database | `default` |
| `-s`, `--secure` | TLS | off |

Everything can be passed at once as a connection string, and the user, password and host through the environment variables `CLICKHOUSE_USER`, `CLICKHOUSE_PASSWORD`, `CLICKHOUSE_HOST`:

```bash
clickhouse-client "clickhouse://default@localhost:9000/system" -q "SELECT currentDatabase()"
```

```text
system
```

## A table for the examples

```bash
cd /tmp
printf 'ts,level,service,ms\n2026-12-01 10:00:01,INFO,api,12\n2026-12-01 10:00:02,ERROR,api,340\n2026-12-01 10:00:03,INFO,auth,8\n2026-12-01 10:00:04,WARN,api,95\n' > app.csv
clickhouse-client -q "DROP DATABASE IF EXISTS cli; CREATE DATABASE cli"
clickhouse-client -d cli -q "CREATE TABLE logs (ts DateTime, level LowCardinality(String), service LowCardinality(String), ms UInt32) ENGINE = MergeTree ORDER BY (service, ts)"
```

## Loading data from stdin

`INSERT ... FORMAT <format>` without `VALUES` reads data from standard input. The client parses CSV, JSON, Parquet and other formats itself and sends the server ready blocks:

```bash
clickhouse-client -d cli -q "INSERT INTO logs FORMAT CSVWithNames" < /tmp/app.csv
clickhouse-client -d cli -q "SELECT service, count() AS n, max(ms) AS worst FROM logs GROUP BY service ORDER BY service"
```

```text
api	3	340
auth	1	8
```

A pipeline works the same way: `cat dump.jsonl | clickhouse-client -q "INSERT INTO t FORMAT JSONEachRow"`. Formats are covered in [05 · Loading data](../../modules/05-inserting-data/overview.en.md).

## Query parameters

Values do not need to be glued into the query text: a parameter's place is marked `{name:Type}`, and the value is passed with the `--param_<name>` flag. The server substitutes it as a value of the given type, not as a piece of SQL — this protects against SQL injection.

```bash
clickhouse-client -d cli --param_service=api --param_min=50 \
  -q "SELECT ts, ms FROM logs WHERE service = {service:String} AND ms >= {min:UInt32} ORDER BY ts"
```

```text
2026-12-01 10:00:02	340
2026-12-01 10:00:04	95
```

## Errors and the exit code

An error is printed to stderr with its code and name; the client exits with a non-zero exit code:

```bash
clickhouse-client -q "SELECT * FROM no_such_table"; echo "rc=$?"
```

```text
Received exception from server (version 26.8.54):
Code: 60. DB::Exception: Received from localhost:9000. DB::Exception: Unknown table expression identifier 'no_such_table' in scope SELECT * FROM no_such_table. (UNKNOWN_TABLE)
(query: SELECT * FROM no_such_table)
rc=60
```

The name in parentheses (`UNKNOWN_TABLE`) is easier to search for than the number. A batch of several queries stops at the first error.

## clickhouse-local: SQL on files

`clickhouse-local` runs the ClickHouse engine inside the process, with no server. The `file()` table function reads a file, and the format and column types are detected automatically:

```bash
cd /tmp
clickhouse-local -q "SELECT service, count() AS n, max(ms) AS worst FROM file('app.csv') GROUP BY service ORDER BY service"
clickhouse-local -q "SELECT * FROM file('app.csv') WHERE level = 'ERROR' FORMAT JSONEachRow"
```

```text
api	3	340
auth	1	8
{"ts":"2026-12-01 10:00:02","level":"ERROR","service":"api","ms":340}
```

This is a quick way to answer a question about a CSV, a log or a Parquet file without loading it into a database. More in [advanced theory](advanced.en.md#clickhouse-local).

## Common beginner mistakes

- ❌ Expecting headers and borders in a script's output → ✅ without `-f`, batch mode prints `TabSeparated`.
- ❌ Building a query from shell strings (`"... WHERE service = '$s'"`) → ✅ `--param_s` and `{s:String}`.
- ❌ Connecting to port 8123 → ✅ `clickhouse-client` uses the native protocol, port 9000; 8123 is HTTP.
- ❌ Writing `-n` after old instructions → ✅ the flag is obsolete; several queries separated by `;` work anyway.
- ❌ Loading data with one-row `INSERT ... VALUES` queries → ✅ a single `INSERT ... FORMAT` from a file or stdin.

## Related materials

- Next: [advanced theory](advanced.en.md) — exporting, settings, scripts, clickhouse-local.
- [01 · ClickHouse basics](../../modules/01-clickhouse-basics/overview.en.md); [05 · Loading data](../../modules/05-inserting-data/overview.en.md).
- A client for code: [clickhouse-connect](../../libraries/clickhouse-connect/overview.en.md).
