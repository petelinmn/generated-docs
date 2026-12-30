---
title: "Warehouse modeling: basics"
lang: en
track: data-engineering
kind: module
doc: basics
slug: 03-data-warehouse-modeling
part: 1
tags: [data-engineering, data-warehouse, dimensional-modeling, star-schema, scd, olap]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Warehouse modeling: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [SQL](../../../sql/overview.en.md): `JOIN`, `GROUP BY` · **Time:** ~4 h

## What this module is about

A buyer, Anna, moved from Riga to Tartu. The shop database now holds one address for Anna — the new one. The question "how much was sold in Riga in February" suddenly gives a different number than a month ago, although February ended long ago.

By the end you can design fact and dimension tables and keep the history of changes.

## The model

A fact is a line of a receipt: what, when, how much. Dimensions are the reference books around it: who the buyer is, which item, which day. The receipt in the centre, the books as rays — a **star**.

```mermaid
erDiagram
  DIM_CUSTOMER ||--o{ FACT_SALES : buys
  DIM_PRODUCT ||--o{ FACT_SALES : sold
  DIM_DATE ||--o{ FACT_SALES : on
  FACT_SALES {
    int order_id
    int customer_key
    int product_key
    date order_date
    decimal amount
  }
```

## Key concepts

**OLTP** is operational processing: many short writes and reads by key. **OLAP** is analytical: a few heavy queries over millions of rows.

**Normalization** keeps each piece of knowledge once. Good for OLTP; in analytics it turns into a dozen joins.

**A fact table** holds events with numbers: sales, payments, visits.

**A dimension** holds descriptions used to filter and group.

**Grain** is what one fact row means: "one order line" or "one order".

**A surrogate key** is the dimension row's own key, independent of the source identifier.

**SCD** (slowly changing dimension) is the rule for what to do when an attribute changes.

## The design order

1. Choose the process: sales.
2. Declare the grain: one order line.
3. Choose dimensions: date, customer, product.
4. Choose facts: quantity, amount.

Grain first. If line rows and order rows are mixed in one table, any sum becomes wrong.

## SCD types

| Type | What we do on a move | History |
|---|---|---|
| 1 | overwrite the city | lost |
| 2 | close the old row, add a new one | full |
| 3 | a "previous city" column | one step |

With type 2 one `customer_id` has several rows with different `customer_key`, which is why a surrogate key is needed: a fact refers to the version valid at the moment of sale.

## One sale, two answers

```python
import duckdb

con = duckdb.connect()
con.execute("""
CREATE TABLE dim_customer (customer_key INTEGER, customer_id VARCHAR, city VARCHAR,
                           valid_from DATE, valid_to DATE, is_current BOOLEAN);
CREATE TABLE fact_sales (order_id INTEGER, customer_key INTEGER, order_date DATE, amount DECIMAL(10,2));
INSERT INTO dim_customer VALUES
 (1, 'anna', 'Riga',  '2025-01-01', '2026-03-01', false),
 (2, 'anna', 'Tartu', '2026-03-01', '9999-12-31', true),
 (3, 'boris','Riga',  '2025-01-01', '9999-12-31', true);
INSERT INTO fact_sales VALUES
 (10, 1, '2026-02-10', 40), (11, 3, '2026-02-15', 10), (12, 2, '2026-03-05', 25);
""")

print("by city at the time of sale:")
for row in con.execute("""SELECT d.city, sum(f.amount) FROM fact_sales f
    JOIN dim_customer d USING (customer_key) GROUP BY d.city ORDER BY d.city""").fetchall():
    print("  ", row[0], float(row[1]))

print("by the customer's current city:")
for row in con.execute("""SELECT now.city, sum(f.amount) FROM fact_sales f
    JOIN dim_customer d USING (customer_key)
    JOIN dim_customer now ON now.customer_id = d.customer_id AND now.is_current
    GROUP BY now.city ORDER BY now.city""").fetchall():
    print("  ", row[0], float(row[1]))

print("join on customer_id by mistake:",
      float(con.execute("""SELECT sum(f.amount) FROM fact_sales f
          JOIN dim_customer d0 USING (customer_key)
          JOIN dim_customer d ON d.customer_id = d0.customer_id""").fetchone()[0]))
```

```text
by city at the time of sale:
   Riga 50.0
   Tartu 25.0
by the customer's current city:
   Riga 10.0
   Tartu 65.0
join on customer_id by mistake: 140.0
```

Reading it:

- Anna bought for 40 while living in Riga and for 25 already in Tartu. A join by `customer_key` assigns each sale to the city of that time.
- If "the current city of all Anna's purchases" is needed, that is a second join by `customer_id` and `is_current`. Both answers are right — they are different questions.
- A join by `customer_id` with no condition on the version multiplied rows: 140 instead of 75. The query neither failed nor warned.

The last one is the most common mistake in warehouses. The check: the sum after a join must match the sum over the fact table.

## A star or something else

| Schema | Plus | Minus |
|---|---|---|
| star | simple queries, clear to analysts | repetition in dimensions |
| snowflake | normalized dimensions | more joins |
| one wide table | no joins | duplicates, hard to change |
| normalized (3NF) | no contradictions | complex for reports |

In columnar warehouses repetition compresses well, so denormalization is cheap.

## When not needed

A small project with one database: [views](../../../sql/overview.en.md) give the same convenient "tables" without loading. Dimensional modeling pays off when there are several sources and consumers and history matters.

## Try it yourself

<details>
<summary>Replace type 2 with type 1: leave Anna one row with Tartu.</summary>

All 65 go to Tartu, and the February report changes retroactively.

</details>

<details>
<summary>Add a sale with <code>customer_key = 99</code>.</summary>

An inner join silently drops it, and the sum by city becomes smaller than the sum of facts. That is why an "unknown customer" row is created.

</details>

<details>
<summary>Join by date: <code>order_date BETWEEN valid_from AND valid_to</code>.</summary>

On the day of the move both rows match: `BETWEEN` includes both bounds. A half-open interval `>= valid_from AND < valid_to` is needed.

</details>

## Beginner mistakes

- ❌ Not declaring the grain.
- ❌ Adding daily stock levels like revenue.
- ❌ Using the source identifier instead of a surrogate key with SCD 2.
- ❌ `NULL` in a fact's foreign key.
- ❌ Not reconciling sums after joins.

## Summary

- Facts are the numbers of events, dimensions their context.
- Grain is defined before columns.
- SCD 2 keeps the past.
- Joins are checked by reconciling sums.

**Next:** how to fill these tables without rereading everything each time — [module 04](../04-loading-strategies/overview.en.md). Kinds of facts are in [advanced theory](advanced.en.md).

## Related materials

- [Schema design in PostgreSQL](../../../postgresql/overview.en.md)

## Sources

- [Kimball Group: Dimensional modeling techniques](https://www.kimballgroup.com/data-warehouse-business-intelligence-resources/kimball-techniques/dimensional-modeling-techniques/)
- [Microsoft: Star schema](https://learn.microsoft.com/en-us/power-bi/guidance/star-schema)
