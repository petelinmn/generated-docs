---
title: "clickhouse-connect: basics"
lang: en
track: clickhouse
kind: library
doc: basics
slug: clickhouse-connect
part: 2
tags: [clickhouse-connect, clickhouse, python, client]
versions: "ClickHouse 26.8; clickhouse-connect 1.14.0; Python 3.14"
status: draft
updated: 2026-12-10
---

# clickhouse-connect: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [01 · ClickHouse basics](../../modules/01-clickhouse-basics/overview.en.md); [05 · Inserting data](../../modules/05-inserting-data/overview.en.md) · **Time:** ~45 min

All output was produced on ClickHouse 26.8.54.12 (the `clickhouse` container from the [track overview](../../overview.en.md)) and clickhouse-connect 1.14.0 on Python 3.14.

## Why it matters

`clickhouse-connect` is the official ClickHouse client for Python. It works over the HTTP interface (port 8123, or 8443 with TLS), transfers data in the columnar `Native` format with compression, and turns results into Python objects, or, if you like, into pandas DataFrames, NumPy arrays or Arrow tables. ClickHouse integrations with Superset and other tools are built on it too.

## Installation and connection

```text
pip install clickhouse-connect           # or: uv add clickhouse-connect
pip install "clickhouse-connect[async]"  # with the asyncio client (aiohttp)
```

```python
import clickhouse_connect
from datetime import date, datetime, timezone
from decimal import Decimal

admin = clickhouse_connect.get_client(host="127.0.0.1", port=8123, username="default", password="")
admin.command("DROP DATABASE IF EXISTS cc_docs")
admin.command("CREATE DATABASE cc_docs")

client = clickhouse_connect.get_client(host="127.0.0.1", database="cc_docs")
print(client.ping(), client.server_version)
```

```text
True 26.8.54.12
```

`get_client` checks the connection right away and learns the server version and time zone. A connection string works too: `get_client(dsn="clickhouse://default:@127.0.0.1:8123/cc_docs")`.

## `command` and `query`

The client has two main read methods:

- `command(sql)` — for DDL and queries with a short answer. It returns a number, a string or a list of strings, and for DDL an execution summary.
- `query(sql)` — for `SELECT`. It returns a `QueryResult` object holding the result in Python types.

```python
client.command("""
    CREATE TABLE events (
        ts     DateTime,
        day    Date,
        user   UInt32,
        kind   LowCardinality(String),
        amount Decimal(10, 2),
        tags   Array(String),
        promo  Nullable(String)
    ) ENGINE = MergeTree ORDER BY (kind, ts)
""")
print(client.command("SELECT count() FROM events"), client.command("SELECT 1, 'two'"))
```

```text
0 ['1', 'two']
```

## Inserting

`insert(table, data, column_names=...)` takes a list of rows (each a list of values) and sends them in **a single request** in the `Native` format. It returns a summary that includes the number of rows written:

```python
utc = timezone.utc
rows = [
    [datetime(2026, 12, 1, 10, 0, tzinfo=utc), date(2026, 12, 1), 1, "view", Decimal("0"), ["home"], None],
    [datetime(2026, 12, 1, 10, 5, tzinfo=utc), date(2026, 12, 1), 1, "buy", Decimal("19.99"), [], "WINTER"],
    [datetime(2026, 12, 1, 11, 0, tzinfo=utc), date(2026, 12, 1), 2, "view", Decimal("0"), ["home", "sale"], None],
]
summary = client.insert("events", rows,
                        column_names=["ts", "day", "user", "kind", "amount", "tags", "promo"])
print(summary.written_rows)
```

```text
3
```

