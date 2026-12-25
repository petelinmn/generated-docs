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
updated: 2026-12-24
---

# The storage engine: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [Indexes](../05-indexes/overview.en.md), [Replication](../09-replication/overview.en.md) · **Time:** ~2 h

## What this module is about

In [module 05](../05-indexes/basics.en.md) indexes sped up queries and in [module 09](../09-replication/basics.en.md) data was copied between nodes. Now it is analysed how a node stores data on disk and in memory. By the end of the module the reader can:

- name the MongoDB storage engine and its main parts (cache, journal, checkpoints);
- choose a compression algorithm for a collection and measure the result;
- estimate the space taken by data and indexes and understand how the cache size is set.

## The model: a warehouse with a working desk

Data permanently lies on disk but it is more convenient to work with it in memory. A storage engine is a “warehouse”: it decides how to pack data into files, what to keep in memory and how not to lose a write on a power failure. MongoDB works with **WiredTiger** by default: data is stored in compressed pages, frequently used pages lie in the **cache**, “the working desk”, and changes are first written to the **journal** so that they can be restored after a failure and are periodically flushed to disk by checkpoints. By default the cache takes half of the RAM minus a gigabyte (but not less than 256 MB); the rest is left to the file cache of the operating system.

```mermaid
flowchart LR
  W["write"] --> C["WiredTiger cache"]
  W --> J["journal"]
  C -->|"checkpoint"| D["compressed data files"]
  J -.->|"recovery after a crash"| C
```

## Preparation

The examples run in `mongosh` on a database connected to MongoDB 8.3 as in [module 01](../01-document-model/basics.en.md). The sections create the collections `plain`, `snappy` and `zstd` and the scenario `t_none`, `t_snappy` and `t_zstd`; to run the examples again the collections are reset with `db.<name>.drop()`. The cache size in the section “The cache” depends on the RAM of the machine.

```javascript
use shop
```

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

## A scenario: compression on realistic text and the price of an index

The same three compression algorithms but the documents hold a “text-like” set of words produced by a deterministic function and not one repeated string. Then an index on the text is added to a compressed collection and the sizes of data, disk and index are compared.

```javascript
const words = ["alpha", "bravo", "charlie", "delta", "echo", "foxtrot", "golf", "hotel", "india", "juliet", "kilo", "lima", "mike", "november", "oscar", "papa"]

const text = n => { let x = n * 2654435761 % 4294967296, out = []; for (let i = 0; i < 40; i++) { x = (x * 1103515245 + 12345) % 2147483648; out.push(words[x % 16]); } return out.join(" "); }

for (const [name, compressor] of [["t_none", "none"], ["t_snappy", "snappy"], ["t_zstd", "zstd"]]) {
  db.createCollection(name, { storageEngine: { wiredTiger: { configString: "block_compressor=" + compressor } } });
  db[name].insertMany(Array.from({ length: 20000 }, (_, i) => ({ _id: i, note: text(i) })));
}
db.adminCommand({ fsync: 1 });
for (const name of ["t_none", "t_snappy", "t_zstd"]) {
  const s = db[name].stats();
  print(name.padEnd(7), "data KB", Math.round(s.size / 1024), "| disk KB", Math.round(s.storageSize / 1024));
}

db.t_snappy.createIndex({ note: 1 })

const st = db.t_snappy.stats(); print("data KB", Math.round(st.size / 1024), "| disk KB", Math.round(st.storageSize / 1024), "| indexes KB", Math.round(st.totalIndexSize / 1024))

db.serverStatus().storageEngine.name

db.serverStatus().wiredTiger.cache["bytes currently in the cache"] <= db.serverStatus().wiredTiger.cache["maximum bytes configured"]
```

