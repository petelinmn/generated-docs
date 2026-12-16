---
title: "Data Guard: basics"
lang: en
track: oracle
kind: module
doc: basics
slug: 12-data-guard
part: 3
tags: [oracle, data-guard, standby, switchover, failover, protection-mode, replication]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Data Guard: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Redo and recovery](../09-redo-and-recovery/basics.en.md), [Backup](../11-backup-and-rman/basics.en.md) · **Time:** ~3 h

The module is about standby databases.

> ⚠️ Verify: Oracle Free has no Data Guard option, so creating a standby, switchover and failover were **not run** here and are described from the documentation. Only the state of a single database was checked with queries. The output is copied from a run in SQL\*Plus on Oracle AI Database 26ai Free 23.26 (`SET SERVEROUTPUT ON`) in a separate empty schema. The blocks run in order in one session: each one uses the objects of the previous ones.

## How it works

```mermaid
flowchart LR
  A[Primary: LGWR] -->|redo| B[Standby: redo apply]
  B --> C[(copy of the database)]
```

The primary ships redo, the standby applies it.

| Kind of standby | How it applies | Can be read |
|---|---|---|
| physical | the same blocks (media recovery) | with the Active Data Guard licence |
| logical | as SQL | yes |
| snapshot | temporarily open for writes | yes |

## The state of an ordinary database

```sql
SELECT database_role, open_mode, protection_mode, switchover_status FROM v$database;
```

```text
DATABASE_ROLE    OPEN_MODE    PROTECTION_MODE      SWITCHOVER_STATUS
---------------- ------------ -------------------- --------------------
PRIMARY          READ WRITE   MAXIMUM PERFORMANCE  NOT ALLOWED
```

A single database has the `PRIMARY` role and nothing to switch to (`NOT ALLOWED`).

```sql
SELECT parameter, value FROM v$option WHERE parameter IN ('Oracle Data Guard', 'Managed Standby') ORDER BY parameter;
```

```text
PARAMETER                                                        VALUE
---------------------------------------------------------------- --------------------
Managed Standby                                                  FALSE
Oracle Data Guard                                                FALSE
```

## What to remember

- A standby applies the redo of the primary
- Switchover is planned, failover is emergency
- The protection mode is a trade-off
- `FORCE LOGGING` is a must
- Rehearse switching
- It does not replace backup

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [Data Guard Concepts and Administration](https://docs.oracle.com/en/database/oracle/oracle-database/26/sbydb/index.html)
- [Data Guard Broker](https://docs.oracle.com/en/database/oracle/oracle-database/26/dgbkr/index.html)
