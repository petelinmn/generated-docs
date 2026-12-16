---
title: "The storage engine: expert theory"
lang: en
track: mongodb
kind: module
doc: expert
slug: 13-storage-engine
part: 3
tags: [mongodb, wiredtiger, compression, cache, journal]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# The storage engine: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## MVCC

A read sees a snapshot, writers do not block readers. A conflict on one document gives `WriteConflict`, and the server retries single operations itself. Long transactions and cursors keep old versions alive and inflate the cache.

## Eviction

When the cache is about 80% full (or 5% of dirty pages), eviction threads start freeing it; at 95% (20% dirty) application threads are drawn into the work and latencies grow.

## Recovery

After a crash the last checkpoint is taken and the journal is applied.

## Reference

| Setting | Meaning |
|---|---|
| `storage.wiredTiger.engineConfig.cacheSizeGB` | cache size |
| `blockCompressor` | `none`, `snappy`, `zlib`, `zstd` |
| `storage.journal.commitIntervalMs` | journal flush frequency |

| Command | What it shows |
|---|---|
| `db.serverStatus().wiredTiger` | cache, eviction |
| `db.coll.stats()` | sizes and indexes |
| `compact` | defragmenting a collection |

## Gotchas

### Gotcha 1. The cache in a container

Limit `cacheSizeGB` by the container limit and leave memory for other buffers.

### Gotcha 2. Data size against disk

`size` is uncompressed data, `storageSize` is the disk used.

### Gotcha 3. `compact` as a habit

Usually not needed: space is reused; the command loads the node.

## Code review checklist

- [ ] The cache size matches the machine
- [ ] Compression is chosen for the data
- [ ] Eviction and dirty pages are monitored
- [ ] Disk has room for the journal and indexes
- [ ] No long transactions
- [ ] Changes are checked on a real volume

## Interview questions

**1. The default engine?**

<details><summary>Answer</summary>

WiredTiger.

</details>

**2. What is a checkpoint?**

<details><summary>Answer</summary>

A consistent snapshot in the data files.

</details>

**3. Why a journal?**

<details><summary>Answer</summary>

To recover changes after the checkpoint.

</details>

**4. The default cache size?**

<details><summary>Answer</summary>

Half of (RAM − 1 GB), at least 256 MB.

</details>

**5. How is `zstd` better than snappy?**

<details><summary>Answer</summary>

Compresses harder, costs more CPU.

</details>

**6. Trick: does the file shrink after `deleteMany`?**

<details><summary>Answer</summary>

Not at once.

</details>

**7. What is MVCC?**

<details><summary>Answer</summary>

Reading snapshots without blocking readers.

</details>

**8. Where are indexes?**

<details><summary>Answer</summary>

In separate files with prefix compression.

</details>

**9. What happens when the cache overflows?**

<details><summary>Answer</summary>

Eviction, rising latencies.

</details>

**10. What harms the cache?**

<details><summary>Answer</summary>

Long transactions and hot big documents.

</details>

## Cheat sheet

```text
WiredTiger: B-tree, compression (snappy default), MVCC
cache = 50% of (RAM - 1 GB), min 256 MB
journal + checkpoint every 60 s
stats(): size (uncompressed) vs storageSize (on disk)
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [MongoDB Manual: WiredTiger storage engine](https://www.mongodb.com/docs/manual/core/wiredtiger/)
- [MongoDB Manual: Journaling](https://www.mongodb.com/docs/manual/core/journaling/)
- [MongoDB Manual: compact](https://www.mongodb.com/docs/manual/reference/command/compact/)
