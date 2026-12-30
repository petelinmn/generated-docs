---
title: "Glossary: PostgreSQL"
lang: en
track: postgresql
kind: track
doc: glossary
slug: postgresql
tags: [postgresql, glossary]
versions: "PostgreSQL 17+"
status: draft
updated: 2026-12-09
---

# Glossary: PostgreSQL

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of the concepts. On the site these words are slightly tinted in the text, and a click opens the explanation. The "Hints" switch in the site header turns the tint off.

## DBMS

<!-- match: DBMS -->

A database management system: the server that stores data and runs queries. [More](modules/01-postgresql-basics/basics.en.md)

## Database cluster

<!-- match: database cluster -->

One PostgreSQL server instance with its data directory; it may hold several databases. [More](modules/01-postgresql-basics/basics.en.md)

## Schema

<!-- match: schema, schemas -->

A namespace inside a database for tables and other objects, `public` by default. The word also means the data structure as a whole. [More](modules/03-data-modeling-ddl/basics.en.md)

## DDL

<!-- match: DDL -->

Statements that define structure: `CREATE`, `ALTER`, `DROP`. [More](modules/03-data-modeling-ddl/basics.en.md)

## DML

<!-- match: DML -->

Statements that change data: `INSERT`, `UPDATE`, `DELETE`. [More](modules/02-sql-queries/basics.en.md)

## Primary key

<!-- match: primary key, primary keys -->

A column or set of columns that identifies a row: unique and not `NULL`. [More](modules/03-data-modeling-ddl/basics.en.md)

## Foreign key

<!-- match: foreign key, foreign keys -->

A constraint: the column's value must exist in another table. [More](modules/03-data-modeling-ddl/basics.en.md)

## Constraint

<!-- match: constraint, constraints -->

A rule the database enforces on changes: `NOT NULL`, `UNIQUE`, `CHECK`, keys. [More](modules/03-data-modeling-ddl/basics.en.md)

## Normalization

<!-- match: normalization, normal form -->

Splitting data into tables so that every fact is stored once. [More](modules/03-data-modeling-ddl/basics.en.md)

## NULL

<!-- match: `NULL`, =NULL -->

A missing value. Comparing with it yields neither true nor false but unknown, hence `IS NULL`. [More](modules/02-sql-queries/basics.en.md)

## JOIN

<!-- match: =JOIN -->

Combining rows of two tables by a condition. [More](modules/04-joins-and-subqueries/basics.en.md)

## Subquery

<!-- match: subquery, subqueries -->

A `SELECT` inside another query. [More](modules/04-joins-and-subqueries/basics.en.md)

## CTE

<!-- match: CTE -->

A common table expression, `WITH name AS (…)`: a named subquery at the start of a query. [More](modules/04-joins-and-subqueries/basics.en.md)

## Window function

<!-- match: window function, window functions -->

A calculation over a set of related rows (`OVER`) that does not collapse them into one. [More](modules/02-sql-queries/basics.en.md)

## Index

<!-- match: index, indexes -->

A separate structure that speeds up finding rows at the cost of space and slower writes. [More](modules/05-indexes/basics.en.md)

## B-tree

<!-- match: B-tree -->

A balanced tree, the default index type: equality, ranges, ordering. [More](modules/05-indexes/basics.en.md)

## GIN

<!-- match: =GIN -->

An inverted index for composite values: `jsonb`, arrays, full-text search. [More](modules/05-indexes/basics.en.md)

## GiST

<!-- match: GiST -->

A generalized search tree for geometry, ranges and nearest-neighbour search. [More](modules/05-indexes/basics.en.md)

## BRIN

<!-- match: BRIN -->

A tiny index with the minimum and maximum per block range; useful when values grow with row order. [More](modules/05-indexes/basics.en.md)

## Covering index

<!-- match: covering index, index-only scan -->

The index holds every column a query needs, so the table need not be read. [More](modules/05-indexes/basics.en.md)

## Selectivity

<!-- match: selectivity -->

The fraction of rows a condition selects; the smaller it is, the more an index helps. [More](modules/09-performance-explain/basics.en.md)

## Seq Scan

<!-- match: Seq Scan, sequential scan -->

Reading the whole table in order. [More](modules/09-performance-explain/basics.en.md)

## EXPLAIN

<!-- match: =EXPLAIN, `EXPLAIN ANALYZE` -->

Shows the query plan; with `ANALYZE` the query is run and actual times and row counts appear. [More](modules/09-performance-explain/basics.en.md)

## Planner

<!-- match: planner, query planner -->

The part of the server that picks the cheapest estimated way to run a query. [More](modules/09-performance-explain/basics.en.md)

## ANALYZE and statistics

<!-- match: planner statistics, `ANALYZE` -->

Information about value distribution used to estimate row counts; `ANALYZE` collects it. [More](modules/09-performance-explain/basics.en.md)

## Transaction

<!-- match: transaction, transactions -->

A group of statements that happens entirely or not at all. [More](modules/06-transactions/basics.en.md)

## ACID

<!-- match: ACID -->

Transaction properties: atomicity, consistency, isolation, durability. [More](modules/06-transactions/basics.en.md)

## Isolation level

<!-- match: isolation level, isolation levels -->

How much a transaction sees of concurrent changes: `Read Committed`, `Repeatable Read`, `Serializable`. [More](modules/06-transactions/basics.en.md)

