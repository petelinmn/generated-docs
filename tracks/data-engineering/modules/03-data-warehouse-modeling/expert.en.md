---
title: "Warehouse modeling: expert"
lang: en
track: data-engineering
kind: module
doc: expert
slug: 03-data-warehouse-modeling
part: 1
tags: [data-engineering, data-warehouse, dimensional-modeling, star-schema, scd, olap]
versions: "Python 3.13; DuckDB 2.0"
status: draft
updated: 2026-12-30
---

# Warehouse modeling: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Approaches to a warehouse

| Approach | Idea |
|---|---|
| Kimball | dimensional marts, conformed dimensions |
| Inmon | a normalized core, marts from it |
| Data Vault | hubs, links, satellites; append only |

## Late data

A late fact looks for the dimension version by event date. A late dimension: a placeholder row first, refined later.

## Two time axes

When a fact was true and when it became known (bitemporal) — needed to reproduce a report "as of that day".

## Gotchas

- Fan-out in one-to-many joins.
- Recomputing surrogate keys breaks facts.
- `BETWEEN` at the bounds.
- Averages of averages are wrong.
- `count(DISTINCT ...)` does not add up across groups.

## Trade-offs

Flexibility to new sources (Data Vault) against simplicity of queries (star).

## Code review

Bad:

```sql
SELECT c.city, sum(o.total) FROM orders o
JOIN order_items i USING (order_id) JOIN customers c USING (customer_id)
GROUP BY c.city;
```

Comments: the order total is multiplied by the number of lines; the city is current, not at the time of sale.

Better: sum line amounts from a fact with line grain and join by surrogate key.

## Code review checklist

- Is the grain declared?
- Does a join multiply rows?
- Which version of the dimension does the question need?
- What happens with unknown keys?

## Interview questions

**1. OLTP versus OLAP?**

<details><summary>Answer</summary>

Short operations versus heavy analysis.

</details>

**2. Fact versus dimension?**

<details><summary>Answer</summary>

Numbers of an event versus descriptions.

</details>

**3. What is grain?**

<details><summary>Answer</summary>

The meaning of one row.

</details>

**4. Star versus snowflake?**

<details><summary>Answer</summary>

Denormalized versus normalized dimensions.

</details>

**5. What is SCD 2?**

<details><summary>Answer</summary>

A new row for every version.

</details>

**6. Why a surrogate key?**

<details><summary>Answer</summary>

Versions and independence from the source.

</details>

**7. What is fan-out?**

<details><summary>Answer</summary>

Row multiplication in a join.

</details>

**8. Additive facts?**

<details><summary>Answer</summary>

Add up over all dimensions.

</details>

**9. An accumulating snapshot?**

<details><summary>Answer</summary>

A row updated as the process advances.

</details>

**10. Conformed dimensions?**

<details><summary>Answer</summary>

Let processes be compared.

</details>

**11. What is Data Vault?**

<details><summary>Answer</summary>

Keys, links and attributes kept separately with history.

</details>

## Cheat sheet

- Process → grain → dimensions → facts; reconcile sums.

## Related materials

- [ClickHouse](../../../clickhouse/overview.en.md)

## Sources

- [Kimball: Slowly changing dimensions](https://www.kimballgroup.com/2008/08/slowly-changing-dimensions/)
- [Data Vault Alliance](https://datavaultalliance.com/)
