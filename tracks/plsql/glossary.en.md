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
