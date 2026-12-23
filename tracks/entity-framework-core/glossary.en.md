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
updated: 2026-12-23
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

<!-- match: context pooling, DbContext pooling, context pool, `AddDbContextPool`, `AddPooledDbContextFactory` -->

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

## IQueryable

<!-- match: IQueryable -->

A description of a query as an expression tree: it runs at enumeration, not at building. [More](modules/03-querying-with-linq/basics.en.md)

## Deferred execution

<!-- match: deferred execution -->

A query runs when enumerated (`ToList`, `foreach`, `Count`), not when the operator chain is built. [More](modules/03-querying-with-linq/basics.en.md)

## Projection

<!-- match: projection, projections -->

`Select` into a new type: only the needed columns are selected and objects are not tracked. [More](modules/03-querying-with-linq/basics.en.md)

## Expression tree

<!-- match: expression tree, expression trees -->

The data structure into which the compiler turns a lambda for `IQueryable`; the provider takes it apart and builds SQL. [More](modules/03-querying-with-linq/expert.en.md)

## Client evaluation

<!-- match: client evaluation -->

Running part of a query in application memory rather than in the database; allowed only in the outer projection or after `AsEnumerable()`. [More](modules/03-querying-with-linq/advanced.en.md)

## SaveChanges

<!-- match: SaveChanges -->

The context method that sends accumulated changes to the database in one transaction and returns the number of affected rows. [More](modules/04-saving-data/basics.en.md)

## Entity state

<!-- match: entity state, entity states, `EntityState` -->

One of Detached, Unchanged, Added, Modified, Deleted: the tracker picks the command to send from it. [More](modules/04-saving-data/basics.en.md)

## ExecuteUpdate / ExecuteDelete

<!-- match: `ExecuteUpdate`, `ExecuteDelete` -->

Bulk UPDATE and DELETE in one command, bypassing the tracker and SaveChanges. [More](modules/04-saving-data/advanced.en.md)

## Foreign key

<!-- match: foreign key, foreign keys, `HasForeignKey` -->

A column of the dependent table that refers to the principal's key; in EF Core a property like CustomerId. [More](modules/05-relationships/basics.en.md)

## Navigation property

<!-- match: navigation, navigations, navigation property, navigation properties -->

A class property that refers to a related entity or collection (Order.Customer, Customer.Orders). [More](modules/05-relationships/basics.en.md)

## Fix-up

<!-- match: fix-up -->

Automatic reconciliation of navigations and keys of tracked objects without database queries. [More](modules/05-relationships/basics.en.md)

## Cascade delete

<!-- match: cascade delete, `Cascade`, `OnDelete` -->

Deleting dependent rows together with the principal; set via OnDelete (Cascade, Restrict, SetNull). [More](modules/05-relationships/advanced.en.md)

## Migration

<!-- match: migration, migrations, `Migrate` -->

A versioned schema change written as code: Up applies it, Down reverts it; applied ones are stored in __EFMigrationsHistory. [More](modules/06-migrations/basics.en.md)

## Model snapshot

<!-- match: model snapshot, `ModelSnapshot` -->

Code describing the model as of the last migration; a new migration is built as the difference from it, not from the database. [More](modules/06-migrations/expert.en.md)

## Eager loading

<!-- match: eager loading, `Include`, `ThenInclude` -->

Loading related data in the same query through a JOIN: Include and ThenInclude. [More](modules/07-loading-related-data/basics.en.md)

## N+1 problem

<!-- match: N+1, N+1 problem -->

One query for the list plus one per element; cured by Include, a projection or an aggregate. [More](modules/07-loading-related-data/advanced.en.md)

## Split query

<!-- match: `AsSplitQuery`, split query, split queries -->

A mode in which each included collection is loaded by a separate command, without row multiplication. [More](modules/07-loading-related-data/advanced.en.md)

## Lazy loading

<!-- match: lazy loading, `UseLazyLoadingProxies` -->

Loading a navigation on its first access through a proxy; convenient but easily gives N+1. [More](modules/07-loading-related-data/advanced.en.md)

## Change tracker

<!-- match: change tracker, `ChangeTracker`, tracker -->

The context component that keeps tracked entities, their states and value snapshots; SaveChanges builds commands from it. [More](modules/08-change-tracking/basics.en.md)

## Identity resolution

<!-- match: identity, identity resolution, `AsNoTracking` -->

The guarantee that one row in one context is one object; AsNoTracking does not give it without WithIdentityResolution. [More](modules/08-change-tracking/basics.en.md)

