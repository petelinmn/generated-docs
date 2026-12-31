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
