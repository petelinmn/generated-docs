---
title: "Glossary: Go databases"
lang: en
track: go-databases
kind: track
doc: glossary
slug: go-databases
tags: [go-databases, glossary]
versions: "Go 1.27, pgx 5.14, PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# Glossary: Go databases

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of terms. On the site these words are subtly highlighted in the text, and a click opens the explanation. The highlighting can be turned off with the "Hints" switch in the site header.

## database/sql

<!-- match: `database/sql`, `sql.DB` -->

The standard Go interface to relational databases, with a connection pool. [More](modules/01-database-sql/basics.en.md)

## Database driver

<!-- match: driver -->

A package implementing the protocol of a particular database. [More](modules/01-database-sql/basics.en.md)

## SQL injection

<!-- match: SQL injection, injection -->

An attack in which user data becomes part of an SQL query. [More](modules/01-database-sql/advanced.en.md)

## pgx

<!-- match: pgx, `pgx` -->

A PostgreSQL driver and toolkit for Go. [More](modules/02-pgx/basics.en.md)

## COPY

<!-- match: `COPY`, `CopyFrom` -->

The PostgreSQL protocol for bulk loading and unloading data. [More](modules/02-pgx/advanced.en.md)

## Connection pool

<!-- match: connection pool, pool -->

A set of open connections reused by different requests. [More](modules/03-pool-and-context/basics.en.md)

## pgxpool

<!-- match: `pgxpool`, `pgxpool.Pool` -->

The connection pool shipped with pgx. [More](modules/03-pool-and-context/basics.en.md)

## Isolation level

<!-- match: isolation level, isolation levels -->

A rule of what a transaction sees of concurrent transactions' changes. [More](modules/04-transactions/advanced.en.md)

## Lost update

<!-- match: lost update -->

One write overwrites another computed from the same read value. [More](modules/04-transactions/advanced.en.md)

## ORM (Go)

<!-- match: ORM -->

A library that maps tables to language types and builds SQL. [More](modules/06-gorm/basics.en.md)

## Soft delete

<!-- match: soft delete -->

Marking a row deleted instead of removing it. [More](modules/06-gorm/advanced.en.md)

## Code generation

<!-- match: code generation -->

A program creating source code before compilation. [More](modules/05-sqlc/basics.en.md)

## sqlc

<!-- match: sqlc -->

A generator of typed Go code from SQL queries and a schema. [More](modules/05-sqlc/basics.en.md)

## goose

<!-- match: `goose` -->

A migrator in Go: SQL files in order and a table of completed versions. [More](modules/07-migrations/basics.en.md)

## Schema migration

<!-- match: migration, migrations -->

A file with a schema change that is applied to every database once. [More](modules/07-migrations/basics.en.md)

## Expand and contract

<!-- match: expand, move, contract -->

A way to change a schema without a stop: add the new, move the data, remove the old. [More](modules/07-migrations/advanced.en.md)

## Template database

<!-- match: template database, by a template, `TEMPLATE` -->

A ready PostgreSQL database from which copies for tests are made fast. [More](modules/08-testing/basics.en.md)

## testcontainers

<!-- match: testcontainers -->

A library that starts a needed server in a container right from a test. [More](modules/08-testing/advanced.en.md)

## N+1

<!-- match: =N+1 -->

A query for a list and one more query for every element of it. [More](modules/09-bulk-and-performance/basics.en.md)

## CopyFrom

<!-- match: `CopyFrom`, `COPY` -->

A bulk insert as a stream of rows without parsing separate SQL commands. [More](modules/09-bulk-and-performance/basics.en.md)

## Keyset pagination

<!-- match: keyset pagination, paged by the key -->

The next page is found by the last key and not by skipping rows. [More](modules/09-bulk-and-performance/advanced.en.md)

## Repository

<!-- match: repository, store -->

A package that hides SQL behind methods in the language of the domain. [More](modules/10-design/basics.en.md)

## Transactional outbox

<!-- match: transactional outbox, outbox -->

A message is saved in one transaction with the data and sent by a separate task. [More](modules/10-design/advanced.en.md)

## Cache-aside

<!-- match: cache-aside -->

The program reads the cache, on a miss takes the answer from the database and writes it into the cache itself. [More](modules/11-redis-and-caching/basics.en.md)

## Cache stampede

<!-- match: stampede, cache stampede -->

Many requests recompute one expired key at the same time. [More](modules/11-redis-and-caching/advanced.en.md)

## singleflight

<!-- match: `singleflight` -->

Joins simultaneous equal calls: one works, everybody gets the answer. [More](modules/11-redis-and-caching/advanced.en.md)
