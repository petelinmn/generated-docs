---
title: "Glossary: SQL"
lang: en
track: sql
kind: track
doc: glossary
slug: sql
tags: [sql, glossary]
versions: "PostgreSQL 17.5, SQL:2023"
status: draft
updated: 2026-12-15
---

# Glossary: SQL

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of concepts. On the site these words are lightly highlighted in the text, and a click opens the explanation. The highlighting can be turned off with the "Hints" switch in the site header.

## Relation (table)

<!-- match: ~relation, ~relations -->

The relational-model object: a set of rows with the same columns. In SQL it corresponds to a table, although a table allows duplicate rows. [More](modules/01-relational-model/basics.en.md)

## Primary key

<!-- match: primary key, `PRIMARY KEY` -->

A column or set of columns that uniquely identifies a row; never `NULL` and never duplicated. [More](modules/01-relational-model/basics.en.md)

## Foreign key

<!-- match: foreign key, `FOREIGN KEY` -->

A constraint requiring a value to reference an existing row of another table. [More](modules/01-relational-model/basics.en.md)

## NULL

<!-- match: `NULL`, ~NULL -->

A marker for "value unknown or missing". Comparison with `NULL` gives `UNKNOWN`, not true or false. [More](modules/01-relational-model/basics.en.md)

## Three-valued logic

<!-- match: three-valued logic, `UNKNOWN` -->

Logic with three values: true, false and `UNKNOWN`. `WHERE` keeps only rows that evaluate to true. [More](modules/01-relational-model/basics.en.md)

## JOIN

<!-- match: JOIN, `JOIN`, join -->

Combining rows of two sources by a condition: `INNER`, `LEFT`, `RIGHT`, `FULL`, `CROSS`. [More](modules/03-joins/basics.en.md)

## Aggregate function

<!-- match: aggregate function, aggregate functions -->

A function over a group of rows returning one value: `count`, `sum`, `avg`, `min`, `max`. [More](modules/04-aggregation/basics.en.md)

## GROUP BY

<!-- match: `GROUP BY`, grouping -->

The clause that splits rows into groups for aggregate functions; `HAVING` filters groups. [More](modules/04-aggregation/basics.en.md)

## Upsert

<!-- match: upsert, `ON CONFLICT` -->

An insert that on a unique-key conflict updates the row or skips it: `INSERT … ON CONFLICT`. [More](modules/05-data-modification/basics.en.md)

## RETURNING

<!-- match: `RETURNING` -->

A PostgreSQL clause returning the rows changed by `INSERT`, `UPDATE` or `DELETE`. [More](modules/05-data-modification/basics.en.md)

## Constraint

<!-- match: constraint, constraints -->

A rule the database checks itself: `NOT NULL`, `UNIQUE`, `CHECK`, `PRIMARY KEY`, `FOREIGN KEY`, `EXCLUDE`. [More](modules/06-ddl-and-constraints/basics.en.md)

## Subquery

<!-- match: subquery, subqueries -->

A query inside another query; a correlated subquery refers to columns of the outer one. [More](modules/07-subqueries-and-cte/basics.en.md)

## CTE

<!-- match: CTE, common table expression -->

A named subquery `WITH name AS (…)`; a recursive CTE walks hierarchies and graphs. [More](modules/07-subqueries-and-cte/basics.en.md)

## LATERAL

<!-- match: `LATERAL` -->

Lets a subquery in `FROM` refer to columns of earlier `FROM` items — like a loop over rows. [More](modules/07-subqueries-and-cte/basics.en.md)

## Window function

<!-- match: window function, window functions, `OVER` -->

A function over a window of rows (`OVER (PARTITION BY … ORDER BY …)`) that does not collapse rows. [More](modules/08-window-functions/basics.en.md)

## Window frame

<!-- match: window frame, frame -->

The range of rows around the current one within a window: `ROWS`, `RANGE` or `GROUPS` with bounds. [More](modules/08-window-functions/basics.en.md)

## Set operations

<!-- match: UNION, INTERSECT, EXCEPT -->

