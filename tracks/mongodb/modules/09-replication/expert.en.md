---
title: "Replication: expert theory"
lang: en
track: mongodb
kind: module
doc: expert
slug: 09-replication
part: 2
tags: [mongodb, replication, replica-set, elections, oplog, read-preference]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Replication: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Elections

The protocol is based on Raft: nodes exchange heartbeats every 2 seconds; if the primary is silent longer than `electionTimeoutMillis` (10 seconds by default), a secondary starts an election. At most 7 members vote, up to 50 nodes in total. An even number of votes does not raise resilience; an arbiter votes but keeps no data.

## Rollback

Writes not acknowledged by the majority are rolled back on the old primary when it returns. `w: "majority"` protects from that.

## Lag

`rs.printSecondaryReplicationInfo()` shows the lag. If a secondary lagged more than the oplog keeps, it needs a full initial sync.

## Reference

| Command | What it does |
|---|---|
| `rs.initiate`, `rs.add`, `rs.remove` | membership |
| `rs.status()`, `rs.conf()` | state and settings |
| `rs.stepDown()` | give up primary voluntarily |
| `rs.printReplicationInfo()` | the oplog window |

| Node parameter | Meaning |
|---|---|
| `priority` | the chance to be primary; 0 is never |
| `votes` | taking part in elections |
| `hidden`, `secondaryDelaySecs` | a hidden and delayed node |

## Gotchas

### Gotcha 1. Reading from secondaries for scale

Data may be old, and on a failure the rest will not stand the load.

### Gotcha 2. Two nodes

The failure of one leaves no majority; at least three votes.

### Gotcha 3. An arbiter instead of data

`majority` acknowledgement gets harder when a data node fails.

## Code review checklist

- [ ] At least three voting members
- [ ] Nodes in different zones
- [ ] `w: majority` for important data
- [ ] Lag and the oplog window are monitored
- [ ] The application survives a primary change
- [ ] The driver gets several nodes and the set name

## Interview questions

**1. What is a replica set?**

<details><summary>Answer</summary>

A group of nodes with copies of data.

</details>

**2. Who takes writes?**

<details><summary>Answer</summary>

The primary.

</details>

**3. What is the oplog?**

<details><summary>Answer</summary>

A bounded operation log for replication.

</details>

**4. When do elections start?**

<details><summary>Answer</summary>

The primary is unavailable longer than the timeout.

</details>

**5. Trick: are two nodes of two reliable?**

<details><summary>Answer</summary>

No, the failure of one removes the majority.

</details>

**6. What is a rollback?**

<details><summary>Answer</summary>

Undoing unacknowledged writes of the old primary.

</details>

**7. Why read preference?**

<details><summary>Answer</summary>

To choose where to read from.

</details>

**8. What is an arbiter?**

<details><summary>Answer</summary>

A voting node without data.

</details>

**9. Can a node be forbidden to be primary?**

<details><summary>Answer</summary>

`priority: 0`.

</details>

**10. What does a delayed node do?**

<details><summary>Answer</summary>

Keeps an old state in case of human error.

</details>

## Cheat sheet

```text
1 primary + secondaries, oplog, majority election
rs.status() rs.conf() rs.stepDown()
heartbeat 2 s, electionTimeoutMillis 10 s
no majority -> no primary -> no writes
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [MongoDB Manual: Replication](https://www.mongodb.com/docs/manual/replication/)
- [MongoDB Manual: Replica set elections](https://www.mongodb.com/docs/manual/core/replica-set-elections/)
- [MongoDB Manual: Replica set oplog](https://www.mongodb.com/docs/manual/core/replica-set-oplog/)
- [MongoDB Manual: Read preference](https://www.mongodb.com/docs/manual/core/read-preference/)
