---
title: "Replication"
lang: en
track: mongodb
kind: module
doc: overview
slug: 09-replication
part: 2
levels: [1, 2, 3, 4]
tags: [mongodb, replication, replica-set, elections, oplog, read-preference]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# Replication

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

A **replica set** is several nodes with the same data: one **primary** takes writes, **secondaries** repeat them from the **oplog**. When the primary fails the majority elects a new one. Without a majority writes stop.

## Key ideas

- One primary
- The oplog carries changes
- A majority is needed
- A secondary may lag
- The application must survive elections

## Minimal example

```bash
docker stop learn-rs1     # then wait a few seconds and ask a live member
docker exec learn-rs2 mongosh --quiet --eval 'rs.status().members.map(m => m.name.split(":")[0] + " " + m.stateStr)'
```

```text
[
  'learn-rs1 (not reachable/healthy)',
  'learn-rs2 PRIMARY',
  'learn-rs3 SECONDARY'
]
```

## When you need this

- **Needed:** any production installation.
- **One node:** development only (as in module examples).

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | the set, oplog, reads and writes |
| [2. Advanced](advanced.en.md) | failure, majority, read preference |
| [3. Expert](expert.en.md) | elections, rollback, lag |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [Next module: schema validation](../10-schema-validation/overview.en.md)
- [Sharding](../12-sharding/overview.en.md)
- [Distributed systems](../../../distributed-systems/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)
- [Docker](../../../docker/overview.en.md)
- [Track glossary](../../glossary.en.md)
