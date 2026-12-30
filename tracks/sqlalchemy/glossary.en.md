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
