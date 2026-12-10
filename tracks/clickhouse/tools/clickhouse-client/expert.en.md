---
title: "clickhouse-client and clickhouse-local: expert"
lang: en
track: clickhouse
kind: library
doc: expert
slug: clickhouse-client
part: 2
tags: [clickhouse-client, clickhouse-local, clickhouse, native-protocol, cli]
versions: "ClickHouse 26.8"
status: draft
updated: 2026-12-10
---

# clickhouse-client and clickhouse-local: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic](basics.en.md) and [advanced](advanced.en.md) theory; [12 · Operations and security](../../modules/12-operations-and-security/overview.en.md) · **Time:** ~2 h

All output was captured on ClickHouse 26.8.54.12 in the shell of the `clickhouse` container. The full list of flags is `clickhouse-client --help` (with `--verbose`, together with all settings).

## Reference

### Connection and authentication

| Flag | What it does | Default |
|---|---|---|
| `-h`, `--host` | server; can be given several times for failover | `localhost` |
| `--port` | native protocol port | `9000` |
| `-s`, `--secure` / `--no-secure` | TLS on/off | off |
| `--accept-invalid-certificate` | do not verify the certificate | off |
| `-u`, `--user` | user | `default` |
| `--password`, `--ask-password` | password / ask for the password | — |
| `--ssh-key-file`, `--jwt`, `--one-time-password`, `--login` | log in with an SSH key, JWT, TOTP, OAuth 2.0 | — |
| `-d`, `--database` | database | `default` |
| `--connection <name>` | a named connection from the client configuration | the host name |
| `-C`, `--config-file` | configuration file | `~/.clickhouse-client/config.xml` and others |
| `--compression` | traffic compression | on for remote servers, off for localhost |
| `--quota_key` | quota key | — |

### Queries and output

| Flag | What it does | Default |
|---|---|---|
| `-q`, `--query` | query; can be repeated, can contain `;` | — |
| `--queries-file` | queries from files | — |
| `-m`, `--multiline` | Enter does not send a query without `;` | off |
| `-n`, `--multiquery` | obsolete, does nothing | — |
| `-f`, `--format`; `--output-format` | output format | `TabSeparated` in batch mode, `PrettyCompact` in interactive mode |
| `-E`, `--vertical` | the `Vertical` format | — |
| `--param_<name>` | value of the `{name:Type}` parameter | — |
| `--<setting>=<value>` | any session setting | — |
| `--query_id` | your own query identifier | a random UUID |
| `--echo`, `--echo-formatted`, `--echo-query-id` | print the query and its ID | on in interactive, off in batch mode |
| `-t`, `--time`; `--memory-usage` | time and memory to stderr (batch mode) | off |
| `--progress`, `--progress-table` | progress (`tty`, `err`, `off`) | interactive in a tty |
| `--ignore-error` | continue after an error | off |
| `--stacktrace` | stack traces in errors | off |
| `--pager` | pipe the output to a program (`less`) | — |
| `--interactive` | run `-q`/the file and stay in the shell | — |
| `--history_file`, `--history_max_entries` | command history | 1,000,000 entries |
| `--inline-insert-data` | send `INSERT` data as text, without parsing on the client | off |

### External tables

`--external --file=<path> --name=<name> --structure='a UInt32, b String' --format=CSV` sends a local file along with the query as a temporary table: it can be used in a `JOIN` or `IN` on the server without loading it into a database.

### clickhouse-local

| Flag | What it does |
|---|---|
| `-q`, `--queries-file` | queries, as in the client |
| `--input-format`, `--structure`, `--file` | stdin (or file) data as the table `table` |
| `--output-format` | output format |
| `--path <dir>` | keep databases on disk (without it everything is in memory) |
| `--<setting>=<value>` | settings |

### Configuration and environment variables

| What | Purpose |
|---|---|
| `~/.clickhouse-client/config.xml` | client settings; `<connections_credentials>` holds named connections for `--connection` |
| `CLICKHOUSE_HOST`, `CLICKHOUSE_USER`, `CLICKHOUSE_PASSWORD` | defaults for the host, user and password |
| `clickhouse://user:pass@host:port/db` | a connection string as the first argument |

```bash
mkdir -p ~/.clickhouse-client
cat > ~/.clickhouse-client/config.xml <<'XML'
<config>
    <connections_credentials>
        <connection>
            <name>analytics</name>
            <hostname>localhost</hostname>
            <database>system</database>
        </connection>
    </connections_credentials>
</config>
XML
clickhouse-client --connection analytics -q "SELECT currentDatabase()"
rm -rf ~/.clickhouse-client
```

```text
system
```

## Internals

### The native protocol

