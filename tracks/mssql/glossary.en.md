---
title: "Glossary: Microsoft SQL Server"
lang: en
track: mssql
kind: track
doc: glossary
slug: mssql
tags: [mssql, glossary]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-09
---

# Glossary: Microsoft SQL Server

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of the concepts. On the site these words are slightly tinted in the text, and a click opens the explanation. The "Hints" switch in the site header turns the tint off.

## T-SQL

<!-- match: transact-sql, =T-SQL -->

Microsoft's SQL dialect with procedural extensions: variables, flow control, error handling. [More](modules/02-tsql-queries/basics.en.md)

## Instance

<!-- match: ~instance, ~instances -->

One running SQL Server service with its own databases, settings and network address. [More](modules/01-mssql-basics/basics.en.md)

## System databases

<!-- match: `master`, `msdb`, `tempdb`, `model`, system databases -->

`master` holds server metadata, `model` is the template for new databases, `msdb` holds jobs and backup history, `tempdb` holds temporary data. [More](modules/01-mssql-basics/basics.en.md)

## Schema

<!-- match: ~schema, ~schemas -->

A namespace inside a database for objects (`dbo`, `sales`); permissions can be granted on it. [More](modules/03-data-modeling-ddl/basics.en.md)

## Constraint

<!-- match: constraint, constraints -->

A table integrity rule: `PRIMARY KEY`, `FOREIGN KEY`, `UNIQUE`, `CHECK`, `DEFAULT`. [More](modules/03-data-modeling-ddl/basics.en.md)

## Normalization

<!-- match: normalization, denormalization -->

Splitting data into tables to remove duplication; denormalization brings it back deliberately for speed. [More](modules/03-data-modeling-ddl/basics.en.md)

## NULL

<!-- match: =NULL -->

A missing value: comparisons with it yield UNKNOWN, so use `IS NULL`. [More](modules/02-tsql-queries/basics.en.md)

## CTE

<!-- match: cte, common table expression -->

A named `WITH …` subquery usable in the main query, including recursively. [More](modules/02-tsql-queries/basics.en.md)

## Window function

<!-- match: window function, window functions -->

A function with `OVER (…)`: computes a value over a window of rows without collapsing them into a group. [More](modules/02-tsql-queries/basics.en.md)

## JOIN

<!-- match: =JOIN, =JOINs -->

Combining rows of two sources by a condition: `INNER`, `LEFT`, `RIGHT`, `FULL`, `CROSS`. [More](modules/04-joins-and-subqueries/basics.en.md)

## Index

<!-- match: ~index, ~indexes, ~indices -->

A structure (usually a B-tree) that speeds up lookups and sorting at the cost of space and slower writes. [More](modules/05-indexes/basics.en.md)

## Clustered index

<!-- match: clustered index -->

Defines the physical order of a table's rows; a table can have only one. [More](modules/05-indexes/basics.en.md)

## Nonclustered index

<!-- match: nonclustered index, nonclustered indexes -->

A separate structure pointing to table rows; it can carry extra columns (`INCLUDE`). [More](modules/05-indexes/basics.en.md)

## Covering index

<!-- match: covering index -->

An index containing every column a query needs, so the table itself is not touched. [More](modules/05-indexes/basics.en.md)

## Columnstore

<!-- match: columnstore -->

Column-wise compressed storage: for analytic queries over large tables. [More](modules/05-indexes/basics.en.md)

## Fragmentation

<!-- match: fragmentation -->

Out-of-order index pages and free space on them; fixed with `REORGANIZE` or `REBUILD`. [More](modules/05-indexes/basics.en.md)

## Transaction

<!-- match: transaction, transactions -->

A group of operations that run entirely or not at all (ACID). [More](modules/06-transactions/basics.en.md)

## Isolation level

<!-- match: isolation level, isolation levels -->

Determines which changes of other transactions the current one sees: `READ COMMITTED`, `SNAPSHOT`, `SERIALIZABLE` and others. [More](modules/06-transactions/basics.en.md)

## Lock

<!-- match: ~lock, ~locks, ~locking -->

The mechanism SQL Server uses to protect a resource (row, page, table) from conflicting access. [More](modules/06-transactions/basics.en.md)

## Deadlock

<!-- match: deadlock, deadlocks -->

Two transactions wait for each other; SQL Server rolls one back (the victim). [More](modules/06-transactions/basics.en.md)

## Row versioning

