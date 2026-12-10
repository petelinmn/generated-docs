---
title: "clickhouse-connect: advanced"
lang: en
track: clickhouse
kind: library
doc: advanced
slug: clickhouse-connect
part: 2
tags: [clickhouse-connect, clickhouse, python, pandas, arrow, asyncio]
versions: "ClickHouse 26.8; clickhouse-connect 1.14.0; Python 3.14"
status: draft
updated: 2026-12-10
---

# clickhouse-connect: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md); [Python: data analysis](../../../python/modules/21-data-analysis/overview.en.md) · **Time:** ~1.5 h

All output was produced on ClickHouse 26.8.54.12, clickhouse-connect 1.14.0, pandas 3.1 and pyarrow 26 on Python 3.14.

```python
import clickhouse_connect, asyncio, threading
from datetime import datetime, timezone

admin = clickhouse_connect.get_client(host="127.0.0.1")
admin.command("DROP DATABASE IF EXISTS cc_adv")
admin.command("CREATE DATABASE cc_adv")
client = clickhouse_connect.get_client(host="127.0.0.1", database="cc_adv")
client.command("CREATE TABLE sales (day Date, city LowCardinality(String), qty UInt32, price Float64) "
               "ENGINE = MergeTree ORDER BY (city, day)")
```

## pandas

`insert_df` inserts a DataFrame (column names are taken from it), and `query_df` returns the result as a DataFrame:

```python
import pandas as pd

df = pd.DataFrame({
    "day": pd.to_datetime(["2026-12-01", "2026-12-01", "2026-12-02", "2026-12-02"]),
    "city": ["Oslo", "Riga", "Oslo", "Oslo"],
    "qty": [2, 1, 10, 1],
    "price": [12.5, 11.0, 1.2, 12.5],
})
print(client.insert_df("sales", df).written_rows)

report = client.query_df("SELECT city, sum(qty) AS items, round(sum(qty * price), 2) AS revenue "
                         "FROM sales GROUP BY city ORDER BY city")
print(report)
print(report["items"].dtype, report["revenue"].dtype)
```

```text
4
   city  items  revenue
0  Oslo     13     49.5
1  Riga      1     11.0
uint64 float64
```

The `UInt64` column from `sum()` became `uint64`, and `Float64` became `float64`. For `Nullable` columns, `query_df(..., use_extended_dtypes=True)` gives pandas extension types with `pd.NA` instead of `NaN`/`None`.

## Arrow

`query_arrow` returns a `pyarrow.Table` without converting rows into Python objects one by one, so for large result sets it is the fastest route into Polars, DuckDB or Parquet. The reverse direction is `insert_arrow`:

```python
table = client.query_arrow("SELECT city, qty FROM sales ORDER BY city, qty")
print(table.num_rows, table.column_names)
print(table.column("qty").to_pylist())
```

```text
4 ['city', 'qty']
[1, 2, 10, 1]
```

## Streaming reads

`query()` keeps the whole result in memory. For large result sets there are streaming methods: they read the response block by block as it arrives. A stream must be closed, so it is used in a `with` block:

```python
total = 0
with client.query_row_block_stream("SELECT number FROM numbers(1000000)") as stream:
    for block in stream:            # a block is a list of rows
        total += sum(row[0] for row in block)
print(total)

with client.query_rows_stream("SELECT number FROM numbers(3)") as stream:
    print([row for row in stream])
```

```text
499999500000
[(0,), (1,), (2,)]
```

There are also `query_column_block_stream` (blocks by column), `query_df_stream` (blocks as DataFrames) and `query_arrow_stream`.

## Settings

ClickHouse settings are passed as a dict, either for the whole client at creation time or for a single query:

```python
limited = clickhouse_connect.get_client(host="127.0.0.1", settings={"max_threads": 2})
print(limited.command("SELECT getSetting('max_threads')"))
print(client.command("SELECT getSetting('max_threads')", settings={"max_threads": 1}))
print(client.query("SELECT getSetting('max_execution_time')", settings={"max_execution_time": 5}).first_row)
```

```text
2
1
(5.0,)
```

`max_execution_time` is a setting in seconds with a fractional part, which is why `getSetting` returned a `float`.