`UNION`, `INTERSECT`, `EXCEPT` combine, intersect and subtract query results; `ALL` keeps duplicates. [More](modules/09-set-operations-and-conditionals/basics.en.md)

## COALESCE

<!-- match: COALESCE, NULLIF -->

`COALESCE` returns the first non-`NULL` argument; `NULLIF(a, b)` gives `NULL` when they are equal. [More](modules/09-set-operations-and-conditionals/basics.en.md)

## Index

<!-- match: index, indexes, indices -->

An auxiliary structure (usually a B-tree) that speeds up search and sorting at the cost of space and slower writes. [More](modules/10-indexes/basics.en.md)

## B-tree

<!-- match: B-tree -->

A balanced tree — the default index type; supports `=`, ranges and sorting. [More](modules/10-indexes/basics.en.md)

## Covering index

<!-- match: covering index, `INCLUDE` -->

An index containing all columns a query needs, so the table need not be read (`Index Only Scan`). [More](modules/10-indexes/basics.en.md)

## Query plan

<!-- match: query plan, query plans, `EXPLAIN` -->

The tree of operations chosen by the optimizer; `EXPLAIN` shows it, `EXPLAIN ANALYZE` adds actual numbers. [More](modules/11-query-plans/basics.en.md)

## Statistics

<!-- match: statistics, `ANALYZE` -->

Information on data distribution (`pg_stats`) used by the optimizer to estimate row counts; refreshed by `ANALYZE`. [More](modules/11-query-plans/basics.en.md)

## Transaction

<!-- match: transaction, transactions -->

A group of operations executed as a whole: committed (`COMMIT`) or rolled back (`ROLLBACK`). [More](modules/12-transactions-and-isolation/basics.en.md)

## ACID

<!-- match: ACID -->

Transaction properties: atomicity, consistency, isolation, durability. [More](modules/12-transactions-and-isolation/basics.en.md)

## Isolation level

<!-- match: isolation level, isolation levels, `SERIALIZABLE` -->

How far a transaction sees others' concurrent changes: `READ COMMITTED`, `REPEATABLE READ`, `SERIALIZABLE`. [More](modules/12-transactions-and-isolation/basics.en.md)

## Deadlock

<!-- match: deadlock, deadlocks -->

Transactions wait for each other in a cycle; the database aborts one with an error. [More](modules/12-transactions-and-isolation/basics.en.md)

## Normalization

<!-- match: normalization, normal form, normal forms -->

Organizing tables so that each fact is stored once (1NF, 2NF, 3NF, BCNF). [More](modules/13-schema-design/basics.en.md)

## Keyset pagination

<!-- match: keyset pagination, keyset -->

Pagination from the last key (`WHERE id > $last`) instead of `OFFSET`: does not read skipped rows. [More](modules/16-sql-in-applications/basics.en.md)

## Gaps and islands

<!-- match: gaps and islands -->

The task of finding continuous sequences and the gaps between them; solved with a `row_number()` difference. [More](modules/14-advanced-queries/basics.en.md)

## SQL dialect

<!-- match: SQL dialect, SQL dialects, T-SQL -->

A DBMS's own version of the language, with its extensions and deviations from the standard. [More](modules/15-dialects/basics.en.md)

## Collation

<!-- match: collation -->

Rules of string comparison and sorting (case, diacritics); they define `=`, `ORDER BY`, `UNIQUE`. [More](modules/15-dialects/basics.en.md)

## SQL injection

<!-- match: SQL injection, injection -->

An attack where user data becomes part of SQL code; cured by parameters. [More](modules/16-sql-in-applications/basics.en.md)

## N+1

<!-- match: N+1 -->

An antipattern: one query for a list and one per element; cured with a JOIN or batched loading. [More](modules/16-sql-in-applications/basics.en.md)

## Connection pool

<!-- match: connection pool, connection pooling -->

A set of reusable database connections; bounded by the server's `max_connections`. [More](modules/16-sql-in-applications/basics.en.md)

## Schema migration

<!-- match: schema migration, migration, migrations -->

A versioned change of the database schema; safe migrations follow expand → backfill → contract. [More](modules/16-sql-in-applications/basics.en.md)