`clickhouse-client` talks to the server over TCP in native protocol packets: a greeting (`Hello`), a query (`Query`), data (`Data`), progress (`Progress`), profiling events (`ProfileEvents`), end of stream (`EndOfStream`). Data travels as **columnar blocks** in the `Native` format — the same one the server uses internally — and is compressed (LZ4 by default, the `network_compression_method` setting). This is why the native protocol is more economical than HTTP for large results and inserts, and why progress and `ProfileEvents` arrive while the query runs.

### How `INSERT ... FORMAT` proceeds

1. The client sends the query text without the data.
2. The server replies with an empty block carrying the table structure.
3. The client **itself** parses the CSV/JSON/Parquet using that structure and sends ready `Native` blocks.

Two consequences follow: data parse errors arise on the client (they have no `Received from ...`), and the parsing load does not fall on the server. The `--inline-insert-data` flag turns this off: the data is sent as text and the server parses it.

```bash
clickhouse-client -q "DROP DATABASE IF EXISTS cli; CREATE DATABASE cli"
clickhouse-client -d cli -q "CREATE TABLE kv (k String, v UInt8) ENGINE = Memory"
printf 'k,v\nx,notanumber\n' | clickhouse-client -d cli -q "INSERT INTO kv FORMAT CSVWithNames" 2>&1 | grep -o 'ERROR: .*'
```

```text
ERROR: text "notanumber" is not like UInt8
```

The message shows the row and column where parsing stopped.

### clickhouse-local

It is the same engine as the server's, but in one process without a network layer: the same functions, formats and table functions (`file`, `s3`, `url`, `remote`, `postgresql`). Without `--path` the `default` database lives in memory. `clickhouse-local` works as "sed/awk for data": transform, filter, aggregate, convert formats.

## Pitfalls

### 1. The exit code is the error code modulo 256

```bash
clickhouse-client -q "SELECT * FROM no_such_table" 2>/dev/null; echo "rc=$?"
CLICKHOUSE_USER=nobody clickhouse-client -q "SELECT 1" 2>/dev/null; echo "rc=$?"
```

```text
rc=60
rc=4
```

**Why:** the client returns the ClickHouse error code, while a Unix process exit code is one byte. The authentication error 516 (`AUTHENTICATION_FAILED`) turns into 4. Check for `rc != 0`, not a specific value; take the cause from the error text.

### 2. A forgotten environment variable

```bash
CLICKHOUSE_PASSWORD=wrong clickhouse-client -q "SELECT 1" 2>&1 | head -1
```

```text
Code: 516. DB::Exception: Received from localhost:9000. DB::Exception: default: Authentication failed: password is incorrect, or there is no user with such name
```

**Why:** `CLICKHOUSE_PASSWORD`, `CLICKHOUSE_USER` and `CLICKHOUSE_HOST` are silently used when the flag is not given. A variable left in a CI or container environment breaks the connection or points a script at another server.

### 3. `TabSeparated` escapes data

```bash
clickhouse-client -q "SELECT 'a\tb' AS s, 'line1\nline2' AS t"
```

```text
a\tb	line1\nline2
```

**Why:** a tab or a line break inside a value would break the format, so they are printed as `\t` and `\n`. If a script needs the original bytes, use `TabSeparatedRaw`, `CSV` or `JSONEachRow`.

### 4. `\G` only works in interactive mode

With `-q "SELECT 1\G"` the client returns a syntax error: `\G` is a shell command, not SQL. In batch mode use `-E` or `FORMAT Vertical`.

### 5. `file()` looks at the server, not the client

