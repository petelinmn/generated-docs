---
title: "13 · Reliability and disaster recovery"
lang: en
track: cloud
kind: module
doc: overview
slug: 13-reliability-and-disaster-recovery
part: 3
levels: [1, 2, 3, 4]
tags: [reliability, disaster-recovery, availability-zones, rpo-rto, backup]
versions: "Azure reliability; Azure.Storage.Blobs 12.30.2; .NET 11"
status: draft
updated: 2026-12-07
---

# 13 · Reliability and disaster recovery

🌐 [Русский](overview.ru.md) · **English**

> Failures are inevitable. Availability zones protect you within a region, a recovery plan against losing the region, and only backups against human error or an attacker. Two numbers set the goals: RTO and RPO.

## In short

The availability and asynchronous replication calculations are C# models. A real Blob Storage client went to the secondary address when the primary failed, answered by a stub. Region failover and restores were not performed.

## Key ideas

- Dependencies in a row multiply availability downwards.
- Zone-redundant survives losing a zone, not a region.
- A region pair alone gives no failover.
- Replication copies mistakes too: backups are needed.
- A restore never tested is a hope, not a plan.

## Minimal example

```text
RPO — how much data (measured in time) may be lost
RTO — how long the application may be unavailable

last backup / replicated write      failure                service restored
------------|------------------------|-----------------------------|------>
             <-------- RPO -------->  <----------- RTO ----------->
```

## When to use and when not

| Threat | Protection |
|---|---|
| A server or rack failure | several instances |
| A datacentre failure | availability zones |
| Loss of a region | a second region and a failover plan |
| Deleted or corrupted data | backups, PITR, soft delete |
| An attacker with admin rights | immutable and isolated copies |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | SLA, zones, regions, RPO and RTO |
| [2. Advanced theory](advanced.en.md) | redundancy, backups, DR strategies |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn cloud 13-reliability-and-disaster-recovery level 5` |
| 6. Tests | not created yet — `/learn cloud 13-reliability-and-disaster-recovery level 6` |

## Related materials

- [Reliability patterns](../../../system-design/modules/09-reliability-patterns/overview.en.md)
- [Multi-region and DR](../../../system-design/modules/16-multi-region-and-dr/overview.en.md)
- [01 · Cloud fundamentals](../../modules/01-cloud-fundamentals/overview.en.md)
- [04 · Storage](../../modules/04-storage/overview.en.md)
- [12 · Observability](../../modules/12-observability/overview.en.md)