```text
const words = ["alpha", "bravo", "charlie", "delta", "echo", "foxtrot", "golf", "hotel", "india", "juliet", "kilo", "lima", "mike", "november", "oscar", "papa"]
const text = n => { let x = n * 2654435761 % 4294967296, out = []; for (let i = 0; i < 40; i++) { x = (x * 1103515245 + 12345) % 2147483648; out.push(words[x % 16]); } return out.join(" "); }
for (const [name, compressor] of [["t_none", "none"], ["t_snappy", "snappy"], ["t_zstd", "zstd"]]) {
  db.createCollection(name, { storageEngine: { wiredTiger: { configString: "block_compressor=" + compressor } } });
  db[name].insertMany(Array.from({ length: 20000 }, (_, i) => ({ _id: i, note: text(i) })));
}
db.adminCommand({ fsync: 1 });
for (const name of ["t_none", "t_snappy", "t_zstd"]) {
  const s = db[name].stats();
  print(name.padEnd(7), "data KB", Math.round(s.size / 1024), "| disk KB", Math.round(s.storageSize / 1024));
}
t_none  data KB 5159 | disk KB 5624
t_snappy data KB 5159 | disk KB 592
t_zstd  data KB 5159 | disk KB 280
db.t_snappy.createIndex({ note: 1 })
note_1
const st = db.t_snappy.stats(); print("data KB", Math.round(st.size / 1024), "| disk KB", Math.round(st.storageSize / 1024), "| indexes KB", Math.round(st.totalIndexSize / 1024))
data KB 5159 | disk KB 592 | indexes KB 1004
db.serverStatus().storageEngine.name
wiredTiger
db.serverStatus().wiredTiger.cache["bytes currently in the cache"] <= db.serverStatus().wiredTiger.cache["maximum bytes configured"]
true
```

### Walkthrough

- The data volume (`data KB`) is the same for all three collections: it is the size of the documents in BSON. On disk they differ: without compression the collection takes more than the data (service structures), `snappy` compresses about 9 times and `zstd` about 18 times. Such compression is given by a set of 16 words; a real text compresses more modestly.
- The index on the field `note` takes about 1 MB: more than the compressed collection itself (592 KB). An index stores field values in sorted form and data compression affects it less. So indexes must be counted when estimating space and memory.
- The storage engine is WiredTiger and its cache does not exceed the configured limit (`true`). The size of the limit depends on the RAM of the machine.

## When to use what

| Situation | Suits | Does not suit, better |
|---|---|---|
| disk is more expensive than CPU, the data is textual | `zstd` compression | no compression |
| speed matters with moderate compression | `snappy` (default) | `zstd` if the CPU is loaded |
| data is already compressed (images, archives) | no compression or `snappy` | `zstd`: it wastes CPU |
| the working set does not fit in the cache | add memory | raising the cache to all memory: the OS needs it too |
| many indexes | count the space and memory for indexes | an index on every field |
| data must survive a power failure | the journal is on (default) | switching the journal off for speed |
| choosing `writeConcern` | `j: true` for strict durability requirements ([module 08](../08-transactions-and-consistency/basics.en.md)) | `w: 1` without the journal for important data |

Comparison with analogues: In [PostgreSQL](../../../postgresql/overview.en.md) the buffer cache `shared_buffers`, the WAL and checkpoints play similar roles; the difference is that PostgreSQL does not compress main table data by default while WiredTiger does. The structure of pages and trees inside storage engines is covered in the [database internals](../../../databases-internals/overview.en.md) track. In columnar databases ([ClickHouse](../../../clickhouse/overview.en.md)) compression works by columns and is usually more effective.

## Try it yourself

1. Why is `data KB` the same for the three collections while `disk KB` differs?
2. Why does the engine need a journal if there are checkpoints?
3. Why must the index size be counted separately from the collection size?

<details>
<summary>Answers</summary>

1. `data KB` is the size of the documents in BSON and does not depend on packing; `disk KB` depends on the compression algorithm (scenario).
2. A checkpoint is made periodically while the journal records the changes between them and allows a write to be restored after a failure (section “The model”).
3. An index is stored separately and compresses worse: in the scenario the index on the text took more than the compressed collection.

</details>

## Summary

- The default storage engine is WiredTiger: page compression, a cache, a journal and checkpoints.
- Compression saves disk: `snappy` by default and `zstd` compresses harder at the price of CPU.
- The data size and the space taken on disk are different values.
- The default cache takes about half of the memory minus a gigabyte; the rest is needed by the OS.
- Indexes take space and memory and compression works on them more weakly.

**Next:** data lies on disk and in the cache but who has the right to access it? Security and operation are in [module 14](../14-security-and-operations/basics.en.md).

## Related materials

- [Advanced](advanced.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: WiredTiger storage engine](https://www.mongodb.com/docs/manual/core/wiredtiger/)
- [MongoDB Manual: Journaling](https://www.mongodb.com/docs/manual/core/journaling/)
- [MongoDB Manual: compact](https://www.mongodb.com/docs/manual/reference/command/compact/)