## DetectChanges

<!-- match: `DetectChanges` -->

Comparison of the entities' current values with snapshots of the originals; called automatically on SaveChanges and Entry. [More](modules/08-change-tracking/expert.en.md)

## Optimistic concurrency

<!-- match: optimistic concurrency, optimistic approach -->

A lock-free approach: the conflict is detected on write by a token in WHERE and raises DbUpdateConcurrencyException. [More](modules/09-concurrency/basics.en.md)

## Concurrency token

<!-- match: concurrency token, `IsConcurrencyToken`, `ConcurrencyCheck` -->

A property whose original value is added to WHERE on UPDATE and DELETE to notice someone else's change. [More](modules/09-concurrency/basics.en.md)

## rowversion

<!-- match: `rowversion`, `IsRowVersion`, `Timestamp` -->

A row version the database updates itself on every write (SQL Server); used in EF Core as a concurrency token. [More](modules/09-concurrency/expert.en.md)

## Transaction

<!-- match: transaction, transactions, `BeginTransaction`, `Commit`, `Rollback` -->

A group of operations executed as one whole: either all are applied (Commit) or none (Rollback). [More](modules/10-transactions/basics.en.md)

## Savepoint

<!-- match: savepoint, savepoints, `CreateSavepoint` -->

A mark inside a transaction you can roll back to without undoing earlier work. [More](modules/10-transactions/advanced.en.md)

## Execution strategy

<!-- match: execution strategy, execution strategies, `ExecutionStrategy`, `EnableRetryOnFailure` -->

An object that repeats a whole unit of work on transient connection failures; needed for cloud databases. [More](modules/10-transactions/expert.en.md)

## Owned type

<!-- match: owned type, owned types, `OwnsOne` -->

A type with no identity of its own stored in the owner's table or a JSON column; fits value objects. [More](modules/11-advanced-modeling/basics.en.md)

## Value converter

<!-- match: value converter, value converters, `HasConversion` -->

A transformation of a property value on writing to and reading from the database, for example an enum to a string. [More](modules/11-advanced-modeling/basics.en.md)

## TPH, TPT, TPC

<!-- match: TPH, TPT, TPC -->

Inheritance mapping strategies: one table per hierarchy, a table per type, a table per concrete type. [More](modules/11-advanced-modeling/advanced.en.md)

## Global query filter

<!-- match: global filter, global filters, `HasQueryFilter`, `IgnoreQueryFilters`, query filter -->

A condition added automatically to every query on an entity; used for soft delete and multitenancy. [More](modules/11-advanced-modeling/expert.en.md)

## Raw SQL

<!-- match: raw SQL, `FromSql`, `FromSqlRaw`, `FromSqlInterpolated` -->

Queries written in SQL by hand and executed through FromSql, SqlQuery and ExecuteSql; values are passed as parameters. [More](modules/12-raw-sql/basics.en.md)

## SQL injection

<!-- match: SQL injection, injection -->

An attack in which user input becomes part of the SQL text; prevented by parameters. [More](modules/12-raw-sql/basics.en.md)

## Keyless entity

<!-- match: keyless entity, keyless entities, `HasNoKey` -->

A type without a key for reading from a view or a query; not tracked and not changed. [More](modules/12-raw-sql/expert.en.md)

## Query performance

<!-- match: performance, `AsNoTracking`, projection, projections, `ToQueryString` -->

Measuring and reducing the number and volume of database queries: projections, no tracking, one query instead of a loop. [More](modules/13-performance/basics.en.md)

## Query cache

<!-- match: query cache, compiled query, compiled queries, `EF.CompileQuery` -->

A cache of the LINQ-to-SQL translation by query shape; `EF.CompileQuery` creates a delegate that skips the cache lookup. [More](modules/13-performance/advanced.en.md)

## Keyset paging

<!-- match: keyset paging, keyset pagination -->

Paging by the condition `Id > last` instead of `Skip`: the cost does not grow with the page number. [More](modules/13-performance/expert.en.md)

## InMemory provider

<!-- match: InMemory, InMemory provider, `UseInMemoryDatabase` -->

A non-relational EF Core provider that keeps data in memory; it does not check constraints and does not support transactions or SQL. [More](modules/14-testing/basics.en.md)

## SQLite in-memory

<!-- match: SQLite in-memory, `DataSource=:memory:` -->

