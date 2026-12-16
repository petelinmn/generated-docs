---
title: "Replication: advanced theory"
lang: en
track: mongodb
kind: module
doc: advanced
slug: 09-replication
part: 2
tags: [mongodb, replication, replica-set, elections, oplog, read-preference]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Replication: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## A primary failure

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

The remaining two, a majority of three, elect a new primary in seconds. Writes after the election succeed.

## Without a majority

```javascript
// after stopping a second member only one of three is alive
const h = db.hello();
print("isWritablePrimary:", h.isWritablePrimary, "secondary:", h.secondary);
try { db.items.insertOne({ _id: 3 }) } catch (e) { print(e.codeName) }
```

```text
isWritablePrimary: false secondary: true
NotWritablePrimary
```

One node of three does not become primary: otherwise a network split would give two.

## The return

```bash
docker start learn-rs1 learn-rs3
docker exec learn-rs2 mongosh --quiet --eval 'rs.status().members.map(m => m.name.split(":")[0] + " " + m.stateStr)'
```

```text
[
  'learn-rs1 PRIMARY',
  'learn-rs2 SECONDARY',
  'learn-rs3 SECONDARY'
]
```

`learn-rs1` has `priority: 2`, so after synchronization it became primary again.

## Read preference

| Value | Where to read |
|---|---|
| `primary` (default) | the primary only |
| `primaryPreferred` | the primary, otherwise a secondary |
| `secondary`, `secondaryPreferred` | secondaries |
| `nearest` | the node with the lowest latency |

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: Replication](https://www.mongodb.com/docs/manual/replication/)
- [MongoDB Manual: Replica set elections](https://www.mongodb.com/docs/manual/core/replica-set-elections/)
- [MongoDB Manual: Replica set oplog](https://www.mongodb.com/docs/manual/core/replica-set-oplog/)
- [MongoDB Manual: Read preference](https://www.mongodb.com/docs/manual/core/read-preference/)
