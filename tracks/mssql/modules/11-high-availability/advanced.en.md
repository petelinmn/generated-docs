---
title: "High availability: advanced"
lang: en
track: mssql
kind: module
doc: advanced
slug: 11-high-availability
part: 3
tags: [mssql,high-availability,always-on,replication,log-shipping,failover]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# High availability: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Availability groups

One **primary** replica accepts writes, **secondaries** receive and apply the log.

| Commit mode | Behaviour | Risk |
|---|---|---|
| synchronous | the primary waits until the secondary has hardened the log | higher latency |
| asynchronous | does not wait | possible data loss |

Automatic failover is possible only when both the primary and the target replica run synchronously with `FAILOVER_MODE = AUTOMATIC`. For an asynchronous replica only forced failover with possible loss is available.

| Cluster type | When |
|---|---|
| `WSFC` | a Windows Server failover cluster |
| `EXTERNAL` | another manager, e.g. Pacemaker on Linux |
| `NONE` | no manager: read scale, no automatic failover |

The application connects through a **listener**, the group's network name; `ApplicationIntent=ReadOnly` in the connection string routes reads when routing is configured.

## Monitoring

```sql
SELECT SERVERPROPERTY('IsHadrEnabled');   -- 0 on the learning container

SELECT ar.replica_server_name, rs.synchronization_state_desc, rs.log_send_queue_size, rs.redo_queue_size
FROM sys.dm_hadr_database_replica_states rs
JOIN sys.availability_replicas ar ON ar.replica_id = rs.replica_id;   -- no rows without an AG
```

`log_send_queue_size` is log not yet sent (possible loss), `redo_queue_size` is not yet applied (failover delay and read lag).

## Log shipping

Jobs **ship the log**: backup on the primary, copy and restore on the secondary; there is an alert job and an optional monitor server. Failover is manual.

## Replication

The main kinds are transactional, snapshot and merge; there are also peer-to-peer, bidirectional and updatable subscriptions. It is for moving data, not a substitute for HA.

## Sources

- [Availability modes](https://learn.microsoft.com/sql/database-engine/availability-groups/windows/availability-modes-always-on-availability-groups?view=sql-server-ver16)
- [Log shipping](https://learn.microsoft.com/sql/database-engine/log-shipping/about-log-shipping-sql-server?view=sql-server-ver16)
- [Types of replication](https://learn.microsoft.com/sql/relational-databases/replication/types-of-replication?view=sql-server-ver16)

## Related materials

- [Operations](../14-operations/overview.en.md)
