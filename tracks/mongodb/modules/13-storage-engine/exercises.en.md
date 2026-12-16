---
title: "Exercises: the storage engine"
lang: en
track: mongodb
kind: module
doc: exercises
slug: 13-storage-engine
part: 3
tags: [mongodb, wiredtiger, compression, cache, journal]
status: draft
updated: 2026-12-16
---

# Exercises: the storage engine

🌐 [Русский](exercises.ru.md) · **English**

Code solutions are under spoilers; run them yourself.

## 1. A comparison

Compare the size of a collection with `zstd` and `zlib`.

<details><summary>Hint</summary>

`block_compressor`.

</details>

<details><summary>Solution</summary>

```javascript
db.createCollection("zlib", { storageEngine: { wiredTiger: { configString: "block_compressor=zlib" } } })
```

</details>

## 2. The cache

Set a 1 GB cache in a container.

<details><summary>Hint</summary>

A mongod flag.

</details>

<details><summary>Solution</summary>

```bash
docker run -d mongo:8 --wiredTigerCacheSizeGB 1
```

</details>

## 3. Monitoring

Which metrics to watch when latency grows?

<details><summary>Hint</summary>

The cache.

</details>

<details><summary>Solution</summary>

"bytes currently in the cache", "tracked dirty bytes", eviction by application threads, queues in `serverStatus().globalLock`.

</details>
