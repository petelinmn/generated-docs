---
title: "The storage engine"
lang: en
track: mongodb
kind: module
doc: overview
slug: 13-storage-engine
part: 3
levels: [1, 2, 3, 4]
tags: [mongodb, wiredtiger, compression, cache, journal]
versions: "MongoDB 8.3"
status: draft
updated: 2027-01-02
---

# The storage engine

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

The main engine is **WiredTiger**: B-trees, block compression, its own cache, MVCC, a **journal** and checkpoints. Understanding the cache and compression answers most questions about memory and disk.

## Key ideas

- WiredTiger
- Compression saves disk
- The cache matters most
- Journal + checkpoint
- Space is reused

## Minimal example

```javascript
for (const [name, compressor] of [["plain", "none"], ["snappy", "snappy"], ["zstd", "zstd"]]) {
  db.createCollection(name, { storageEngine: { wiredTiger: { configString: "block_compressor=" + compressor } } });
  const docs = [];
  for (let i = 0; i < 20000; i++) docs.push({ _id: i, city: "London", note: "the quick brown fox ".repeat(10) });
  db[name].insertMany(docs);
}
db.adminCommand({ fsync: 1 });   // flush to disk before measuring
for (const name of ["plain", "snappy", "zstd"]) {
  const s = db[name].stats();
  print(name.padEnd(7), "data KB", Math.round(s.size / 1024), "| disk KB", Math.round(s.storageSize / 1024));
}
```

```text
plain   data KB 4727 | disk KB 5192
snappy  data KB 4727 | disk KB 548
zstd    data KB 4727 | disk KB 196
```

## When you need this

- **Needed:** planning disk and memory, analysing latencies.
- **Not needed:** tuning defaults without measurements.

## Levels of material

| Level | What is inside |
|---|---|
| [1. Basics](basics.en.md) | compression and cache |
| [2. Advanced](advanced.en.md) | indexes, deletion, the write path |
| [3. Expert](expert.en.md) | MVCC, eviction, recovery |
| [4. Quiz](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| [Practicum](practice.en.md) | all commands in order: from an empty terminal to cleanup |

## Related materials

- [Next module: security and operations](../14-security-and-operations/overview.en.md)
- [Database internals](../../../databases-internals/overview.en.md)
- [Linux](../../../linux/overview.en.md)
- [Track glossary](../../glossary.en.md)
