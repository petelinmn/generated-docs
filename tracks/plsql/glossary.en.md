---
title: "Glossary: PL/SQL"
lang: en
track: plsql
kind: track
doc: glossary
slug: plsql
tags: [glossary]
versions: ""
status: draft
updated: 2026-12-16
---

# Glossary: PL/SQL

🌐 [Русский](glossary.ru.md) · **English**

## Anonymous block

<!-- match: anonymous block -->

A nameless PL/SQL block that is not stored in the database. [Read more](modules/01-language-basics/basics.en.md)

## %TYPE

<!-- match: `%TYPE`, `%ROWTYPE` -->

Declaring a variable with the type of a column (`%TYPE`) or a table row (`%ROWTYPE`). [Read more](modules/02-sql-in-plsql/basics.en.md)

## NO_DATA_FOUND

<!-- match: NO_DATA_FOUND -->

An exception: `SELECT INTO` found no rows. [Read more](modules/02-sql-in-plsql/basics.en.md)

## Cursor

<!-- match: cursor, cursors -->

A pointer to a query result; Oracle creates implicit ones, the code declares explicit ones. [Read more](modules/03-cursors/basics.en.md)

## REF CURSOR

<!-- match: REF CURSOR, SYS_REFCURSOR -->

A variable referring to an open cursor; lets a result be returned to the caller. [Read more](modules/03-cursors/advanced.en.md)

## Context switch

<!-- match: context switch, context switches -->

Moving between the SQL engine and the PL/SQL engine; expensive on every row of a loop. [Read more](modules/01-language-basics/expert.en.md)

## Bind variable

<!-- match: bind variable, bind variables -->

A value passed to SQL separately from the text: the plan is reused and injection is impossible. [Read more](modules/02-sql-in-plsql/expert.en.md)

## BULK COLLECT and FORALL

<!-- match: BULK COLLECT, FORALL -->

Reading rows into a collection in a batch and running DML for the whole batch in one engine switch. [Read more](modules/08-bulk-processing/basics.en.md)

## Mutating table

<!-- match: mutating table -->

A table being changed by the current statement: a row trigger cannot read it (ORA-04091). [Read more](modules/09-triggers/advanced.en.md)

## Dynamic SQL

<!-- match: dynamic SQL, EXECUTE IMMEDIATE -->

SQL whose text is built at run time. [Read more](modules/10-dynamic-sql/basics.en.md)

## Autonomous transaction

<!-- match: autonomous transaction, `AUTONOMOUS_TRANSACTION` -->

An independent transaction inside another one: it commits separately and does not see the uncommitted data of the caller. [Read more](modules/11-transactions-in-plsql/expert.en.md)

## Result cache

<!-- match: `RESULT_CACHE`, result cache -->

A cache of function and query results in the SGA, dropped when the tables read change. [Read more](modules/12-performance/advanced.en.md)

## Pipelined function

<!-- match: pipelined function, pipelined functions, `PIPELINED`, `PIPE ROW` -->

A table function that returns rows one by one without accumulating the whole result. [Read more](modules/13-object-types-and-pipelined/advanced.en.md)

## DBMS_SCHEDULER

<!-- match: `DBMS_SCHEDULER`, DBMS_SCHEDULER -->

The built-in job scheduler of the database with schedules and a run log. [Read more](modules/14-scheduler-and-concurrency/basics.en.md)

## utPLSQL

<!-- match: utPLSQL -->

A widespread unit testing framework for PL/SQL. [Read more](modules/15-testing-and-code-review/advanced.en.md)
