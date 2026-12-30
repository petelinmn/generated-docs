---
title: "Data pipelines: basics"
lang: en
track: data-engineering
kind: module
doc: basics
slug: 01-data-pipelines
part: 1
tags: [data-engineering, etl, elt, batch-processing, stream-processing, idempotency]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Data pipelines: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [SQL](../../../sql/overview.en.md): `SELECT`, `INSERT`, `GROUP BY` · **Time:** ~3 h

## What this module is about

In the Tea Shop orders live in the shop database, payments at the payment provider, advertising costs in the marketer's spreadsheet. Every morning the owner wants to see yesterday's revenue and the return on advertising. One can assemble that by hand for a week, then people stop doing it.

By the end you can split a task into pipeline stages, choose between batch and stream processing and write a load that is safe to rerun.

## The model

A pipeline is like a water supply: sources, treatment, a reservoir and taps. The user opens a tap and does not think about pipes until the water stops or turns cloudy.

```mermaid
flowchart LR
  A["shop database"] --> E["extract"]
  B["payment provider API"] --> E
  C["marketing spreadsheet"] --> E
  E --> R["raw data"] --> T["transform"] --> M["marts"] --> D["dashboard"]
```

## Key concepts

**A source** is the system where data is born: an application database, an external API, files, an event stream. It belongs to other people and changes without warning.

**A sink** is where data is put: a warehouse, a data lake, a search index.

**A data warehouse** (DWH) is a separate database for analytics. Heavy reports must not slow down the database that takes orders.

**A data mart** is a ready table for particular questions, for example revenue by day and city.

**ETL** (extract, transform, load): data is cleaned before being written to the warehouse.

**ELT**: extract, load raw, transform inside the warehouse.

**Batch processing** runs on a schedule over a portion of data. **Stream processing** handles events as they arrive.

**Idempotency** is the property of an operation: doing it twice is the same as doing it once.

## The stages by example

| Stage | Question | In the Tea Shop |
|---|---|---|
| extraction | what changed since last time? | yesterday's orders |
| raw layer | what exactly did the source send? | a copy of the provider's response |
| transformation | how to bring it to one form? | currency, time zone, duplicates |
| mart | what question do we answer? | revenue by day |
| check | can it be trusted? | the number of orders is not zero |

The raw layer looks like a needless cost until an error is found in the transformation. With it you fix the code and recompute; without it you have to ask the source for the data again, and it may no longer give it.

## Running again

Any pipeline is sooner or later run again: the network failed, a server restarted, someone pressed a button twice. Compare two loads of daily revenue.

```python
import duckdb

con = duckdb.connect()
con.execute("CREATE TABLE source_orders (id INTEGER, customer VARCHAR, total DECIMAL(10,2), created DATE)")
con.execute("""INSERT INTO source_orders VALUES
 (1,'anna',12.50,'2026-03-01'), (2,'boris',7.00,'2026-03-01'), (3,'anna',30.00,'2026-03-02')""")
con.execute("CREATE TABLE daily_sales (day DATE, orders INTEGER, revenue DECIMAL(10,2))")

def load_append(day):
    con.execute("INSERT INTO daily_sales SELECT created, count(*), sum(total) FROM source_orders WHERE created = ? GROUP BY created", [day])

def load_replace(day):
    con.execute("BEGIN")
    con.execute("DELETE FROM daily_sales WHERE day = ?", [day])
    load_append(day)
    con.execute("COMMIT")

def show(title):
    rows = con.execute("SELECT day, orders, revenue FROM daily_sales ORDER BY day").fetchall()
    print(title, [(str(d), o, float(r)) for d, o, r in rows])

load_append("2026-03-01")
load_append("2026-03-01")          # the job was retried
show("append, run twice: ")

con.execute("DELETE FROM daily_sales")
load_replace("2026-03-01")
load_replace("2026-03-01")
show("replace, run twice:")

con.execute("INSERT INTO source_orders VALUES (4,'vera',5.00,'2026-03-01')")   # a late order
load_replace("2026-03-01")
show("after a late order:")
```

```text
append, run twice:  [('2026-03-01', 2, 19.5), ('2026-03-01', 2, 19.5)]
replace, run twice: [('2026-03-01', 2, 19.5)]
after a late order: [('2026-03-01', 3, 24.5)]
```

Reading it:

- Appending (`INSERT`) created a second row for the same day on retry: revenue on the dashboard doubled.
- Replacing the period (delete the day and write it again in one transaction) gave the same result on retry.
- A late order is taken into account by simply rerunning the same day: 3 orders instead of 2.
- The transaction matters: without it a report would see an empty day between the delete and the insert.

The day in this load is a parameter, not computed as "yesterday" inside the code. So the same code recomputes any past day.

## Batch or stream

| Criterion | Batch | Stream |
|---|---|---|
| delay | minutes to a day | seconds |
| complexity | low: run, check | order, duplicates, state |
| fixing an error | rerun the period | replay events |
| example | the morning report | blocking a suspicious payment |

The question to choose by: what changes in the actions of people or programs if the data arrives an hour earlier? If nothing — it is a batch.

## ETL or ELT

| | ETL | ELT |
|---|---|---|
| where transformation happens | a separate process | SQL in the warehouse |
| raw data | often not kept | kept |
| when it fits | personal data must be removed before writing; a weak warehouse | a powerful warehouse, analysts write SQL |

In analytical warehouses ELT now prevails; its transformation tool is [dbt](../06-transformations-with-dbt/overview.en.md).

## When a pipeline is not needed

- One source and a light report: a view or a query to a replica.
- A one-off question: a script without a schedule.
- Another service needs the data at once: that is integration through an [API or a queue](../../../kafka/overview.en.md), not an analytical pipeline.

## Try it yourself

<details>
<summary>Remove <code>BEGIN</code> and <code>COMMIT</code> and interrupt the program between <code>DELETE</code> and the insert.</summary>

The day stays deleted: each statement is committed on its own. With a transaction the delete would be rolled back.

</details>

<details>
<summary>Replace period replacement with <code>TRUNCATE</code> of the whole table and a full reload.</summary>

Also idempotent and simpler, but it gets slow as history grows, and past days vanish if the source no longer keeps them.

</details>

<details>
<summary>Add an order for 2 March and rerun only 1 March.</summary>

2 March does not appear in the mart: every period is loaded by its own run.

</details>

## Beginner mistakes

- ❌ Reports straight over the application's production database.
- ❌ "Yesterday" computed inside the code, so the past cannot be recomputed.
- ❌ Loading by appending only.
- ❌ Not keeping what the source sent.
- ❌ Learning about a failure from the director.

## Summary

- A pipeline: extract, keep raw, transform, check, serve.
- Batch is the default choice.
- The period is a parameter, a rerun is safe.
- Raw data lets you fix the past.

**Next:** in what form to store raw data — [module 02](../02-file-formats/overview.en.md). Layers and failure handling are in [advanced theory](advanced.en.md).

## Related materials

- [SQL: transactions](../../../sql/overview.en.md)
- [ClickHouse](../../../clickhouse/overview.en.md)

## Sources

- [Apache Airflow: Core concepts](https://airflow.apache.org/docs/apache-airflow/stable/core-concepts/overview.html)
- [dbt: What is dbt](https://docs.getdbt.com/docs/introduction)
- [DuckDB: Transaction management](https://duckdb.org/docs/stable/sql/statements/transactions)
