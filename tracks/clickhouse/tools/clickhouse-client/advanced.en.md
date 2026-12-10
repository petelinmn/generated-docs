---
title: "clickhouse-client and clickhouse-local: advanced"
lang: en
track: clickhouse
kind: library
doc: advanced
slug: clickhouse-client
part: 2
tags: [clickhouse-client, clickhouse-local, clickhouse, cli, parquet]
versions: "ClickHouse 26.8"
status: draft
updated: 2026-12-10
---

# clickhouse-client and clickhouse-local: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic theory](basics.en.md); [05 · Loading data](../../modules/05-inserting-data/overview.en.md) · **Time:** ~1.5 h

All output was captured on ClickHouse 26.8.54.12 in the shell of the `clickhouse` container.

## Data for the examples

```bash
cd /tmp
printf 'ts,level,service,ms\n2026-12-01 10:00:01,INFO,api,12\n2026-12-01 10:00:02,ERROR,api,340\n2026-12-01 10:00:03,INFO,auth,8\n2026-12-01 10:00:04,WARN,api,95\n' > app.csv
rm -f out.csv app.parquet
clickhouse-client -q "DROP DATABASE IF EXISTS cli; CREATE DATABASE cli"
clickhouse-client -d cli -q "CREATE TABLE logs (ts DateTime, level LowCardinality(String), service LowCardinality(String), ms UInt32) ENGINE = MergeTree ORDER BY (service, ts)"
clickhouse-client -d cli -q "INSERT INTO logs FORMAT CSVWithNames" < app.csv
```

## Files on the client: `FROM INFILE` and `INTO OUTFILE`

Two SQL constructs work with files **on the client machine**: `INSERT ... FROM INFILE` reads a file, `SELECT ... INTO OUTFILE` writes the result. Compression is detected from the extension or set explicitly with the `COMPRESSION` keyword:

```bash
cd /tmp
gzip -kf app.csv
clickhouse-client -d cli -q "INSERT INTO logs FROM INFILE '/tmp/app.csv.gz' COMPRESSION 'gzip' FORMAT CSVWithNames"
clickhouse-client -d cli -q "SELECT count() FROM logs"
clickhouse-client -d cli -q "SELECT * FROM logs WHERE level = 'ERROR' INTO OUTFILE '/tmp/out.csv' FORMAT CSV"
cat /tmp/out.csv
```

```text
8
"2026-12-01 10:00:02","ERROR","api",340
"2026-12-01 10:00:02","ERROR","api",340
```

The client does not overwrite an existing file:

```bash
clickhouse-client -q "SELECT 1 INTO OUTFILE '/tmp/out.csv' FORMAT CSV"
clickhouse-client -q "SELECT 1 INTO OUTFILE '/tmp/out.csv' TRUNCATE FORMAT CSV"
cat /tmp/out.csv
```

```text
Error on processing query: Code: 504. DB::Exception: File /tmp/out.csv exists, consider using APPEND or TRUNCATE. (FILE_ALREADY_EXISTS) (version 26.8.54.12 (official build))
(query: SELECT 1 INTO OUTFILE '/tmp/out.csv' FORMAT CSV)
1
```

`TRUNCATE` overwrites the file, `APPEND` appends to the end.

## Files on the server: the `file()` function

The `file()` table function in `clickhouse-client` runs **on the server** and only sees the server's `user_files` directory, not the files next to the client:

```bash
clickhouse-client -q "SELECT count() FROM file('/tmp/app.csv')"
clickhouse-client -q "SELECT getServerSetting('user_files_path')"
```

```text
Received exception from server (version 26.8.54):
Code: 291. DB::Exception: Received from localhost:9000. DB::Exception: File `/tmp/app.csv` is not inside `/var/lib/clickhouse/user_files`. (DATABASE_ACCESS_DENIED)
(query: SELECT count() FROM file('/tmp/app.csv'))
/var/lib/clickhouse/user_files/
```

The rule: a file on your machine — `FROM INFILE`, `INTO OUTFILE` or stdin; a file on the server — `file()`; a file with no server at all — `clickhouse-local`.

## Settings

Any session setting can be set with a `--<name>=<value>` flag, and for one query with the `SETTINGS` keyword:

```bash
clickhouse-client --max_threads=1 -q "SELECT getSetting('max_threads')"
clickhouse-client -q "SELECT getSetting('max_threads') SETTINGS max_threads = 2"
```

```text
1
2
```

For example, `--output_format_pretty_row_numbers=0` removes row numbers in `Pretty*` formats, and `--max_execution_time=30` limits the query time.

## Scripts from a file

`--queries-file` runs the queries from a file; `--echo` prints each query before its result. By default a batch stops at the first error; `--ignore-error` continues:

