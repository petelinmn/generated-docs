---
title: "High availability: basics"
lang: en
track: mssql
kind: module
doc: basics
slug: 11-high-availability
part: 3
tags: [mssql,high-availability,always-on,replication,log-shipping,failover]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# High availability: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [backups](../12-backups-and-recovery/basics.en.md) · **Time:** ~2 h

> This module describes topologies from the documentation: a cluster cannot be built on a single learning container, so multi-node examples were not run here.

## Two measures

- **RPO**: how much data you may lose.
- **RTO**: how soon you must recover.

Agree on them first, then choose technology.

## Four approaches

| Technology | Protects | Data copies | Automatic failover |
|---|---|---|---|
| Failover Cluster Instance (FCI) | the whole instance | one, on shared storage | yes, by the cluster |
| Availability Group (AG) | a set of databases | each replica has its own | possible |
| Log shipping | a database, through log backups | its own on the secondary | no |
| Replication | chosen objects | at the subscriber | not a failover tool |

HA does not replace [backups](../12-backups-and-recovery/overview.en.md): a mistaken `DELETE` is repeated on every replica.

## Beginner mistakes

- ❌ "We have an AG, no backups needed."
- ❌ A failover never tested.

## Sources

- [Always On availability groups](https://learn.microsoft.com/sql/database-engine/availability-groups/windows/overview-of-always-on-availability-groups-sql-server?view=sql-server-ver16)
- [Failover cluster instances](https://learn.microsoft.com/sql/sql-server/failover-clusters/windows/always-on-failover-cluster-instances-sql-server?view=sql-server-ver16)

## Related materials

- [Replication in system design](../../../system-design/modules/06-replication-and-partitioning/overview.en.md)
