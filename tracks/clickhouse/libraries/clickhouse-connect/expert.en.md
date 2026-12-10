---
title: "clickhouse-connect: expert"
lang: en
track: clickhouse
kind: library
doc: expert
slug: clickhouse-connect
part: 2
tags: [clickhouse-connect, clickhouse, python, http-interface, time-zones]
versions: "ClickHouse 26.8; clickhouse-connect 1.14.0; Python 3.14"
status: draft
updated: 2026-12-10
---

# clickhouse-connect: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) and [advanced](advanced.en.md) theory; [02 · Data types and schema](../../modules/02-data-types-and-schema/overview.en.md) · **Time:** ~2 h

All output was produced on ClickHouse 26.8.54.12 and clickhouse-connect 1.14.0 on Python 3.14; the server time zone is UTC.

```python
import clickhouse_connect
from clickhouse_connect import common
from datetime import datetime, timezone

admin = clickhouse_connect.get_client(host="127.0.0.1")
admin.command("DROP DATABASE IF EXISTS cc_exp")
admin.command("CREATE DATABASE cc_exp")
client = clickhouse_connect.get_client(host="127.0.0.1", database="cc_exp")
```

## Reference

### `get_client` parameters

| Parameter | Default | Purpose |
|---|---|---|
| `host`, `port` | `localhost`, `8123` (`8443` with `secure=True`) | HTTP interface address |
| `username`, `password`, `access_token` | `default`, `""`, — | credentials; the token is for ClickHouse Cloud and JWT |
| `database` | the user's database | default database |
| `secure`, `verify`, `ca_cert`, `client_cert` | `False`, `True`, — | TLS and certificate verification |
| `dsn` | — | connection string `clickhouse://user:pass@host:port/db` |
| `settings` | — | ClickHouse settings for all of the client's queries |
| `compress` | `True` | compression of request and response bodies |
| `connect_timeout`, `send_receive_timeout` | `10`, `300` | timeouts, s |
| `query_retries` | `2` | query retries on a connection failure |
| `query_limit` | `0` | automatic `LIMIT` for queries (0 — none) |
| `session_id`, `autogenerate_session_id` | —, `True` | ClickHouse session for temporary tables and `SET` |
| `tz_mode` | `naive_utc` | how to return `DateTime` (`naive_utc`, `aware`, `schema`) |
| `client_name` | — | added to `User-Agent` and visible in `system.query_log` |
| `dedicated_pool` | `False` | its own HTTP connection pool instead of the shared one |

### Client methods

| Method | Returns | When |
|---|---|---|
| `command` | `int`/`str`/list/summary | DDL, short answers |
| `query` | `QueryResult` (`result_rows`, `result_columns`, `named_results()`, `first_row`, `summary`) | ordinary `SELECT` |
| `query_df`, `query_np`, `query_arrow` | DataFrame, `ndarray`, `pyarrow.Table` | analytics, handing data on |
| `query_rows_stream`, `query_row_block_stream`, `query_column_block_stream`, `query_df_stream`, `query_arrow_stream` | stream (context manager) | large results |
| `insert`, `insert_df`, `insert_arrow` | `QuerySummary` (`written_rows`) | inserting |
| `raw_query`, `raw_insert` | `bytes` / summary | ready-made formats (CSV, JSON, Parquet) without parsing |
| `create_query_context`, `create_insert_context` | context | repeated queries and inserts |
| `ping`, `close` | `bool` / — | checking and closing |

### Module-wide settings

`clickhouse_connect.common.set_setting(name, value)` changes the behavior of the whole process:

| Setting | Default | What it does |
|---|---|---|
| `autogenerate_session_id` | `True` | create a session for every client |
| `naive_datetime_insert` | `local` | how to treat a `datetime` without a time zone on insert: `local` or `server` |
| `invalid_setting_action` | `error` | what to do with an unknown setting: `send`, `drop`, `error` |
| `max_connection_age` | `600` | how many seconds to reuse an HTTP connection |
| `dict_parameter_format` | `json` | how to pass a `dict` in parameters: `json` or `map` |

### Types

| ClickHouse | Python |
|---|---|
| `UUID` | `uuid.UUID` |
| `IPv4`, `IPv6` | `ipaddress.IPv4Address`, `IPv6Address` |
| `Map(K, V)`, `Tuple(...)` | `dict`, `tuple` |
| `DateTime('Europe/Oslo')` | `datetime` with that time zone |
| `Nullable(UInt8)` in `query_df` | pandas `UInt8` with `<NA>` |
| `Nullable(Float64)` in `query_df` | `float64` with `NaN` |

