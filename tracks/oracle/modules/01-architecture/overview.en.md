---
title: "Oracle architecture"
lang: en
track: oracle
kind: module
doc: overview
slug: 01-architecture
part: 1
levels: [1, 2, 3, 4]
tags: [oracle, instance, sga, pga, multitenant, pluggable-database, tablespace, segment, data-dictionary]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2027-01-02
---

# Oracle architecture

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

An Oracle server is a **database** (files on disk) and an **instance**: the shared memory called the SGA plus background processes. A container database (CDB) holds pluggable databases (PDB), and an application works inside a PDB. Data lives in tablespaces: segment → extents → blocks (8 KB here). The database describes itself through the data dictionary and the `V$` views.

## Key ideas

- The database is files, the instance is memory and processes
- An application works inside a PDB
- A schema is a user
- Space: tablespace → segment → extent → block
- `COMMIT` waits only for redo
- Bind variables let plans be reused

## Minimal example

```sql
SELECT SYS_CONTEXT('USERENV', 'CON_NAME') AS container,
       SYS_CONTEXT('USERENV', 'SESSION_USER') AS usr,
       SYS_CONTEXT('USERENV', 'CURRENT_SCHEMA') AS schema_name
FROM dual;
```

```text
CONTAINER    USR        SCHEMA_NAME
------------ ---------- ------------
FREEPDB1     LEARN      LEARN
```

## When you need this

- **Needed:** to read plans, diagnose memory and space, and speak one language with a DBA.
- **Can wait:** if you only write simple queries against a ready database.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | instance and database, CDB and PDB, blocks and segments |
| [2. Advanced](advanced.en.md) | memory, processes, dictionary, case of names |
| [3. Expert](expert.en.md) | statement parsing, high water mark, questions |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [Next module: tables and data types](../02-tables-and-data-types/overview.en.md)
- [PL/SQL: language basics](../../../plsql/modules/01-language-basics/overview.en.md)
- [Database internals: pages and buffer pool](../../../databases-internals/modules/01-storage-and-pages/overview.en.md)
- [PostgreSQL: basics](../../../postgresql/modules/01-postgresql-basics/overview.en.md)
- [Track glossary](../../glossary.en.md)
