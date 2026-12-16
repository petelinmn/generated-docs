---
title: "Transactions and consistency: expert theory"
lang: en
track: mongodb
kind: module
doc: expert
slug: 08-transactions-and-consistency
part: 2
tags: [mongodb, transactions, write-concern, read-concern, consistency]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Transactions and consistency: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Levels

| Read concern | What it reads |
|---|---|
| `local` (default) | fresh data of the node, it may be rolled back |
| `majority` | data acknowledged by the majority |
| `linearizable` | reflects all completed majority writes; primary only |
| `snapshot` | a consistent snapshot |

## Causal consistency

In a session with `causalConsistency` the next operation reads not before the previous write, even from a secondary when `majority` is used.

## Transaction limits

By default a transaction lives at most 60 seconds (`transactionLifetimeLimitSeconds`). Long transactions hold a snapshot and press on the WiredTiger cache. If all that is needed fits one document, no transaction is needed.

## Reference

| Parameter | Values |
|---|---|
| `w` | `1`, `"majority"`, a number, a tag |
| `j` | wait for the journal |
| `wtimeout` | the wait limit (the write is not cancelled!) |
| `readConcern.level` | `local`, `available`, `majority`, `linearizable`, `snapshot` |
| `readPreference` | `primary` … `nearest` |

| Error label | Action |
|---|---|
| `TransientTransactionError` | retry the whole transaction |
| `UnknownTransactionCommitResult` | retry the commit |

## Gotchas

### Gotcha 1. `wtimeout` does not cancel the write

A timeout error means acknowledgement was not received, not that the write is absent.

### Gotcha 2. A retry without idempotence

Side effects (mail) inside the transaction function run again.

### Gotcha 3. Transactions everywhere as in SQL

They cost more than single operations; revisit the model first.

## Code review checklist

- [ ] Related data in one document where possible
- [ ] There is a retry by error labels
- [ ] No external effects inside a transaction
- [ ] A `writeConcern` for important data
- [ ] Transactions are short
- [ ] An unknown commit result is handled

## Interview questions

**1. Is a write of one document atomic?**

<details><summary>Answer</summary>

Yes.

</details>

**2. What do transactions require?**

<details><summary>Answer</summary>

A replica set or sharded cluster.

</details>

**3. What is write concern majority?**

<details><summary>Answer</summary>

Acknowledgement by the majority of nodes.

</details>

**4. What is read concern?**

<details><summary>Answer</summary>

A guarantee of which data is read.

</details>

**5. Trick: does `wtimeout` roll back the write?**

<details><summary>Answer</summary>

No.

</details>

**6. What to do with WriteConflict?**

<details><summary>Answer</summary>

Retry the transaction.

</details>

**7. The transaction time limit?**

<details><summary>Answer</summary>

60 seconds by default.

</details>

**8. What is a rollback in a replica set?**

<details><summary>Answer</summary>

Undoing writes not acknowledged by the majority after a primary change.

</details>

**9. Why causal consistency?**

<details><summary>Answer</summary>

To read your writes.

</details>

**10. When is no transaction needed?**

<details><summary>Answer</summary>

When the model allows one document.

</details>

## Cheat sheet

```text
session.withTransaction(fn)  -- retries transient errors
w: "majority" (durable)  j: true (journaled)
read: local | majority | linearizable | snapshot
limit 60 s, needs replica set
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [MongoDB Manual: Transactions](https://www.mongodb.com/docs/manual/core/transactions/)
- [MongoDB Manual: Production considerations](https://www.mongodb.com/docs/manual/core/transactions-production-consideration/)
- [MongoDB Manual: Write concern](https://www.mongodb.com/docs/manual/reference/write-concern/)
- [MongoDB Manual: Read concern](https://www.mongodb.com/docs/manual/reference/read-concern/)
- [MongoDB Manual: Causal consistency](https://www.mongodb.com/docs/manual/core/read-isolation-consistency-recency/)