<!-- match: row versioning, rcsi, read committed snapshot -->

Keeping old row versions in `tempdb` so readers do not block writers. [More](modules/06-transactions/basics.en.md)

## Stored procedure

<!-- match: stored procedure, stored procedures -->

A named T-SQL batch stored on the server that accepts parameters. [More](modules/07-programmability/basics.en.md)

## Trigger

<!-- match: trigger, triggers -->

Code the server runs by itself on `INSERT`, `UPDATE`, `DELETE` or a DDL event. [More](modules/07-programmability/basics.en.md)

## View

<!-- match: ~view, ~views -->

A stored query that is used like a table. [More](modules/07-programmability/basics.en.md)

## Cursor

<!-- match: cursor, cursors -->

Row-by-row processing of a query result; usually slower than set-based operations. [More](modules/07-programmability/basics.en.md)

## JSON

<!-- match: =JSON, `openjson`, `json_value`, `for json` -->

A data format; in T-SQL it is parsed with `OPENJSON`, `JSON_VALUE` and produced with `FOR JSON`. [More](modules/08-json-xml/basics.en.md)

## XML

<!-- match: =XML, xquery, `for xml` -->

The `xml` type and XQuery methods (`.value()`, `.nodes()`), plus `FOR XML` to build a document. [More](modules/08-json-xml/basics.en.md)

## Execution plan

<!-- match: execution plan, execution plans, query plan -->

The sequence of operators the optimizer chose for a query. [More](modules/09-performance-plans/basics.en.md)

## Query optimizer

<!-- match: query optimizer, optimizer -->

The component that picks the cheapest plan based on statistics. [More](modules/09-performance-plans/basics.en.md)

## Statistics

<!-- match: statistics -->

A summary of how values are distributed in columns, used by the optimizer to estimate row counts. [More](modules/09-performance-plans/basics.en.md)

## Query Store

<!-- match: query store -->

A built-in store of query, plan and metric history; it helps find regressions. [More](modules/09-performance-plans/basics.en.md)

## Parameter sniffing

<!-- match: parameter sniffing -->

The plan is built from the first call's parameter values and then reused, which may be poor for other values. [More](modules/09-performance-plans/basics.en.md)

## Partitioning

<!-- match: partitioning, partition function, partition scheme -->

Splitting a table or index into pieces by a column value using a partition function and scheme. [More](modules/10-partitioning/basics.en.md)

## Always On

<!-- match: always on, availability group, availability groups -->

An availability group: a set of databases replicated across replicas with automatic failover. [More](modules/11-high-availability/basics.en.md)

## Transaction log

<!-- match: transaction log -->

A sequential record of all changes; it enables rollback, recovery and replication. [More](modules/12-backups-and-recovery/basics.en.md)

## Recovery model

<!-- match: recovery model, recovery models -->

`SIMPLE`, `FULL` or `BULK_LOGGED`: determines how the log is used and whether point-in-time restore is possible. [More](modules/12-backups-and-recovery/basics.en.md)

## Backup

<!-- match: backup, backups -->

Full, differential or log backups: the set from which a database can be restored. [More](modules/12-backups-and-recovery/basics.en.md)

## Login and user

<!-- match: login, logins -->

A login is a server-level account; a database user maps to a login and holds permissions inside the database. [More](modules/13-security/basics.en.md)

## Row-level security

<!-- match: row-level security, rls -->

A policy that filters table rows depending on the user. [More](modules/13-security/basics.en.md)

## Encryption

<!-- match: tde, always encrypted, transparent data encryption -->

TDE encrypts database files at rest; Always Encrypted encrypts columns so the server never sees plaintext. [More](modules/13-security/basics.en.md)

## SQL injection

<!-- match: sql injection -->

An attack where user input becomes part of the SQL text; parameterized queries prevent it. [More](modules/13-security/basics.en.md)

## DMV

<!-- match: =DMV, =DMVs, dynamic management view, dynamic management views -->

`sys.dm_*` system views that expose server state: sessions, waits, I/O. [More](modules/14-operations/basics.en.md)

## Wait statistics

<!-- match: wait stats, wait statistics -->

An account of what threads waited for (disk, locks, CPU); the main tool for finding a bottleneck. [More](modules/14-operations/basics.en.md)

## SQL Server Agent

<!-- match: sql server agent, sql agent -->

The scheduling service: it runs jobs and sends alerts. [More](modules/14-operations/basics.en.md)
