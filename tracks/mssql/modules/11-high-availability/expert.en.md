---
title: "High availability: expert"
lang: en
track: mssql
kind: module
doc: expert
slug: 11-high-availability
part: 3
tags: [mssql,high-availability,always-on,replication,log-shipping,failover]
versions: "SQL Server 2022 (16.x)"
status: draft
updated: 2026-12-01
---

# High availability: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Limits and editions

| What | Value |
|---|---|
| replicas per group | up to 9 (1 primary and 8 secondaries) |
| synchronous replicas including the primary | up to 5 |
| basic availability group (Standard) | 2 replicas, one database, no reads or backups on the secondary |

## How it works

The primary ships log records; the secondary first hardens them to disk (this is what synchronous mode waits for) and then applies them (redo). So synchrony protects against loss but does not guarantee the secondary already **shows** the changes to readers. Reads on a secondary use row versioning.

## FCI and AG together

An FCI protects the instance, but there is one storage, a single point of failure for data. An AG adds separate copies, possibly in another region. They can be combined, but automatic group failover involving an FCI is not supported.

## What does not travel with the database

Instance-level objects (logins, Agent jobs, linked servers, settings) are not synchronized by an AG (a contained availability group in 2022 covers some of them). Check them on every replica.

## Gotchas

- A stopped secondary prevents log truncation on the primary: the log grows.
- After a failover the application needs connection retries.
- Backups and `DBCC CHECKDB` on replicas have restrictions and licensing aspects: check them.
- An asynchronous replica in another region means a non-zero RPO.

## Trade-offs

| Requirement | Option |
|---|---|
| zero loss within a site | synchronous AG |
| region disaster | asynchronous replica and backups |
| simplicity and low cost | log shipping |
| protecting the instance on Windows | FCI |

## Interview questions

**1. RPO and RTO?**

<details><summary>Answer</summary>

Tolerable data loss and recovery time.

</details>

**2. AG versus FCI?**

<details><summary>Answer</summary>

An AG copies databases to separate storage; an FCI moves the instance to another node with shared storage.

</details>

**3. When is automatic failover possible in an AG?**

<details><summary>Answer</summary>

With synchronous mode and `AUTOMATIC` on both replicas and a cluster manager.

</details>

**4. Does an AG protect from a mistaken delete?**

<details><summary>Answer</summary>

No.

</details>

**5. Why a listener?**

<details><summary>Answer</summary>

One name to connect to, whoever is primary.

</details>

**6. Does log shipping fail over automatically?**

<details><summary>Answer</summary>

No.

</details>

**7. What does `redo_queue_size` show?**

<details><summary>Answer</summary>

Log not yet applied on the secondary.

</details>

**8. Trick: does a synchronous replica mean reads on it are current?**

<details><summary>Answer</summary>

Not necessarily: redo may lag.

</details>

**9. What must be set up by hand on replicas?**

<details><summary>Answer</summary>

Instance-level objects.

</details>

**10. Why does the primary's log grow?**

<details><summary>Answer</summary>

A secondary lags or is unavailable.

</details>

## Cheat sheet

- RPO/RTO first.
- HA is not a backup.
- Rehearse failover.

## Sources

- [Basic availability groups](https://learn.microsoft.com/sql/database-engine/availability-groups/windows/basic-availability-groups-always-on-availability-groups?view=sql-server-ver16)
- [Contained availability groups](https://learn.microsoft.com/sql/database-engine/availability-groups/windows/contained-availability-groups-overview?view=sql-server-ver16)
- [Always On availability groups](https://learn.microsoft.com/sql/database-engine/availability-groups/windows/overview-of-always-on-availability-groups-sql-server?view=sql-server-ver16)

## Related materials

- [Consensus and coordination](../../../system-design/modules/12-consensus-and-coordination/overview.en.md)