```python
row = client.query("SELECT [1, NULL] AS a, map('k', 1) AS m, (1, 'x') AS t, "
                   "toUUID('00000000-0000-0000-0000-000000000001') AS u, toIPv4('10.0.0.1') AS ip").first_row
print(row)
```

```text
([1, None], {'k': 1}, (1, 'x'), UUID('00000000-0000-0000-0000-000000000001'), IPv4Address('10.0.0.1'))
```

## Internals

### HTTP and the Native format

Each call is an HTTP request to port 8123. The SQL goes in the body or the `query` parameter, settings and server-side parameters go as URL parameters (`max_threads=2`, `param_user=1`), and the session as the `session_id` parameter. The client requests results in the `Native` format — columnar blocks — and parses them straight into Python, NumPy or Arrow columns; for inserts it builds the same kind of blocks. Request bodies are compressed (zstd by default, if the server supports it), and connections come from a shared `urllib3` pool, so clients in one process reuse TCP connections.

### Why `insert` asks the server first

To encode `Native`, the client needs the exact column types. So `insert` runs `DESCRIBE` on the table and then serializes the data according to the types it got. An insert context (`create_insert_context`) stores the result — hence the gain with repeated inserts. For the same reason, a mismatch between data and type (`"abc"` into `UInt32`) is caught on the client, before sending.

### Sessions

