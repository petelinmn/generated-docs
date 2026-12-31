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
