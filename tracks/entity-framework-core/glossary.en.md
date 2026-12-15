---
title: "Glossary: Entity Framework Core"
lang: en
track: entity-framework-core
kind: track
doc: glossary
slug: entity-framework-core
tags: [ef-core, orm, glossary]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Glossary: Entity Framework Core

🌐 [Русский](glossary.ru.md) · **English**

Short explanations of concepts. On the site these words are lightly highlighted in the text, and a click opens the explanation. The highlighting can be turned off with the "Hints" switch in the site header.

## ORM

<!-- match: ORM, object-relational mapper, object-relational mapping -->

A library that connects the objects of a program with the rows of tables: it builds SQL and assembles objects from the result. [More](modules/01-orm-and-dbcontext/basics.en.md)

## DbContext

<!-- match: DbContext, database context -->

The central class of EF Core: a session with the database and a unit of work; it runs queries, tracks changes and saves them. [More](modules/01-orm-and-dbcontext/basics.en.md)

## DbSet

<!-- match: DbSet -->

The entry point for queries on one entity type and a table in the model; the default table name comes from the property name. [More](modules/01-orm-and-dbcontext/basics.en.md)

## Entity

<!-- match: entity, entities -->

A class that EF Core maps to a table; an instance corresponds to a row. [More](modules/01-orm-and-dbcontext/basics.en.md)

## Provider

<!-- match: provider, providers, database provider -->

A package that connects EF Core to a specific database (SQLite, PostgreSQL, SQL Server) and generates its SQL dialect. [More](modules/01-orm-and-dbcontext/basics.en.md)

## Unit of work

<!-- match: unit of work -->

A set of operations performed as a whole: changes accumulate and are saved in one transaction. [More](modules/01-orm-and-dbcontext/advanced.en.md)

## Context pooling

<!-- match: context pooling, DbContext pooling, context pool -->

Reuse of `DbContext` instances: after release the state is reset and the object returns to the pool. [More](modules/01-orm-and-dbcontext/advanced.en.md)

## Model conventions

<!-- match: conventions, convention -->

The rules by which EF Core infers keys, names and nullability without configuration. [More](modules/02-modeling-basics/basics.en.md)

## Fluent API

<!-- match: Fluent API -->

Configuring the model with `ModelBuilder` calls in `OnModelCreating`; stronger than conventions and attributes. [More](modules/02-modeling-basics/basics.en.md)

## Data annotations

<!-- match: data annotations -->

Attributes on classes and properties (`[Key]`, `[Required]`, `[MaxLength]`) that configure the model. [More](modules/02-modeling-basics/basics.en.md)

## Composite key

<!-- match: composite key, composite keys -->

A primary key made of several columns, for example `(OrderId, LineNumber)`. [More](modules/02-modeling-basics/advanced.en.md)

## Alternate key

<!-- match: alternate key, alternate keys -->

A unique constraint that EF Core treats as a key: a foreign key can reference it. [More](modules/02-modeling-basics/advanced.en.md)