```bash
cd /tmp
printf 'SELECT 1;\nSELECT * FROM nope;\nSELECT 3;\n' > q.sql
clickhouse-client --queries-file q.sql 2>/dev/null; echo "rc=$?"
clickhouse-client --ignore-error --queries-file q.sql 2>/dev/null; echo "rc=$?"
```

```text
1
rc=60
1
3
rc=0
```

With `--ignore-error` an error does not affect the exit code — check the result some other way.

Within one `-q`, after `INSERT ... FORMAT` with data, the next query is separated by an **empty line**: otherwise the client takes it as more data.

```bash
clickhouse-client -d cli -q "CREATE OR REPLACE TABLE kv (k String, v UInt8) ENGINE = Memory"
clickhouse-client -d cli -q "INSERT INTO kv FORMAT CSV
a,1
b,2

SELECT count() FROM kv"
```

```text
2
```

## Time, memory and vertical output

`-t` (`--time`) prints the execution time to stderr — handy for measurements; `--memory-usage` prints memory. `-E` (`--vertical`) prints each row as a column, like `\G` in interactive mode (the `\G` suffix does not work in `-q`):

```bash
clickhouse-client -E -q "SELECT 1 AS a, 'x' AS b"
```

```text
Row 1:
──────
a: 1
b: x
```

## clickhouse-local

### Schema inference

`clickhouse-local` detects the format from the extension and the types from the first rows of the file. `DESCRIBE` shows the result; by default the columns come out `Nullable`:

```bash
cd /tmp
clickhouse-local -q "DESCRIBE file('app.csv')" | cut -f1,2
clickhouse-local -q "DESCRIBE file('app.csv') SETTINGS schema_inference_make_columns_nullable = 0" | cut -f1,2
```

```text
ts	Nullable(DateTime)
level	Nullable(String)
service	Nullable(String)
ms	Nullable(Int64)
ts	DateTime
level	String
service	String
ms	Int64
```

The structure can also be set explicitly: `file('app.csv', 'CSVWithNames', 'ts DateTime, level String, service String, ms UInt32')`.

### Data from stdin

Standard input is available as the table `table`. `--input-format` sets the format, and if the data has no header, `--structure` sets the structure:

```bash
cd /tmp
cat app.csv | clickhouse-local --input-format CSVWithNames -q "SELECT level, count() FROM table GROUP BY level ORDER BY level"
printf '1\tOslo\n2\tRiga\n' | clickhouse-local --structure "id UInt32, city String" --input-format TSV -q "SELECT city FROM table WHERE id = 2"
```

```text
ERROR	1
INFO	2
WARN	1
Riga
```

### Converting formats and file globs

`INTO OUTFILE` turns `clickhouse-local` into a format converter, and a glob in `file()` reads many files at once; the `_file` virtual column tells which file a row came from:

```bash
cd /tmp
clickhouse-local -q "SELECT * FROM file('app.csv') INTO OUTFILE 'app.parquet' FORMAT Parquet"
clickhouse-local -q "SELECT count(), sum(ms) FROM file('app.parquet')"
mkdir -p logs && cp app.csv logs/a.csv && cp app.csv logs/b.csv
clickhouse-local -q "SELECT _file, count() FROM file('logs/*.csv') GROUP BY _file ORDER BY _file"
```

```text
4	455
a.csv	4
b.csv	4
```

### Working with the server

`clickhouse-local` prepares the data, `clickhouse-client` loads it — in the `Native` format, without parsing text again:

```bash
cd /tmp
clickhouse-local -q "SELECT * FROM file('app.csv') FORMAT Native" | clickhouse-client -d cli -q "INSERT INTO logs FORMAT Native"
clickhouse-client -d cli -q "SELECT count() FROM logs"
```

```text
12
```

Without `--path` all `clickhouse-local` tables live in memory and disappear on exit. With `--path <dir>` it keeps databases on disk, like a small server.

## Common mistakes

- ❌ `SELECT ... FROM file('/home/me/data.csv')` in `clickhouse-client` → ✅ `file()` runs on the server; for your own file use `FROM INFILE` or stdin.
- ❌ Re-running `INTO OUTFILE` into the same file → ✅ `TRUNCATE` or `APPEND`.
- ❌ The next query right after `INSERT ... FORMAT` data in one `-q` → ✅ an empty line between them.
- ❌ Trusting `Nullable(Int64)` from schema inference when creating a table → ✅ check the types and drop the unnecessary `Nullable`.
- ❌ Relying on the exit code with `--ignore-error` → ✅ it is 0 even on errors.

## Related materials

- Back: [basic theory](basics.en.md). Next: [expert theory](expert.en.md).
- [05 · Loading data](../../modules/05-inserting-data/overview.en.md); [13 · Integrations](../../modules/13-integrations/overview.en.md) — the `s3()`, `url()`, `postgresql()` table functions.
- Recipe: [log analytics](../../recipes/log-analytics/overview.en.md).
