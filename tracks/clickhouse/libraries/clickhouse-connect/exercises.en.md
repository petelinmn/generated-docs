---
title: "Exercises: clickhouse-connect"
lang: en
track: clickhouse
kind: library
doc: exercises
slug: clickhouse-connect
part: 2
tags: [clickhouse-connect, clickhouse, python]
status: draft
updated: 2026-12-10
---

# Exercises: clickhouse-connect

🌐 [Русский](exercises.ru.md) · **English**

> The exercises run against the server from the [track overview](../../overview.en.md) with clickhouse-connect 1.14. Hints and solutions are under spoilers.

Starter code:

```python
import clickhouse_connect
from datetime import datetime, timezone

admin = clickhouse_connect.get_client(host="127.0.0.1")
admin.command("DROP DATABASE IF EXISTS cc_ex")
admin.command("CREATE DATABASE cc_ex")
client = clickhouse_connect.get_client(host="127.0.0.1", database="cc_ex")
client.command("CREATE TABLE orders (ts DateTime, city LowCardinality(String), qty UInt32) "
               "ENGINE = MergeTree ORDER BY (city, ts)")
```

## 1. Inserting dicts

The application hands over orders as a list of dicts. Insert them in one call and print the sum of `qty` per city.

```python
events = [
    {"ts": datetime(2026, 12, 1, 9, 0, tzinfo=timezone.utc), "city": "Oslo", "qty": 2},
    {"ts": datetime(2026, 12, 1, 9, 5, tzinfo=timezone.utc), "city": "Riga", "qty": 1},
    {"ts": datetime(2026, 12, 1, 9, 9, tzinfo=timezone.utc), "city": "Oslo", "qty": 5},
]
```

<details><summary>Hint</summary>

`insert` expects rows as lists plus `column_names`. See [inserting](basics.en.md#inserting).

</details>

<details><summary>Solution</summary>

```python
cols = ["ts", "city", "qty"]
client.insert("orders", [[e[c] for c in cols] for e in events], column_names=cols)
print(client.query("SELECT city, sum(qty) FROM orders GROUP BY city ORDER BY city").result_rows)
```

```text
[('Oslo', 7), ('Riga', 1)]
```

</details>

## 2. A report with parameters

Write `cities_with_at_least(min_qty)`: the cities where the total `qty` is at least `min_qty`. Pass the value as a server-side parameter.

<details><summary>Hint</summary>

`HAVING sum(qty) >= {min_qty:UInt32}` and `parameters=`. See [parameters](basics.en.md#query-parameters).

</details>

<details><summary>Solution</summary>

```python
def cities_with_at_least(min_qty):
    result = client.query(
        "SELECT city FROM orders GROUP BY city HAVING sum(qty) >= {min_qty:UInt32} ORDER BY city",
        parameters={"min_qty": min_qty},
    )
    return [row[0] for row in result.result_rows]

print(cities_with_at_least(1), cities_with_at_least(5))
```

```text
['Oslo', 'Riga'] ['Oslo']
```

</details>

## 3. Loading in batches

Generate 2000 orders and insert them in batches of 500 rows using an insert context. Sum `written_rows` over all batches.

<details><summary>Hint</summary>

`client.create_insert_context("orders", column_names=[...])`, then `ctx.data = batch` and `client.insert(context=ctx)`. See [the insert context](advanced.en.md#repeated-inserts-the-context).

</details>

<details><summary>Solution</summary>

```python
start = datetime(2026, 12, 2, tzinfo=timezone.utc)
rows = [[start, ["Oslo", "Riga", "Bern"][i % 3], i % 7] for i in range(2000)]

ctx = client.create_insert_context("orders", column_names=["ts", "city", "qty"])
written = 0
for i in range(0, len(rows), 500):
    ctx.data = rows[i:i + 500]
    written += client.insert(context=ctx).written_rows
print(written, client.command("SELECT count() FROM orders"))
```

```text
2000 2003
```

</details>

## 4. Streaming aggregation

Without loading all rows into memory, compute the sum of `qty` over all orders on the client with a streaming method and compare it with `sum()` on the server.

<details><summary>Hint</summary>

`with client.query_row_block_stream(...) as stream:` and a loop over the blocks. See [streaming reads](advanced.en.md#streaming-reads).

</details>

<details><summary>Solution</summary>

```python
total = 0
with client.query_row_block_stream("SELECT qty FROM orders") as stream:
    for block in stream:
        total += sum(row[0] for row in block)
print(total, client.command("SELECT sum(qty) FROM orders"))
```

```text
6003 6003
```

</details>

## 5. Time without surprises

Insert an order at `2026-12-03 08:30` UTC so that the result does not depend on the machine's time zone, and read it back as a time-zone-aware `datetime`. Make sure the value read equals the value written.

<details><summary>Hint</summary>

`tzinfo=timezone.utc` on insert and `tz_mode="aware"` on read. See [the time zone pitfall](expert.en.md#1-a-naive-datetime-on-insert-is-local-time).

</details>

<details><summary>Solution</summary>

```python
moment = datetime(2026, 12, 3, 8, 30, tzinfo=timezone.utc)
client.insert("orders", [[moment, "Oslo", 1]], column_names=["ts", "city", "qty"])
read = client.query("SELECT max(ts) FROM orders", tz_mode="aware").first_row[0]
print(read, read == moment)
```

```text
2026-12-03 08:30:00+00:00 True
```

</details>
