---
title: "clickhouse-connect"
lang: en
track: clickhouse
kind: library
doc: overview
slug: clickhouse-connect
part: 2
levels: [1, 2, 3, 4]
tags: [clickhouse-connect, clickhouse, python, client, pandas, arrow]
versions: "ClickHouse 26.8; clickhouse-connect 1.14.0; Python 3.14"
status: draft
updated: 2026-12-10
---

# clickhouse-connect

🌐 [Русский](overview.ru.md) · **English**

## In short

`clickhouse-connect` is the official ClickHouse client for Python. It works over the HTTP interface (8123/8443), exchanges data in the compressed columnar `Native` format, and returns results as Python tuples, pandas DataFrames, NumPy arrays or Arrow tables. It supports streaming reads, inserts from pandas and Arrow, server-side parameters, sessions and an async client.

## Key ideas

- `get_client(...)` creates a client; `command` is for DDL, `query` for selects, `insert` for batch inserts.
- Values are passed as server-side parameters `{name:Type}`.
- Insert in batches: one insert is one data part on the server.
- Large results go through streaming methods or `query_arrow`.
- By default the client holds a session: one client per thread (or `autogenerate_session_id=False`).
- A `datetime` without a time zone is treated as local time on insert but read back as UTC — pass time with a time zone.

## Minimal example

```python
import clickhouse_connect

client = clickhouse_connect.get_client(host="127.0.0.1")
result = client.query("SELECT number, number * {k:UInt8} AS scaled FROM numbers(3)", parameters={"k": 10})
print(result.column_names, result.result_rows)
```

```text
('number', 'scaled') [(0, 0), (1, 10), (2, 20)]
```

## When to use it and when not

- ✅ Python applications and services, ETL, data loading.
- ✅ Analytics in pandas, Polars, Jupyter — via `query_df`/`query_arrow`.
- ✅ Environments where only HTTP is available (proxies, load balancers, ClickHouse Cloud).
- ❌ Ad-hoc manual queries and file loading — [clickhouse-client](../../tools/clickhouse-client/overview.en.md) is faster.
- ❌ .NET applications — [ClickHouse.Driver](../clickhouse-driver-dotnet/overview.en.md).

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | connecting, `command` and `query`, inserting, results and types, parameters, errors |
| [2. Advanced](advanced.en.md) | pandas and Arrow, streaming reads, settings, the insert context, sessions and threads, the async client, raw formats |
| [3. Expert](expert.en.md) | reference of parameters and methods, HTTP and `Native`, time zones, pitfalls, interview questions |
| [4. Self-check](quiz.en.md) | [quiz](quiz.en.md) and [exercises](exercises.en.md) |

## Related materials

- Modules: [01 · ClickHouse basics](../../modules/01-clickhouse-basics/overview.en.md); [05 · Inserting data](../../modules/05-inserting-data/overview.en.md); [02 · Data types and schema](../../modules/02-data-types-and-schema/overview.en.md).
- Nearby: [clickhouse-client](../../tools/clickhouse-client/overview.en.md); [ClickHouse.Driver](../clickhouse-driver-dotnet/overview.en.md); recipes for [log analytics](../../recipes/log-analytics/overview.en.md) and [product analytics](../../recipes/product-analytics/overview.en.md).
- Other tracks: [Python: data analysis](../../../python/modules/21-data-analysis/overview.en.md); [redis-py](../../../redis/libraries/redis-py/overview.en.md) — a client for another database with similar techniques.
