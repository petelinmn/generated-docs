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
