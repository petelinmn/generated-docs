---
title: "Data Guard"
lang: en
track: oracle
kind: module
doc: overview
slug: 12-data-guard
part: 3
levels: [1, 2, 3, 4]
tags: [oracle, data-guard, standby, switchover, failover, protection-mode, replication]
versions: "Oracle AI Database 26ai Free 23.26"
status: draft
updated: 2026-12-16
---

# Data Guard

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

**Data Guard** keeps a standby database that receives the redo of the primary and applies it. On a failure or maintenance the role moves: a **switchover** is a planned exchange without loss, a **failover** an emergency one. The protection mode decides what you pay for safety: commit latency or the risk of losing the last transactions. Data Guard is part of Enterprise Edition; Free does not have it.

## Key ideas

- A standby applies the redo of the primary
- Switchover is planned, failover is emergency
- The protection mode is a trade-off
- `FORCE LOGGING` is a must
- Rehearse switching
- It does not replace backup

## Minimal example

```sql
SELECT database_role, open_mode, protection_mode, switchover_status FROM v$database;
```

```text
DATABASE_ROLE    OPEN_MODE    PROTECTION_MODE      SWITCHOVER_STATUS
---------------- ------------ -------------------- --------------------
PRIMARY          READ WRITE   MAXIMUM PERFORMANCE  NOT ALLOWED
```

## When you need this

- **Needed:** when a failure of a server or a site is not acceptable.
- **Does not replace:** backups.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | the idea, kinds of standby, the role |
| [2. Advanced](advanced.en.md) | preparation, modes, broker |
| [3. Expert](expert.en.md) | transport, monitoring, return after failover |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |

## Related materials

- [Previous module: RMAN](../11-backup-and-rman/overview.en.md)
- [Next module: RAC and availability](../13-rac-and-availability/overview.en.md)
- [PostgreSQL: replication](../../../postgresql/modules/11-replication-ha/overview.en.md)
- [Distributed systems: replication](../../../distributed-systems/overview.en.md)
- [Track glossary](../../glossary.en.md)