An SQLite database in memory that lives while the connection is open; a fast relational option for tests. [More](modules/14-testing/basics.en.md)

## TimeProvider

<!-- match: `TimeProvider`, `FixedClock` -->

The .NET time abstraction: a service accepts it and a test supplies a fixed clock. [More](modules/14-testing/advanced.en.md)

## Testcontainers

<!-- match: Testcontainers -->

A library that starts a Docker container with the production database for the duration of a test. [More](modules/14-testing/expert.en.md)

## EF Core model

<!-- match: EF Core model, `IModel`, `context.Model`, model metadata -->

A description of entity types, properties, keys and relationships that EF Core builds once per context type. [More](modules/15-internals/advanced.en.md)

## Snapshot

<!-- match: snapshot, snapshots, `DetectChanges` -->

A copy of the entity values at load time; `DetectChanges` compares the current values with it. [More](modules/15-internals/expert.en.md)

## Interceptor

<!-- match: interceptor, interceptors, `SaveChangesInterceptor`, `DbCommandInterceptor` -->

A class that EF Core calls when saving, executing a command or working with a connection; it can change the operation or cancel it. [More](modules/16-interceptors-and-auditing/basics.en.md)

## Soft delete

<!-- match: soft delete, soft-delete, soft-deleted, soft deletion -->

Instead of `DELETE` the row is marked with an `IsDeleted` flag, and a global filter hides such rows from queries. [More](modules/16-interceptors-and-auditing/basics.en.md)

## Multitenancy

<!-- match: multitenancy, multi-tenancy, tenant, tenants -->

One database serves several customers (tenants); every row has a `TenantId`, and a filter shows only the current tenant's rows. [More](modules/16-interceptors-and-auditing/advanced.en.md)

## Aggregate

<!-- match: aggregate, aggregates, aggregate root -->

A group of domain objects that changes as a whole through its root and holds its own invariants. [More](modules/17-patterns-and-architecture/basics.en.md)

## Repository

<!-- match: repository, repositories -->

An object that hides storage: loads and saves aggregates with methods in the language of the domain. In EF Core `DbSet` already plays this role. [More](modules/17-patterns-and-architecture/basics.en.md)

## Specification

<!-- match: specification, specifications -->

A named query condition as an object: reusable, combinable and testable on its own. [More](modules/17-patterns-and-architecture/advanced.en.md)

## CQRS

<!-- match: CQRS -->

Separating the write path (commands, aggregates) from the read path (queries, projections). In the simple form — one database, different ways to access it. [More](modules/17-patterns-and-architecture/advanced.en.md)

## Domain event

<!-- match: domain event, domain events -->

A fact that happened in the domain (`CartCheckedOut`); the aggregate collects it, and the receiver gets it after the commit. [More](modules/17-patterns-and-architecture/advanced.en.md)

## Dapper

<!-- match: Dapper -->

A lightweight library for raw SQL: maps result rows to objects; works on the same connection as EF Core. [More](modules/17-patterns-and-architecture/advanced.en.md)

## Expand/contract

<!-- match: expand/contract, expand and contract, expand-contract -->

A change scheme without downtime: first add the new thing and stay compatible with the old code (expand), later remove the old thing (contract). [More](modules/18-migrations-in-production/advanced.en.md)

## Migration bundle

<!-- match: migration bundle, migration bundles, bundle, `efbundle` -->

An executable built with `dotnet ef migrations bundle`: it applies the migrations to the database by itself, given a connection string. [More](modules/18-migrations-in-production/basics.en.md)

## Idempotent script

<!-- match: idempotent script, idempotent scripts -->

An SQL migration script that checks `__EFMigrationsHistory` for what is already applied and is safe to run again. [More](modules/18-migrations-in-production/basics.en.md)

## Shadow property

<!-- match: shadow property -->

A column known to EF Core but not declared as a property of the class; accessed through `Entry(...).Property(...)` and `EF.Property`. [More](modules/11-advanced-modeling/basics.en.md)

## Backing field

<!-- match: backing field -->

A private field EF Core reads and writes instead of a property, letting an aggregate expose a read-only view. [More](modules/17-patterns-and-architecture/basics.en.md)

## Audit log

<!-- match: audit log -->

A table recording who changed what and when; written in the same save as the data it describes. [More](modules/16-interceptors-and-auditing/basics.en.md)

## Value object

<!-- match: value object -->

An object without its own identity, equal by content (an address); mapped as an owned type. [More](modules/11-advanced-modeling/basics.en.md)