The server batches frequent small inserts from many processes itself: in ClickHouse 26.8 asynchronous inserts are on by default (`async_insert = 1`, `wait_for_async_insert = 1`). If they were turned off on the server, you can enable them for your own inserts: `client.insert(..., settings={"async_insert": 1, "wait_for_async_insert": 1})` ([05 · Inserting data](../../modules/05-inserting-data/overview.en.md)).

## Repeated inserts: the context

Each `insert` first asks the server for the column types. If you insert into the same table many times, an insert context does this once, and afterwards only the data changes. Data can also be passed by column (`column_oriented=True`):

```python
client.command("CREATE TABLE kv (id UInt32, name String) ENGINE = MergeTree ORDER BY id")
client.insert("kv", [[1, 2, 3], ["a", "b", "c"]], column_names=["id", "name"], column_oriented=True)

ctx = client.create_insert_context("kv", column_names=["id", "name"])
for batch in ([[4, "d"], [5, "e"]], [[6, "f"]]):
    ctx.data = batch
    client.insert(context=ctx)
print(client.command("SELECT count() FROM kv"))
print(client.query("SELECT id FROM kv ORDER BY id", column_oriented=True).result_columns)
```

```text
6
[[1, 2, 3, 4, 5, 6]]
```

## Sessions, temporary tables and threads

By default the client creates a ClickHouse **session** (`autogenerate_session_id=True`): temporary tables and `SET` survive between calls of this client but are invisible to others.

```python
client.command("CREATE TEMPORARY TABLE picks (id UInt32)")
client.command("INSERT INTO picks VALUES (2), (5)")
print(client.command("SELECT count() FROM kv WHERE id IN picks"))
```

```text
2
```

The server does not allow two queries to run at the same time in one session, so a single client with a session cannot be shared between threads:

```python
errors = []
def work(c):
    try:
        c.query("SELECT sleep(0.3)")
    except Exception as e:
        errors.append(str(e)[:61])

def run_two(c):
    errors.clear()
    threads = [threading.Thread(target=work, args=(c,)) for _ in range(2)]
    for t in threads: t.start()
    for t in threads: t.join()
    return errors

print(run_two(client))
shared = clickhouse_connect.get_client(host="127.0.0.1", autogenerate_session_id=False)
print(run_two(shared))
```

```text
['Attempt to execute concurrent queries within the same session']
[]
```

The rule: one client per thread, or a shared client with `autogenerate_session_id=False` (then there are no temporary tables between calls).

## Async client

With the `clickhouse-connect[async]` extra, an asyncio client is available. `get_async_client` is a coroutine; the methods are the same but awaited:

```python
async def main():
    aclient = await clickhouse_connect.get_async_client(host="127.0.0.1", database="cc_adv")
    results = await asyncio.gather(*(
        aclient.query("SELECT sum(qty) FROM sales WHERE city = {c:String}", parameters={"c": city})
        for city in ["Oslo", "Riga"]
    ))
    print([r.first_row[0] for r in results])
    await aclient.close()

asyncio.run(main())
```

```text
[13, 1]
```

## Raw queries and formats

`raw_query` returns the server response in any format as `bytes`, unparsed — handy for passing CSV or JSON along as is. `raw_insert` sends ready-made bytes in the given format:

```python
print(client.raw_query("SELECT id, name FROM kv ORDER BY id LIMIT 2", fmt="CSV"))
client.raw_insert("kv", ["id", "name"], insert_block=b"7,g\n8,h\n", fmt="CSV")
print(client.command("SELECT max(id) FROM kv"))
```

```text
b'1,"a"\n2,"b"\n'
8
```

## Common mistakes

- ❌ `query()` over millions of rows → ✅ streaming methods or `query_arrow`.
- ❌ One client for all web server threads → ✅ a client per thread or `autogenerate_session_id=False`.
- ❌ Forgetting `with` on a streaming query → ✅ an unclosed stream holds the HTTP connection.
- ❌ Running `pip install clickhouse-connect` and expecting the async client → ✅ the `[async]` extra.
- ❌ Many small `insert` calls from different processes → ✅ batches on the client or `async_insert`.

## Related materials

- Back: [basics](basics.en.md). Next: [expert theory](expert.en.md).
- [05 · Inserting data](../../modules/05-inserting-data/overview.en.md); [10 · Query performance](../../modules/10-query-performance/overview.en.md).
- Other tracks: [Python: data analysis](../../../python/modules/21-data-analysis/overview.en.md); [Python: asyncio](../../../python/modules/14-asyncio/overview.en.md).
