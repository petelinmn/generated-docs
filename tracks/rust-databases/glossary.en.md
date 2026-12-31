---
title: "Glossary: Rust: databases"
lang: en
track: rust-databases
kind: track
doc: glossary
slug: rust-databases
tags: [rust-databases, glossary]
versions: "Rust 1.101, sqlx 0.9, PostgreSQL 17"
status: draft
updated: 2026-12-31
---

# Glossary: Rust: databases

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of terms. On the site these words are subtly highlighted in the text, and a click opens the explanation. The highlighting can be turned off with the "Hints" switch in the site header.

## sqlx

<!-- match: sqlx -->

An asynchronous Rust library for working with databases through SQL. [More](modules/01-sqlx-basics/basics.en.md)

## Connection pool

<!-- match: connection pool, pool -->

A set of open connections reused by queries. [More](modules/01-sqlx-basics/basics.en.md)

## sqlx offline mode

<!-- match: offline mode, offline data, `.sqlx` -->

Saved query descriptions that allow building without a database. [More](modules/02-checked-queries/advanced.en.md)

## Transaction

<!-- match: transaction, transactions -->

A group of queries applied as a whole or not at all. [More](modules/03-transactions/basics.en.md)

## Lost update

<!-- match: lost update -->

A write that overwrites someone's change, relying on a stale read. [More](modules/03-transactions/advanced.en.md)

## Savepoint

<!-- match: savepoint, savepoints -->

A mark inside a transaction to which it can be rolled back. [More](modules/03-transactions/expert.en.md)

## Migration

<!-- match: migration, migrations -->

A numbered change of the database schema, applied once and recorded in a log. [More](modules/04-migrations/basics.en.md)

## Expand and contract

<!-- match: expand — migrate — contract, expand and contract -->

A way to change a schema without downtime: add the new, move the data, drop the old. [More](modules/04-migrations/advanced.en.md)

## Advisory lock

<!-- match: advisory lock, advisory locks -->

A PostgreSQL lock on an arbitrary number whose meaning is set by the application. [More](modules/04-migrations/expert.en.md)

## Diesel

<!-- match: Diesel, `diesel` -->

A query builder and ORM for Rust that checks queries with types at compile time. [More](modules/05-diesel/basics.en.md)

## Query builder

<!-- match: query builder, query builders -->

A library that assembles SQL from method calls. [More](modules/05-diesel/basics.en.md)

## SeaORM

<!-- match: SeaORM -->

An asynchronous ORM for Rust on top of sqlx. [More](modules/06-sea-orm/basics.en.md)

## ActiveModel

<!-- match: `ActiveModel`, `NotSet`, `Unchanged` -->

A set of row changes in SeaORM: each field is set, unchanged or left out. [More](modules/06-sea-orm/basics.en.md)

## ORM

<!-- match: ORM -->

A library that turns table rows into language values and writes the SQL itself. [More](modules/06-sea-orm/basics.en.md)
