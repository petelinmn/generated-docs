---
title: "clickhouse-client and clickhouse-local"
lang: en
track: clickhouse
kind: library
doc: overview
slug: clickhouse-client
part: 2
levels: [1, 2, 3, 4]
tags: [clickhouse-client, clickhouse-local, clickhouse, cli, native-protocol]
versions: "ClickHouse 26.8"
status: draft
updated: 2027-01-02
---

# clickhouse-client and clickhouse-local

🌐 [Русский](overview.ru.md) · **English**

## In short

`clickhouse-client` is the ClickHouse console client: an interactive shell with highlighting and hints, and a batch mode for scripts. It connects over the native protocol (port 9000), parses the files it loads itself, and can read and write files on the client side. `clickhouse-local` is the same engine without a server: SQL directly on CSV, JSON and Parquet. Both are a single executable, `clickhouse`.

## Key ideas

- Batch mode: `-q "SQL; SQL"` or `--queries-file`; the default output is `TabSeparated`, the format is set with `-f` or `FORMAT`.
- Values are passed as parameters: `{name:Type}` and `--param_name=...`.
- Loading: `INSERT ... FORMAT CSVWithNames < file` or `FROM INFILE`; exporting: `INTO OUTFILE`.
- `file()` in the client runs on the server; files on your machine go through `FROM INFILE`/`INTO OUTFILE`/stdin.
- `clickhouse-local`: `file('*.csv')`, schema inference, format conversion, stdin data as the table `table`.
- The exit code is the ClickHouse error code modulo 256.

## Minimal example

```bash
clickhouse-client -q "SELECT version()"
clickhouse-client -f PrettyCompact -q "SELECT number, number * 2 AS double FROM numbers(3)"
```

```text
26.8.54.12
   ┌─number─┬─double─┐
1. │      0 │      0 │
2. │      1 │      2 │
3. │      2 │      4 │
   └────────┴────────┘
```

The commands run in the shell of the track's container (`docker exec -it clickhouse bash`).

## When to use it and when not

- ✅ Queries by hand, administration, checking data.
- ✅ Load and export scripts: files, compression, parameters.
- ✅ One-off analysis and conversion of files without a server — `clickhouse-local`.
- ❌ An application is better served by a client library: [clickhouse-connect](../../libraries/clickhouse-connect/overview.en.md) or [ClickHouse.Driver](../../libraries/clickhouse-driver-dotnet/overview.en.md).
- ❌ Only HTTP (port 8123) is available — then `curl` or an HTTP-based library.

## Material levels

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | interactive and batch modes, formats, connecting, loading from stdin, parameters, errors, a first look at `clickhouse-local` |
| [2. Advanced](advanced.en.md) | `FROM INFILE`/`INTO OUTFILE`, `file()` on the server, settings, scripts, `clickhouse-local`: schema, stdin, conversion, globs |
| [3. Expert](expert.en.md) | flag reference, configuration, the native protocol and `INSERT` parsing, pitfalls, interview questions |
| [4. Self-check](quiz.en.md) | [quiz](quiz.en.md) and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- Modules: [01 · ClickHouse basics](../../modules/01-clickhouse-basics/overview.en.md); [05 · Loading data](../../modules/05-inserting-data/overview.en.md); [13 · Integrations](../../modules/13-integrations/overview.en.md).
- Nearby: [clickhouse-connect](../../libraries/clickhouse-connect/overview.en.md); the [log analytics](../../recipes/log-analytics/overview.en.md) recipe.
- Other tracks: [psql](../../../postgresql/tools/psql/overview.en.md); [sqlcmd](../../../mssql/tools/sqlcmd/overview.en.md); [redis-cli](../../../redis/tools/redis-cli/overview.en.md).