Insert in batches of thousands of rows at a time: each insert creates a new data part on the server ([05 · Inserting data](../../modules/05-inserting-data/overview.en.md)). The time is passed with a time zone (`tzinfo=utc`); why that matters is covered in the [expert theory](expert.en.md#1-a-naive-datetime-on-insert-is-local-time).

## Query result

```python
result = client.query("SELECT ts, user, kind, amount, tags, promo FROM events ORDER BY ts")
print(result.column_names)
print(result.row_count)
for row in result.result_rows:
    print(row)
print(result.first_row[2])
print(next(result.named_results()))
```

```text
('ts', 'user', 'kind', 'amount', 'tags', 'promo')
3
(datetime.datetime(2026, 12, 1, 10, 0), 1, 'view', Decimal('0.00'), ['home'], None)
(datetime.datetime(2026, 12, 1, 10, 5), 1, 'buy', Decimal('19.99'), [], 'WINTER')
(datetime.datetime(2026, 12, 1, 11, 0), 2, 'view', Decimal('0.00'), ['home', 'sale'], None)
view
{'ts': datetime.datetime(2026, 12, 1, 10, 0), 'user': 1, 'kind': 'view', 'amount': Decimal('0.00'), 'tags': ['home'], 'promo': None}
```

| ClickHouse type | Python type |
|---|---|
| `UInt*`, `Int*` | `int` |
| `Float*` | `float` |
| `Decimal(P, S)` | `decimal.Decimal` |
| `String`, `LowCardinality(String)` | `str` |
| `Date`, `Date32` | `datetime.date` |
| `DateTime`, `DateTime64` | `datetime.datetime` (naive, in UTC by default) |
| `Array(T)` | `list` |
| `Nullable(T)` | a value or `None` |
| `Map(K, V)`, `Tuple(...)` | `dict`, `tuple` |

`result_rows` is a list of tuples, `named_results()` a generator of dicts, `first_row` the first row, and `column_names` and `column_types` describe the columns.

## Query parameters

Values are passed as parameters rather than pasted into the text. The recommended way is **server-side** parameters `{name:Type}`: the value travels separately from the SQL, and the server substitutes it with the given type.

```python
result = client.query(
    "SELECT kind, count() AS n FROM events WHERE user = {user:UInt32} AND kind != {skip:String} GROUP BY kind ORDER BY kind",
    parameters={"user": 1, "skip": "x'; DROP TABLE events; --"},
)
print(result.result_rows)
```

```text
[('buy', 1), ('view', 1)]
```

The string with a quote and an injection attempt stayed just a string. There is also a client-side style, `%(name)s`: the client escapes the value itself and inserts it into the query text. It is handy for lists (`IN %(ids)s`), but server-side parameters are more reliable.

## Errors

A server error becomes a `clickhouse_connect.driver.exceptions.DatabaseError` carrying the ClickHouse code and message:

```python
from clickhouse_connect.driver.exceptions import DatabaseError

try:
    client.query("SELECT * FROM no_such_table")
except DatabaseError as e:
    print(type(e).__name__, "UNKNOWN_TABLE" in str(e))
    print(str(e).splitlines()[0][:57])
```

```text
DatabaseError True
Received ClickHouse exception, code: 60, server response:
```

## Common beginner mistakes

- ❌ Inserting one row at a time in a loop → ✅ one `insert` for thousands of rows.
- ❌ Building SQL with f-strings → ✅ `parameters` and `{name:Type}`.
- ❌ `query()` for `CREATE TABLE` → ✅ `command()`; `query()` is for results as rows.
- ❌ Passing a `float` into a `Decimal` column and being surprised by rounding → ✅ `decimal.Decimal("19.99")`.
- ❌ Passing a "naive" `datetime` without a time zone → ✅ `datetime(..., tzinfo=timezone.utc)`.

## Related materials

- Next: [advanced theory](advanced.en.md) — pandas and Arrow, streaming reads, settings, sessions, the async client.
- [04 · Queries and aggregations](../../modules/04-queries-and-aggregations/overview.en.md); [05 · Inserting data](../../modules/05-inserting-data/overview.en.md).
- Command-line client: [clickhouse-client](../../tools/clickhouse-client/overview.en.md).
