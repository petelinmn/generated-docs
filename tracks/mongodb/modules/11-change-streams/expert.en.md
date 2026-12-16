---
title: "Change streams: expert theory"
lang: en
track: mongodb
kind: module
doc: expert
slug: 11-change-streams
part: 2
tags: [mongodb, change-streams, resume-token, cdc, oplog]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Change streams: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## What it stands on

A change stream reads the **oplog**, a size-limited internal collection:

```javascript
const o = db.getSiblingDB("local").oplog.rs.stats();
printjson({ capped: o.capped, hasMaxSize: o.maxSize > 0 })
```

```text
{
  capped: true,
  hasMaxSize: true
}
```

If a consumer was down longer than the oplog "window", the token is stale (`ChangeStreamHistoryLost`) and a full resynchronization is needed. Only majority acknowledged writes are delivered, so rolled back events do not arrive.

## Delivery guarantees

Redelivery is possible: processed but the token not saved yet. Make the handler idempotent. The order of events is preserved; in a sharded cluster `mongos` merges the shard streams.

## Reference

| `operationType` | When |
|---|---|
| `insert`, `update`, `replace`, `delete` | document changes |
| `drop`, `rename`, `dropDatabase`, `invalidate` | collection changes |

| Option | Purpose |
|---|---|
| `resumeAfter`, `startAfter`, `startAtOperationTime` | where to read from |
| `fullDocument` | `default`, `updateLookup`, `whenAvailable`, `required` |
| `fullDocumentBeforeChange` | `off`, `whenAvailable`, `required` |
| `maxAwaitTimeMS`, `batchSize` | reading |

## Gotchas

### Gotcha 1. The token saved before processing

A failure after saving loses the event.

### Gotcha 2. A small oplog

A long consumer outage loses the position.

### Gotcha 3. `updateLookup` is not the event snapshot

The document could have changed again.

## Code review checklist

- [ ] The token is saved after processing
- [ ] The handler is idempotent
- [ ] There is behaviour for lost history
- [ ] Filtering on the server, not in the client
- [ ] The oplog window matches outages
- [ ] `invalidate` errors are handled

## Interview questions

**1. What is a change stream?**

<details><summary>Answer</summary>

A stream of change events.

</details>

**2. What is a resume token?**

<details><summary>Answer</summary>

A position to continue from.

</details>

**3. Where do events come from?**

<details><summary>Answer</summary>

From the oplog.

</details>

**4. What does the server need?**

<details><summary>Answer</summary>

A replica set or shards.

</details>

**5. Trick: is exactly-once delivery guaranteed?**

<details><summary>Answer</summary>

No, repeats are possible.

</details>

**6. When does a token stop working?**

<details><summary>Answer</summary>

When the entry is pushed out of the oplog.

</details>

**7. What is a pre-image?**

<details><summary>Answer</summary>

The document before the change; enabled per collection.

</details>

**8. Why better than polling a table?**

<details><summary>Answer</summary>

No need to find changes by time and to catch deletions.

</details>

**9. How to connect to Kafka?**

<details><summary>Answer</summary>

The MongoDB Kafka Connector.

</details>

**10. What does `$match` in `watch` do?**

<details><summary>Answer</summary>

Selects events on the server.

</details>

## Cheat sheet

```text
watch([$match...], {resumeAfter, fullDocument})
save the token AFTER processing; handlers idempotent
source = oplog; too old token -> full resync
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [MongoDB Manual: Change streams](https://www.mongodb.com/docs/manual/changeStreams/)
- [MongoDB Manual: Change events](https://www.mongodb.com/docs/manual/reference/change-events/)
- [MongoDB Manual: Replica set oplog](https://www.mongodb.com/docs/manual/core/replica-set-oplog/)
- [MongoDB Kafka Connector](https://www.mongodb.com/docs/kafka-connector/current/)
