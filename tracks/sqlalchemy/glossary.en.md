---
title: "Glossary: SQLAlchemy"
lang: en
track: sqlalchemy
kind: track
doc: glossary
slug: sqlalchemy
tags: [sqlalchemy, glossary]
versions: "SQLAlchemy 2.1; Python 3.12+; SQLite"
status: draft
updated: 2026-12-30
---

# Glossary: SQLAlchemy

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of terms. On the site these words are subtly highlighted in the text, and a click opens the explanation. The highlighting can be turned off with the "Hints" switch in the site header.

## SQLAlchemy Engine

<!-- match: Engine, `Engine`, `create_engine` -->

The object that stands for a database: address, dialect and connection pool. [More](modules/01-engine-and-connections/basics.en.md)

## Connection pool

<!-- match: connection pool -->

A set of open connections reused instead of creating new ones. [More](modules/01-engine-and-connections/basics.en.md)

## SQLAlchemy dialect

<!-- match: dialect -->

The layer that accounts for a particular DBMS and driver. [More](modules/01-engine-and-connections/basics.en.md)

## Savepoint

<!-- match: savepoint, `begin_nested` -->

A point inside a transaction to which part of the changes can be rolled back. [More](modules/01-engine-and-connections/advanced.en.md)

## SQLAlchemy Core

<!-- match: SQLAlchemy Core, `MetaData` -->

The lower layer of SQLAlchemy: tables and SQL expressions without domain objects. [More](modules/02-core-queries/basics.en.md)

## Bound parameter

<!-- match: bound parameter, bound parameters -->

A query value passed separately from the SQL text. [More](modules/02-core-queries/expert.en.md)

## SQLAlchemy ORM

<!-- match: `DeclarativeBase`, `Mapped`, `mapped_column` -->

Declarative mapping of classes to tables in SQLAlchemy. [More](modules/03-orm-mapping/basics.en.md)

## Session

<!-- match: `Session` -->

The object that tracks changes of objects and writes them in one transaction. [More](modules/03-orm-mapping/basics.en.md)

## relationship

<!-- match: `relationship`, `back_populates` -->

The declaration of a link between model objects. [More](modules/03-orm-mapping/basics.en.md)

## Unit of work

<!-- match: unit of work -->

Accumulating object changes and writing them to the database consistently. [More](modules/04-session/basics.en.md)

## Identity map

<!-- match: identity map -->

A session dictionary "primary key → object": one row, one object. [More](modules/04-session/basics.en.md)

## Flush

<!-- match: `flush` -->

Sending accumulated changes to the database without committing. [More](modules/04-session/basics.en.md)

## Foreign key (ORM)

<!-- match: foreign key, foreign keys -->

A column holding the primary key value of another table. [More](modules/05-relationships/basics.en.md)

## Cascade (ORM)

<!-- match: cascade, cascades -->

A rule of what happens to related objects when the parent is acted on. [More](modules/05-relationships/basics.en.md)

## N+1 queries

<!-- match: N+1 -->

One query for a list and one more for each item. [More](modules/06-loading-strategies/basics.en.md)

## Lazy loading

<!-- match: lazy loading -->

Reading related objects only on first access. [More](modules/06-loading-strategies/basics.en.md)

## Eager loading

<!-- match: eager loading -->

Reading related objects together with the main ones. [More](modules/06-loading-strategies/basics.en.md)

## CTE

<!-- match: CTE, `cte` -->

A named subquery at the start of a query (`WITH`); may be recursive. [More](modules/07-advanced-queries/basics.en.md)

## Window function

<!-- match: window function, window functions, `over` -->

A calculation over neighbouring rows that does not squeeze the rows of the result. [More](modules/07-advanced-queries/basics.en.md)

## Upsert

<!-- match: upsert, `on_conflict_do_update` -->

An insert that changes the existing row on a key conflict with one atomic statement. [More](modules/07-advanced-queries/basics.en.md)

## Scalar subquery

<!-- match: scalar subquery, `scalar_subquery` -->

A subquery that returns one value and is used like a number or a string. [More](modules/07-advanced-queries/basics.en.md)

