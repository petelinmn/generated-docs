---
title: "PL/SQL language basics"
lang: en
track: plsql
kind: module
doc: overview
slug: 01-language-basics
part: 1
levels: [1, 2, 3, 4]
tags: [plsql, block, variable, control-flow, null, compilation, code-review]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# PL/SQL language basics

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

PL/SQL is a procedural language that runs **inside** the Oracle database: variables, conditions, loops and exceptions around SQL. The program unit is a block `DECLARE … BEGIN … EXCEPTION … END`. It is either anonymous or stored (a procedure, a function). Default values are `NULL` and the logic is three-valued.

## Key ideas

- The program unit is a block
- Variables are `NULL` by default
- The logic is three-valued
- A `CASE` statement needs a matching branch
- An object with errors gets `INVALID`
- What SQL can do is not written as a loop

## Minimal example

```sql
BEGIN
  DBMS_OUTPUT.PUT_LINE('Hello from PL/SQL');
END;
/
```

```text
Hello from PL/SQL

PL/SQL procedure successfully completed.
```

## When you need this

- **Needed:** logic next to the data, batch processing, maintaining existing Oracle systems.
- **Not needed:** anything a single SQL statement expresses: write SQL.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | block, variables, scope, conditions and loops |
| [2. Advanced](advanced.en.md) | `NULL`, compilation errors, types |
| [3. Expert](expert.en.md) | compilation, warnings, conditional compilation, two review examples |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Next module: SQL inside PL/SQL](../02-sql-in-plsql/overview.en.md)
- [Oracle: architecture](../../../oracle/modules/01-architecture/overview.en.md)
- [Oracle: tables and data types](../../../oracle/modules/02-tables-and-data-types/overview.en.md)
- [PostgreSQL: functions (PL/pgSQL)](../../../postgresql/modules/07-views-functions/overview.en.md)
- [Track glossary](../../glossary.en.md)
