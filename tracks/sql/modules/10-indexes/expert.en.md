---
title: "Indexes: expert"
lang: en
track: sql
kind: module
doc: expert
slug: 10-indexes
part: 2
tags: [index, b-tree, composite-index, covering-index, partial-index, gin, brin, explain, selectivity]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Indexes: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

**B-tree.** A balanced tree of pages: root, internal nodes and leaves, with leaves linked in a list for range scans. A lookup is `O(log n)` pages. Keys are ordered, so the index serves comparisons, ranges, `ORDER BY` and `LIKE` prefixes. For `INCLUDE` columns, data is stored only in leaves.

**Scan types.** `Index Scan` reads the index and goes to the table for each row at once; `Bitmap Index Scan` + `Bitmap Heap Scan` builds a bitmap of pages and then reads the table in page order (better for tens to thousands of rows, but order is lost — a `Sort` is needed after); `Index Only Scan` does not read the table if the page is marked in the visibility map; `Seq Scan` is a full scan. The planner chooses by statistics (`ANALYZE`) and a cost model.

**MVCC and indexes.** Indexes do not know about row visibility: entries of dead versions may remain until `VACUUM`. That is why `Index Only Scan` checks the visibility map. An `UPDATE` creates a new row version and, unless a HOT update applies, new entries in all indexes.

**Building.** A plain `CREATE INDEX` holds a lock that forbids writes. `CONCURRENTLY` makes two passes and waits for old transactions; on failure an `INVALID` index remains, which must be dropped and recreated.

## Reference

| Type | Operators | Notes |
|---|---|---|
| B-tree | `< <= = >= >`, `BETWEEN`, `IN`, `IS NULL`, `LIKE` prefix | default; ordered; `INCLUDE`; unique |
| Hash | `=` | unordered; not for ranges |
| GIN | `@>`, `<@`, `&&`, full-text, `jsonb` | inverted index; slow writes |
| GiST | geometry, ranges, `&&`, kNN | exclusion constraints |
| SP-GiST | partitioning trees, prefixes | uneven data |
| BRIN | `=`, ranges per block | tiny; needs correlation with physical order |

| `CREATE INDEX` variant | What it does |
|---|---|
| `UNIQUE` | forbids duplicates |
| `(a, b)` | composite, leftmost prefix |
| `(lower(x))` | on an expression |
| `WHERE cond` | partial |
| `INCLUDE (c)` | covering |
| `CONCURRENTLY` | without blocking writes |
| `DESC`, `NULLS FIRST` | key order |

## Gotchas

### Gotcha 1. A function over a column

`lower(email) = ...` gave `Seq Scan` despite an index on `email` (verified); an index on `lower(email)` is needed.

### Gotcha 2. `id + 1 = ...`

Arithmetic over a column disabled the primary key index (verified).

### Gotcha 3. An index and row distribution

Selecting 1.7% of rows read all 1137 table pages (`Heap Blocks: exact=1137`): rows are spread evenly.

### Gotcha 4. Low selectivity

`WHERE active` (90%) is `Seq Scan` even if an index could be created (verified on the plan).

### Gotcha 5. A partial index and the query

Used only because the query contains `NOT active`; without that condition the index is inapplicable.

### Gotcha 6. BRIN and order

About 180 times smaller than a B-tree, but 17,348 rows had to be discarded on recheck (verified); on unordered data it is of little use.

### Gotcha 7. No ordering without an index

`ORDER BY age, id LIMIT 3` without an index read all 100,000 rows (verified).

## Code review checklist

- [ ] The index is created for a specific frequent, slow query confirmed with `EXPLAIN ANALYZE`.
- [ ] Every foreign key has an index on the child side.
- [ ] Composite index column order matches queries (equalities first).
- [ ] Conditions do not wrap indexed columns in functions or arithmetic.
- [ ] Redundant and duplicate indexes are dropped (index `(a)` is redundant with `(a, b)`).
- [ ] On large production tables indexes are created with `CONCURRENTLY`.
- [ ] The index type choice (GIN/BRIN/partial) is justified by data.

## Interview questions

**1. What does an index do and what is the price?**

<details><summary>Answer</summary>

Speeds up lookup and sorting; costs space and slows `INSERT`/`UPDATE`/`DELETE`.

</details>

**2. (Trick) (Trick) Why didn't the index on `email` help `lower(email) = ...`?**

<details><summary>Answer</summary>

The condition is computed over a function of the column; an expression index on `lower(email)` is needed (verified).

</details>

**3. What is the leftmost prefix rule?**

<details><summary>Answer</summary>

A composite index `(a, b)` is efficient with conditions on `a` or `a` and `b`, but inefficient on `b` alone.

</details>

**4. (Trick) (Trick) Does the plan always use an existing index?**

<details><summary>Answer</summary>

No: with low selectivity (`WHERE active`, 90%) the planner picks `Seq Scan` (verified).

</details>

**5. How does `Index Only Scan` differ from `Index Scan`?**

<details><summary>Answer</summary>

Does not read the table if all columns are in the index and pages are visible per the visibility map.

</details>

**6. What does `INCLUDE` do?**

<details><summary>Answer</summary>

Adds columns to the index leaf to cover a query without making them part of the key.

</details>

**7. What is a partial index and when is it applicable?**

<details><summary>Answer</summary>

An index with `WHERE`; applicable if the query condition implies the index predicate.

</details>

**8. (Trick) (Trick) Why did selecting 1.7% of rows read the whole table?**

<details><summary>Answer</summary>

Rows are spread over all pages; reading is page by page (`Heap Blocks: exact=1137`).

</details>

**9. When is BRIN better than B-tree?**

<details><summary>Answer</summary>

On huge tables with natural ordering (time): the index is hundreds of times smaller, but the result is approximate and needs recheck.

</details>

**10. Why can't `CREATE INDEX CONCURRENTLY` run in a transaction and what can go wrong?**

<details><summary>Answer</summary>

It makes several passes and waits for transactions; on failure an `INVALID` index remains — drop and recreate it.

</details>

**11. (Trick) (Trick) Is a separate index on `a` needed if `(a, b)` exists?**

<details><summary>Answer</summary>

Usually not: the leftmost prefix already serves `a`; an extra index slows writes.

</details>

**12. Why does `Index Only Scan` depend on `VACUUM`?**

<details><summary>Answer</summary>

The visibility map is filled by `VACUUM`; without it rows must be checked in the table (`Heap Fetches`).

</details>

## Cheat sheet

```text
EXPLAIN (ANALYZE) → Seq / Index / Bitmap / Index Only
(a,b): leftmost prefix   lower(x) → expression index
WHERE … → partial   INCLUDE → covering
GIN arrays/jsonb   BRIN time   CONCURRENTLY
```

## Related materials

- [Basics](basics.en.md), [advanced](advanced.en.md)

## Sources

- [PostgreSQL: Indexes](https://www.postgresql.org/docs/17/indexes.html)
- [PostgreSQL: Multicolumn Indexes](https://www.postgresql.org/docs/17/indexes-multicolumn.html)
- [PostgreSQL: Index-Only Scans and Covering Indexes](https://www.postgresql.org/docs/17/indexes-index-only-scans.html)
- [PostgreSQL: Partial Indexes](https://www.postgresql.org/docs/17/indexes-partial.html)
- [PostgreSQL: Index Types](https://www.postgresql.org/docs/17/indexes-types.html)
- [PostgreSQL: CREATE INDEX](https://www.postgresql.org/docs/17/sql-createindex.html)
