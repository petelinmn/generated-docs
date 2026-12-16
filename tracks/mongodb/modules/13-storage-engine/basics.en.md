---
title: "The storage engine: basics"
lang: en
track: mongodb
kind: module
doc: basics
slug: 13-storage-engine
part: 3
tags: [mongodb, wiredtiger, compression, cache, journal]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# The storage engine: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Indexes](../05-indexes/overview.en.md), [Replication](../09-replication/overview.en.md) · **Time:** ~2 h

The module is about how MongoDB stores data on disk and in memory. The output is copied from a run in `mongosh` on MongoDB 8.3 (Docker, a single-node replica set); your identifiers and times will differ.

## Compression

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

The same data takes different space: by default collections are compressed with `snappy`, `zstd` compresses harder at the cost of CPU. The repetitive test data compresses unusually well; a real ratio is more modest.

## The cache

```javascript
const c = db.serverStatus().wiredTiger.cache;
print("cache limit, MB:", Math.round(c["maximum bytes configured"] / 1024 / 1024));
print("used not above limit:", c["bytes currently in the cache"] <= c["maximum bytes configured"]);
print("engine:", db.serverStatus().storageEngine.name)
```

```text
cache limit, MB: 15472
used not above limit: true
engine: wiredTiger
```

By default the WiredTiger cache is 50% of (RAM − 1 GB), but not less than 256 MB.

## What to remember

- WiredTiger
- Compression saves disk
- The cache matters most
- Journal + checkpoint
- Space is reused

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: WiredTiger storage engine](https://www.mongodb.com/docs/manual/core/wiredtiger/)
- [MongoDB Manual: Journaling](https://www.mongodb.com/docs/manual/core/journaling/)
- [MongoDB Manual: compact](https://www.mongodb.com/docs/manual/reference/command/compact/)
