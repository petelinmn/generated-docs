---
title: "The storage engine: advanced theory"
lang: en
track: mongodb
kind: module
doc: advanced
slug: 13-storage-engine
part: 3
tags: [mongodb, wiredtiger, compression, cache, journal]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# The storage engine: advanced theory

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Indexes

```javascript
db.plain.createIndex({ city: 1 });
const s = db.plain.stats();
print("indexes:", Object.keys(s.indexSizes).join(", "));
print("index smaller than data:", s.totalIndexSize < s.size)
```

```text
indexes: _id_, city_1
index smaller than data: true
```

Indexes are stored separately and use prefix compression.

## Deleting does not free space at once

```javascript
const info = () => {
  for (let i = 0; i < 2; i++) { db.adminCommand({ fsync: 1 }); sleep(1000); }   // wait for checkpoints
  const s = db.plain.stats();
  return "file KB " + s.storageSize / 1024 + " | reusable KB " + s.wiredTiger["block-manager"]["file bytes available for reuse"] / 1024;
};
print("before:      ", info());
db.plain.deleteMany({ _id: { $gte: 5000 } });
print("after delete:", info());
```

```text
before:       file KB 5192 | reusable KB 0
after delete: file KB 10488 | reusable KB 5188
```

The file did not shrink (in this run it even grew: the checkpoint wrote new page versions next to the old ones), but a large part inside it is marked free and will be taken by new data. The `compact` command can return space to the OS; on the small file of this example it freed nothing.

## What happens on a write

1. The change in the cache (a page becomes "dirty").
2. A record in the journal (flushed to disk periodically, at once with `j: true`).
3. Every 60 seconds a checkpoint writes a consistent state into the data files.

## Related materials

- [Basics](basics.en.md)
- [Expert](expert.en.md)

## Sources

- [MongoDB Manual: WiredTiger storage engine](https://www.mongodb.com/docs/manual/core/wiredtiger/)
- [MongoDB Manual: Journaling](https://www.mongodb.com/docs/manual/core/journaling/)
- [MongoDB Manual: compact](https://www.mongodb.com/docs/manual/reference/command/compact/)