## Alembic

<!-- match: Alembic, `alembic` -->

A migration tool for SQLAlchemy: the history of a schema as a chain of Python files. [More](modules/08-alembic/basics.en.md)

## Revision

<!-- match: revision, revisions -->

One step of the schema history: a file with the functions `upgrade` and `downgrade` and the number of the previous step. [More](modules/08-alembic/basics.en.md)

## Autogenerate

<!-- match: autogeneration, `--autogenerate` -->

A migration draft from comparing models with a database; needs a human check. [More](modules/08-alembic/basics.en.md)

## Head revision

<!-- match: `head`, `heads` -->

The last revision of a chain; two heads mean diverging branches. [More](modules/08-alembic/expert.en.md)

## AsyncSession

<!-- match: `AsyncSession`, `async_sessionmaker` -->

A SQLAlchemy session for `asyncio`: every trip to the database needs an `await`. [More](modules/09-asyncio/basics.en.md)

## MissingGreenlet

<!-- match: `MissingGreenlet`, `greenlet_spawn has not been called` -->

An error: a hidden query (usually lazy loading) where it is impossible to wait for the database. [More](modules/09-asyncio/basics.en.md)

## awaitable_attrs

<!-- match: `awaitable_attrs`, `AsyncAttrs` -->

Explicit loading of one object's relationship: `await order.awaitable_attrs.lines`. [More](modules/09-asyncio/basics.en.md)

## Transaction per test

<!-- match: transaction per test, outer transaction -->

A test works inside a transaction that is rolled back at the end: no data remains. [More](modules/10-testing/basics.en.md)

## join_transaction_mode

<!-- match: `join_transaction_mode`, `create_savepoint` -->

How a session behaves in someone else's transaction; `create_savepoint` does not let `commit` close the outer one. [More](modules/10-testing/basics.en.md)

## Single table inheritance

<!-- match: single table -->

All classes of a hierarchy are in one table; columns extra for a kind are `NULL`. [More](modules/11-inheritance-and-custom-types/basics.en.md)

## Discriminator

<!-- match: discriminator, `polymorphic_on` -->

A column by whose value the ORM chooses the class of a row. [More](modules/11-inheritance-and-custom-types/basics.en.md)

## TypeDecorator

<!-- match: `TypeDecorator` -->

A custom column type: converts a value on the way to the database and back. [More](modules/11-inheritance-and-custom-types/basics.en.md)

## Hybrid property

<!-- match: `hybrid_property`, hybrid -->

A property that is computed in Python for an object and turns into SQL in a query. [More](modules/11-inheritance-and-custom-types/basics.en.md)

## Lost update

<!-- match: lost update -->

Two read one value, and the second one's write erased the first one's. [More](modules/12-concurrency/basics.en.md)

## Pessimistic lock

<!-- match: pessimistic lock, `with_for_update` -->

A row is locked on reading, others wait for the end of the transaction. [More](modules/12-concurrency/basics.en.md)

## Optimistic lock

<!-- match: optimistic lock, optimistic locking, `version_id_col` -->

A conflict is found on writing by the version number of a row. [More](modules/12-concurrency/basics.en.md)

## Advisory lock

<!-- match: advisory lock -->

A lock on a number and not a row: an agreement between copies of a program. [More](modules/12-concurrency/expert.en.md)

## Write skew

<!-- match: write skew -->

Two transactions read something common, change different rows and together break a rule. [More](modules/12-concurrency/expert.en.md)

## max_overflow

<!-- match: `max_overflow`, `pool_size` -->

`pool_size` is the permanent connections of a pool, `max_overflow` the temporary ones above them. [More](modules/13-performance-and-pooling/basics.en.md)

## pool_pre_ping

<!-- match: `pool_pre_ping` -->

A check of a connection before giving it out: a dead one is replaced with a new one. [More](modules/13-performance-and-pooling/advanced.en.md)

## Compilation cache

<!-- match: compilation cache -->

A memory of the SQL text for queries of the same structure; values are passed separately. [More](modules/13-performance-and-pooling/advanced.en.md)