Covered in [advanced theory](advanced.en.md#files-on-the-server-the-file-function): `file('/tmp/x.csv')` from `clickhouse-client` looks for the file in the server's `user_files`. In `clickhouse-local` the same function reads a local file — the same SQL behaves differently.

### 6. Types from schema inference

`clickhouse-local` and `file()` infer `Nullable(Int64)`, `Nullable(String)` where a table needs `UInt32` and `LowCardinality(String)`. A table created with `CREATE TABLE ... AS SELECT * FROM file(...)` inherits these types — an unnecessary `Nullable` costs memory and speed ([02 · Data types and schema](../../modules/02-data-types-and-schema/overview.en.md)).

## Trade-offs and alternatives

| Tool | When | Limitations |
|---|---|---|
| `clickhouse-client` | manual work, scripts, fast file loading | needs the native protocol (port 9000/9440) |
| HTTP (`curl` to 8123) | environments where only HTTP is open; simple integrations | the server parses the data, progress only in headers |
| `clickhouse-local` | one-off file processing without a server | no shared database; without `--path` data is lost |
| A client library ([clickhouse-connect](../../libraries/clickhouse-connect/overview.en.md), [ClickHouse.Driver](../../libraries/clickhouse-driver-dotnet/overview.en.md)) | applications | needs code |
| GUI (DBeaver, the built-in Play UI at `/play`) | exploring data | not for automation |

## Interview questions

<details><summary>1. How does `clickhouse-client` differ from queries over HTTP?</summary>

The client uses the native protocol (port 9000): compressed columnar `Native` blocks, progress and `ProfileEvents` during the query, input data parsed on the client. HTTP (8123) is simpler for integrations, but the server parses the data.

</details>

<details><summary>2. Why is the output in a script without borders and headers?</summary>

In batch mode the default format is `TabSeparated`; `PrettyCompact` is only for interactive mode. The format is set with `-f` or `FORMAT`.

</details>

<details><summary>3. How do you safely substitute a value into a query?</summary>

Parameters: `{name:Type}` in the text and `--param_name=value`. The server substitutes a typed value, not SQL text — injection is impossible.

</details>

<details><summary>4. Where is the CSV parsed for `INSERT ... FORMAT CSV` through the client?</summary>

On the client: the server sends the table structure, the client parses the data and sends `Native` blocks. With `--inline-insert-data`, on the server.

</details>

<details><summary>5. Trick question: a script checks `if [ $? -eq 516 ]` after an authentication error. Will it fire?</summary>

No: the exit code is the error code modulo 256, that is 4. Check for a non-zero code and get the cause from the text.

</details>

<details><summary>6. How does `FROM INFILE` differ from `file()`?</summary>

`FROM INFILE` reads a file on the client machine and only works in an `INSERT` through the client. `file()` is a table function that runs on the server and only sees `user_files`.

</details>

<details><summary>7. What is `clickhouse-local` for?</summary>

SQL on files without a server: analyzing CSV/JSON/Parquet, converting formats, preparing data for loading. The same engine, functions and formats as the server.

</details>

<details><summary>8. How do you send a small local list to the server for a filter without creating a table?</summary>

An external table: `--external --file=ids.csv --name=ids --structure='id UInt64'`, then `WHERE id IN ids` in the query.

</details>

<details><summary>9. Why did `clickhouse-local` infer `Nullable(Int64)` for a column of numbers?</summary>

Schema inference makes columns `Nullable` by default (`schema_inference_make_columns_nullable`) and picks wide types. For a table, set the types explicitly.

</details>

<details><summary>10. How do you load a CSV in one pipeline after filtering it?</summary>

`clickhouse-local -q "SELECT ... FROM file('x.csv') WHERE ... FORMAT Native" | clickhouse-client -q "INSERT INTO t FORMAT Native"` — the data travels as columnar blocks without parsing the text again.

</details>

<details><summary>11. What does `--connection` give you?</summary>

Named connection parameters from `<connections_credentials>` in `~/.clickhouse-client/config.xml`: host, port, user, password, database. Secrets do not end up in the shell history.

</details>

<details><summary>12. Why can you skip `-n` from old instructions?</summary>

Multi-query mode is always on; the `--multiquery` flag is obsolete and does nothing.

</details>

## Cheat sheet

```text
connect   clickhouse-client -h host --port 9000 -u user --ask-password -d db [--secure]
          clickhouse-client "clickhouse://user@host:9000/db" | --connection name
batch     -q "SQL; SQL" | --queries-file f.sql | -f JSONEachRow | -E | -t
params    --param_x=42  →  {x:UInt32}
load      INSERT INTO t FORMAT CSVWithNames < f.csv | FROM INFILE 'f.csv.gz' COMPRESSION 'gzip'
export    SELECT ... INTO OUTFILE 'f.parquet' [TRUNCATE|APPEND] FORMAT Parquet
local     clickhouse-local -q "SELECT ... FROM file('*.csv')" | ... FROM table --input-format ...
pipe      clickhouse-local ... FORMAT Native | clickhouse-client -q "INSERT INTO t FORMAT Native"
```

## Related materials

- Back: [advanced theory](advanced.en.md); self-check: [quiz](quiz.en.md), [exercises](exercises.en.md).
- [12 · Operations and security](../../modules/12-operations-and-security/overview.en.md); [13 · Integrations](../../modules/13-integrations/overview.en.md); [02 · Data types and schema](../../modules/02-data-types-and-schema/overview.en.md).

## Sources

- [ClickHouse Client](https://clickhouse.com/docs/interfaces/cli)
- [clickhouse-local](https://clickhouse.com/docs/operations/utilities/clickhouse-local)
- [Native protocol](https://clickhouse.com/docs/native-protocol/basics)
- [INSERT INTO ... FROM INFILE](https://clickhouse.com/docs/sql-reference/statements/insert-into#inserting-data-from-a-file), [SELECT ... INTO OUTFILE](https://clickhouse.com/docs/sql-reference/statements/select/into-outfile)
- [Query parameters](https://clickhouse.com/docs/interfaces/cli#cli-queries-with-parameters)