`session_id` ties queries into one server context: temporary tables, `SET`, `USE`. The server locks the session for the duration of a query — hence the error on concurrent queries in one session ([advanced theory](advanced.en.md#sessions-temporary-tables-and-threads)).

## Pitfalls

### 1. A naive `datetime` on insert is local time

```python
client.command("CREATE TABLE t (ts DateTime) ENGINE = Memory")
written = datetime(2026, 12, 1, 10, 0)            # no tzinfo
client.insert("t", [[written]], column_names=["ts"])
read = client.query("SELECT ts FROM t").first_row[0]
offset = written.astimezone().utcoffset()         # the local UTC offset of this machine
print(read == written - offset)
```

```text
True
```

**Why:** on insert, a `datetime` without a time zone is treated as the **local time of the client machine** (`naive_datetime_insert = "local"`), and on read it comes back as naive time **in UTC** (`tz_mode = "naive_utc"`). On a machine at UTC+4, an inserted 10:00 comes back as 06:00. Fixes: pass the time with a time zone, read with `tz_mode="aware"`, or switch inserts to the server time zone:

```python
client.command("TRUNCATE TABLE t")
client.insert("t", [[datetime(2026, 12, 1, 10, 0, tzinfo=timezone.utc)]], column_names=["ts"])
print(client.query("SELECT ts FROM t").first_row[0])
print(client.query("SELECT ts FROM t", tz_mode="aware").first_row[0])

common.set_setting("naive_datetime_insert", "server")
client.command("TRUNCATE TABLE t")
client.insert("t", [[written]], column_names=["ts"])
print(client.query("SELECT toString(ts) FROM t").first_row[0])
common.set_setting("naive_datetime_insert", "local")
```

```text
2026-12-01 10:00:00
2026-12-01 10:00:00+00:00
2026-12-01 10:00:00
```

### 2. An unknown setting is an error

```python
from clickhouse_connect.driver.exceptions import DatabaseError
try:
    client.query("SELECT 1", settings={"max_thread": 2})   # typo
except DatabaseError as e:
    print("code: 115" in str(e))
```

```text
True
```

**Why:** settings go to the server, and it rejects unknown ones (`UNKNOWN_SETTING`). This protects against typos; `invalid_setting_action` changes the behavior.

### 3. Client-side parameters are text substitution

The `%(name)s` style escapes the value and inserts it into the SQL on the client; the type is determined by the Python type, not by the column. A `datetime` becomes the string `'2026-12-01 10:00:00'`, and the server performs the comparison with an implicit cast. Server-side parameters `{name:Type}` are explicitly typed and do not change the query text — prefer them.

```python
print(client.query("SELECT %(d)s AS v", parameters={"d": datetime(2026, 12, 1, 10, 0)}).first_row)
print(client.query("SELECT {d:DateTime} AS v", parameters={"d": datetime(2026, 12, 1, 10, 0)}).first_row)
```

```text
('2026-12-01 10:00:00',)
(datetime.datetime(2026, 12, 1, 10, 0),)
```

### 4. `query()` over a large table eats memory

`query()` parses the whole response into Python lists, and every cell becomes a separate object. A million rows of ten columns is ten million objects. For large results use the streaming methods, `query_arrow`, or aggregate on the server.

### 5. `float` into `Decimal`

`Decimal(10, 2)` from the `float` 0.1 + 0.2 is stored as 0.30, but intermediate `float` calculations before the insert are already inexact. For money, pass `decimal.Decimal`.

## Trade-offs and alternatives

| Client | Protocol | When |
|---|---|---|
| `clickhouse-connect` | HTTP + Native | official; pandas/Arrow; works through HTTP proxies and load balancers |
| `clickhouse-driver` | native TCP (9000) | third-party; native protocol, progress; no async out of the box |
| `chdb` | embedded engine | ClickHouse inside the Python process, like `clickhouse-local` |
| SQLAlchemy (`clickhouse-connect` dialect) | HTTP | ORMs and SQLAlchemy-based tools |
| [ClickHouse.Driver](../clickhouse-driver-dotnet/overview.en.md) | HTTP | the same for .NET |

## Interview questions

<details><summary>1. Which protocol does clickhouse-connect use?</summary>

HTTP (8123/8443), with data in the `Native` format, compressed. It does not use the native TCP protocol (9000).

</details>

<details><summary>2. How does `command` differ from `query`?</summary>

`command` is for DDL and short answers (a number, a string, a summary); `query` is for selects and returns a `QueryResult` with typed rows.

</details>

<details><summary>3. Why is inserting one row at a time bad?</summary>

Each insert is an HTTP request and a new data part on the server; thousands of tiny parts load the merges. You need batches or `async_insert`.

</details>

<details><summary>4. Why are server-side parameters better than client-side ones?</summary>

`{name:Type}` are sent separately from the SQL and substituted by the server with an explicit type — injection is impossible and the type is unambiguous. `%(name)s` is escaping and text substitution on the client.

</details>

<details><summary>5. Trap: you inserted 10:00 and read back 06:00. What happened?</summary>

A naive `datetime` on insert is treated as the client's local time (UTC+4) and read back as naive UTC. Pass the time with a time zone or set `naive_datetime_insert = "server"`.

</details>

<details><summary>6. Can one client be used from several threads?</summary>

With a session (the default), no: the server forbids concurrent queries in one session. Use a client per thread or `autogenerate_session_id=False`.

</details>

<details><summary>7. How do you read 100 million rows without running out of memory?</summary>

Streaming methods (`query_row_block_stream`, `query_arrow_stream`) with `with`, or `query_arrow` for a columnar representation, or aggregation on the server.

</details>

<details><summary>8. What is `create_insert_context` for?</summary>

`insert` learns the column types with a query to the server. The context does this once and is reused for the following batches.

</details>

<details><summary>9. How do you get a DataFrame for large data without extra copies?</summary>

`query_arrow` and `pyarrow.Table.to_pandas()` (or Polars): the columns go through without row-by-row conversion into Python objects.

</details>

<details><summary>10. Why did a temporary table "disappear" in another client?</summary>

Temporary tables live in a session; each client has its own session (`session_id`).

</details>

<details><summary>11. What happens with a typo in a setting name?</summary>

The server returns error 115 `UNKNOWN_SETTING`; this is the default behavior (`invalid_setting_action = "error"`).

</details>

<details><summary>12. When would you choose the native protocol over clickhouse-connect?</summary>

When you need execution progress and the closest match to `clickhouse-client` — the third-party `clickhouse-driver`. For pandas/Arrow, working through HTTP proxies and official support — clickhouse-connect.

</details>

## Cheat sheet

```text
connect   c = clickhouse_connect.get_client(host=, port=8123, username=, password=, database=)
read      c.query(sql, parameters={...}).result_rows | named_results() | first_row
          c.query_df / query_arrow / query_row_block_stream (with ...)
write     c.insert(table, rows, column_names=[...]) | insert_df | insert_arrow
params    "WHERE id = {id:UInt32}" + parameters={"id": 7}
settings  get_client(settings={...}) | query(..., settings={...})
threads   one client per thread, or autogenerate_session_id=False
time      datetime(..., tzinfo=timezone.utc) ; tz_mode="aware"
async     await clickhouse_connect.get_async_client(...)   (pip install clickhouse-connect[async])
```

## Related materials

- Back: [advanced theory](advanced.en.md); self-check: [quiz](quiz.en.md), [exercises](exercises.en.md).
- [02 · Data types and schema](../../modules/02-data-types-and-schema/overview.en.md); [05 · Inserting data](../../modules/05-inserting-data/overview.en.md); [10 · Query performance](../../modules/10-query-performance/overview.en.md).

## Sources

- [Python integration with ClickHouse Connect](https://clickhouse.com/docs/integrations/python)
- [clickhouse-connect on GitHub](https://github.com/ClickHouse/clickhouse-connect)
- [HTTP interface](https://clickhouse.com/docs/interfaces/http)
- [Queries with parameters](https://clickhouse.com/docs/interfaces/cli#cli-queries-with-parameters)
