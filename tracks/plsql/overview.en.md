---
title: "PL/SQL"
lang: en
track: plsql
kind: track
doc: overview
slug: plsql
tags: [plsql, oracle, cursor, exception, package, trigger, bulk-collect]
versions: "Oracle AI Database 26ai Free 23.26"
default_level: 4
status: draft
updated: 2026-12-16
---

# PL/SQL

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

PL/SQL is the procedural language of Oracle: variables, control structures, exceptions, procedures and packages that run inside the server next to the data. It is used for business logic of enterprise systems, batch jobs and triggers. The database itself is covered by the [Oracle](../oracle/overview.en.md) track.

**Prerequisites:** [SQL](../sql/overview.en.md) (modules 01–06).

## Environment

| What | Tool |
|---|---|
| Database | Oracle AI Database 26ai Free 23.26 in the container `container-registry.oracle.com/database/free:latest-lite` |
| Client | SQL\*Plus from the container: `docker exec -it learn-oracle sqlplus …`; two-session experiments need two windows |
| Module code | levels 1–4 have no `code/`; examples are inside the documents |
| How to start | see the [basics of the architecture module](../oracle/modules/01-architecture/basics.en.md) |

## Roadmap

Learning progress is tracked in [PROGRESS.md](../../PROGRESS.md). Modules are generated at detail level **4** by default (theory and self-check, no code), see [detail levels](../../README.en.md#detail-levels).

### Part 1. Fundamentals

- [01 · PL/SQL language basics](modules/01-language-basics/overview.en.md) — block, variables, conditions, loops, `NULL`
- [02 · SQL inside PL/SQL](modules/02-sql-in-plsql/overview.en.md) — `SELECT INTO`, DML, `%TYPE`, `MERGE`
- [03 · Cursors](modules/03-cursors/overview.en.md) — implicit, explicit, `FOR UPDATE`, `REF CURSOR`
- [04 · Exceptions](modules/04-exceptions/overview.en.md) — predefined and custom, propagation, `RAISE_APPLICATION_ERROR`
- [05 · Procedures and functions](modules/05-procedures-and-functions/overview.en.md) — parameters, `AUTHID`, calling from SQL

### Part 2. Advanced topics

- [06 · Packages](modules/06-packages/overview.en.md) — specification and body, package state, overloading
- [07 · Collections and records](modules/07-collections-and-records/overview.en.md) — associative arrays, nested tables, `VARRAY`
- [08 · Bulk processing](modules/08-bulk-processing/overview.en.md) — `BULK COLLECT`, `FORALL`, `SAVE EXCEPTIONS`
- [09 · Triggers](modules/09-triggers/overview.en.md) — row and statement level, compound, mutating table
- [10 · Dynamic SQL](modules/10-dynamic-sql/overview.en.md) — `EXECUTE IMMEDIATE`, `DBMS_SQL`, injection protection

### Part 3. Expert topics

- [11 · Transactions in PL/SQL](modules/11-transactions-in-plsql/overview.en.md) — autonomous transactions, boundaries, retries
- [12 · Performance](modules/12-performance/overview.en.md) — context switches, profiling, result cache
- [13 · Object types and pipelined functions](modules/13-object-types-and-pipelined/overview.en.md) — types with methods, table functions
- [14 · Scheduler and concurrency](modules/14-scheduler-and-concurrency/overview.en.md) — `DBMS_SCHEDULER`, queues, locks
- [15 · Testing and code review](modules/15-testing-and-code-review/overview.en.md) — utPLSQL, standards, review

## Related tracks

- [Oracle Database](../oracle/overview.en.md) — the database the code runs in
- [SQL](../sql/overview.en.md) — the query language inside blocks
- [PostgreSQL](../postgresql/overview.en.md) — the related PL/pgSQL language
- [Software design](../software-design/overview.en.md) — principles and code review
- [Glossary](glossary.en.md) — short explanations of the track terms

## Sources

- [Oracle AI Database 26ai Documentation](https://docs.oracle.com/en/database/oracle/oracle-database/26/index.html)
- [PL/SQL Language Reference](https://docs.oracle.com/en/database/oracle/oracle-database/26/lnpls/overview.html)