## MVCC

<!-- match: MVCC -->

Multiversion concurrency control: an update creates a new row version, so readers do not block writers. [More](modules/06-transactions/basics.en.md)

## Lock

<!-- match: lock, locks -->

A restriction on what other transactions may do with an object while it is in use. [More](modules/06-transactions/basics.en.md)

## Deadlock

<!-- match: deadlock, deadlocks -->

Transactions wait for each other's locks; PostgreSQL detects it and aborts one. [More](modules/06-transactions/basics.en.md)

## VACUUM

<!-- match: =VACUUM, autovacuum, автовакуум, автовакуума -->

Reclaims the space of dead row versions for reuse; autovacuum does it automatically. [More](modules/14-operations/basics.en.md)

## Bloat

<!-- match: bloat, раздувание, раздувания -->

Growth of tables and indexes because of dead versions not cleaned up. [More](modules/14-operations/basics.en.md)

## WAL

<!-- match: =WAL, журнал предзаписи -->

Write-Ahead Log: changes are logged first; recovery and replication replay it. [More](modules/11-replication/basics.en.md)

## Checkpoint

<!-- match: checkpoint, checkpoints -->

The point where changed pages have been flushed to disk and recovery may start from. [More](modules/14-operations/basics.en.md)

## View

<!-- match: view, views -->

A saved query used like a table. [More](modules/07-views-functions/basics.en.md)

## Materialized view

<!-- match: materialized view, materialized views -->

A view whose result is stored; `REFRESH` updates it. [More](modules/07-views-functions/basics.en.md)

## Trigger

<!-- match: trigger, triggers -->

A function the database calls itself on a data change or another event. [More](modules/07-views-functions/basics.en.md)

## PL/pgSQL

<!-- match: PL/pgSQL, plpgsql -->

PostgreSQL's procedural language for functions and procedures. [More](modules/07-views-functions/basics.en.md)

## jsonb

<!-- match: jsonb, JSONB -->

JSON in a parsed binary form: it can be indexed; key order is not preserved. [More](modules/08-json-and-operators/basics.en.md)

## Partitioning

<!-- match: partitioning, partition, partitions -->

Splitting a large table into parts by the value of a key. [More](modules/10-partitioning/basics.en.md)

## Replication

<!-- match: replication -->

Keeping a copy of the data on another server. [More](modules/11-replication/basics.en.md)

## Replica

<!-- match: replica, replicas, standby -->

A copy server; a physical replica normally accepts only reads. [More](modules/11-replication/basics.en.md)

## Logical replication

<!-- match: logical replication -->

Shipping row changes of chosen tables rather than disk blocks. [More](modules/11-replication/basics.en.md)

## Replication slot

<!-- match: replication slot, replication slots -->

A marker of how far a consumer has received WAL; the server keeps the files it still needs. [More](modules/11-replication/basics.en.md)

## PITR

<!-- match: PITR, point-in-time recovery -->

Point-in-time recovery from a base backup and archived WAL. [More](modules/12-backups-and-recovery/basics.en.md)

## RPO and RTO

<!-- match: RPO, RTO -->

RPO is how much data may be lost, RTO how fast you must be back. [More](modules/12-backups-and-recovery/basics.en.md)

## pg_dump

<!-- match: pg_dump -->

The tool for a logical backup of one database: SQL or an archive for `pg_restore`. [More](tools/pg-dump/basics.en.md)

## psql

<!-- match: psql -->

The PostgreSQL command line client. [More](tools/psql/basics.en.md)

## Role

<!-- match: role, roles -->

A user or a group in PostgreSQL; privileges are granted to roles. [More](modules/13-security/basics.en.md)

## RLS

<!-- match: RLS, Row-Level Security -->

Policies that limit which rows a role sees and changes. [More](modules/13-security/basics.en.md)

## pg_hba.conf

<!-- match: pg_hba.conf -->

The rules file: who may connect, from where, to which database and how. [More](modules/13-security/basics.en.md)

## Connection pool

<!-- match: connection pool, PgBouncer -->

A set of ready connections reused by requests: each connection is a separate server process. [More](modules/14-operations/basics.en.md)

## SQL injection

<!-- match: SQL injection -->

User input becomes part of the query text and changes its meaning; parameters prevent it. [More](modules/13-security/basics.en.md)

## Migration

<!-- match: migration, migrations -->

A versioned change of the database schema. [More](recipes/schema-migrations/basics.en.md)

## Outbox

<!-- match: outbox -->

A message is written to a table in the same transaction as the data and sent by a separate process. [More](recipes/outbox/basics.en.md)

## Keyset pagination

<!-- match: keyset, keyset pagination -->

The next page is taken "after the last key" instead of skipping `OFFSET` rows. [More](recipes/pagination/basics.en.md)

## HOT update

<!-- match: =HOT -->

A new row version on the same page without new index entries. [More](modules/06a-mvcc-and-vacuum/basics.en.md)

## tsvector

<!-- match: tsvector, tsquery -->

The document and query types of PostgreSQL full-text search. [More](modules/08a-full-text-search-and-extensions/basics.en.md)

## Trigram

<!-- match: trigram, trigrams, pg_trgm -->

Three consecutive characters; string similarity is measured by shared trigrams. [More](modules/08a-full-text-search-and-extensions/basics.en.md)
