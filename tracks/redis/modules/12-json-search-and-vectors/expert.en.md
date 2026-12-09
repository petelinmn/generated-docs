---
title: "JSON, search and vectors: expert"
lang: en
track: redis
kind: module
doc: expert
slug: 12-json-search-and-vectors
part: 3
tags: [redis, json, search, vector-search, vector-set, time-series, hnsw, interview]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-09
---

# JSON, search and vectors: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [basic](basics.en.md) and [advanced](advanced.en.md) theory · **Time:** ~4 h

All examples were run on Redis 8.12.2 and redis-py 8.2.0. The command list was obtained from `COMMAND LIST FILTERBY MODULE` on this server.

## Reference

### JSON

| Command | What it does |
|---|---|
| `JSON.SET key path value [NX\|XX]` | writes a value; a new key only at the root |
| `JSON.GET key [INDENT s] [NEWLINE s] [SPACE s] [path ...]` | reads by one or several paths |
| `JSON.MGET key [key ...] path` | one path from many keys; a missing key gives `nil` |
| `JSON.MSET key path value [key path value ...]` | atomic write of several keys |
| `JSON.MERGE key path value` | merge (RFC 7396): `null` deletes a field |
| `JSON.DEL` / `JSON.FORGET` | deletes a path (synonyms) |
| `JSON.TYPE`, `JSON.RESP`, `JSON.DEBUG MEMORY` | value type, RESP representation, memory use |
| `JSON.NUMINCRBY`, `JSON.NUMMULTBY`, `JSON.NUMPOWBY` | arithmetic on a number |
| `JSON.STRAPPEND`, `JSON.STRLEN` | strings |
| `JSON.ARRAPPEND`, `ARRINDEX`, `ARRINSERT`, `ARRLEN`, `ARRPOP`, `ARRTRIM` | arrays |
| `JSON.OBJKEYS`, `JSON.OBJLEN` | objects |
| `JSON.TOGGLE`, `JSON.CLEAR` | invert a boolean; empty a container or zero a number |

### Search (`FT.*`)

| Group | Commands |
|---|---|
| Index | `FT.CREATE`, `FT.ALTER`, `FT.DROPINDEX`, `FT._LIST`, `FT.INFO`, `FT.TAGVALS` |
| Queries | `FT.SEARCH`, `FT.AGGREGATE`, `FT.HYBRID`, `FT.EXPLAIN`, `FT.EXPLAINCLI`, `FT.PROFILE` |
| Cursors | `FT.CURSOR READ\|DEL\|GC` (together with `FT.AGGREGATE … WITHCURSOR`) |
| Aliases | `FT.ALIASADD`, `FT.ALIASUPDATE`, `FT.ALIASDEL`, `FT.ALIASLIST` |
| Text | `FT.SYNUPDATE`, `FT.SYNDUMP`, `FT.DICTADD`, `FT.DICTDEL`, `FT.DICTDUMP`, `FT.SPELLCHECK` |
| Suggestions | `FT.SUGADD`, `FT.SUGGET`, `FT.SUGDEL`, `FT.SUGLEN` |
| Configuration | `FT.CONFIG GET\|SET\|HELP` |
| Deprecated | `FT.ADD`, `FT.DEL`, `FT.GET`, `FT.MGET`, `FT.SAFEADD`, `FT.DROP` |

> ⚠️ Verify: the commands `FT.HYBRID` and `FT.PROFILE` are present but are described here by name only; only `FT.PROFILE` was run (it returns the query result and a per-shard profile with parsing and iterator times).

Schema field types: `TEXT`, `TAG`, `NUMERIC`, `GEO`, `VECTOR` (`HNSW` or `FLAT`); `VECTOR` has the mandatory `TYPE`, `DIM`, `DISTANCE_METRIC`.

> ⚠️ Verify: the full list of field types and their options (`GEOSHAPE`, `INDEXEMPTY`, `PHONETIC` and others) was checked only against the documentation and not run.

### Vector sets

| Command | What it does |
|---|---|
| `VADD key [REDUCE n] VALUES dim v… \| FP32 blob  element [Q8\|NOQUANT\|BIN] [SETATTR json] …` | adds or updates an element |
| `VSIM key VALUES dim v… \| ELE name [WITHSCORES] [COUNT n] [EF n] [FILTER expr] …` | nearest-neighbor search |
| `VCARD`, `VDIM`, `VEMB`, `VISMEMBER`, `VRANDMEMBER`, `VRANGE`, `VLINKS`, `VINFO` | information about the set |
| `VREM`, `VSETATTR`, `VGETATTR` | removal, attributes |

> ⚠️ Verify: the exact syntax of `VADD` (the `FP32`, `NOQUANT`, `BIN` variants) and `VSIM` (`FILTER-EF`, `TRUTH`, `NOTHREAD`) was checked against the documentation; the forms with `VALUES`, `ELE`, `REDUCE`, `Q8`, `SETATTR`, `WITHSCORES`, `COUNT`, `EF`, `FILTER` were run.

### Time series

`TS.CREATE`, `TS.ALTER`, `TS.ADD`, `TS.MADD`, `TS.INCRBY`, `TS.DECRBY`, `TS.DEL`, `TS.GET`, `TS.MGET`, `TS.RANGE`, `TS.REVRANGE`, `TS.MRANGE`, `TS.MREVRANGE`, `TS.CREATERULE`, `TS.DELETERULE`, `TS.QUERYINDEX`, `TS.QUERYLABELS`, `TS.INFO`; 8.12.2 also has `TS.NRANGE`, `TS.NREVRANGE` and `TS.READ`.

> ⚠️ Verify: the purpose of `TS.NRANGE`, `TS.NREVRANGE`, `TS.READ`, `TS.QUERYLABELS` was not checked.

`TS.CREATE` parameters: `RETENTION`, `ENCODING` (compressed by default), `CHUNK_SIZE` (4096 by default), `DUPLICATE_POLICY` (`BLOCK` by default in 8.12.2, `FIRST`, `LAST`, `MIN`, `MAX`, `SUM`), `LABELS`.

> ⚠️ Verify: the allowed values of `ENCODING` and the full list of `DUPLICATE_POLICY` policies were checked against the documentation. `BLOCK` (the default in `TS.INFO`) and `SUM` are confirmed.

Aggregators in `TS.RANGE`: `avg`, `max`, `count` are confirmed. The others (`min`, `sum`, `first`, `last`, `range`, `std.p` and so on) are listed in the documentation.

## Internals

### Key types

```text
> TYPE user:1
ReJSON-RL
> TYPE vs
vectorset
> TYPE t:temp
TSDB-TYPE
```

These are separate data types. `EXPIRE`, `TTL`, `RENAME`, `DEL` work as usual (`EXPIRE j 100` then `TTL j` returned `100`, and `RENAME` kept the document). An `FT.*` index has no key type: it lives separately and follows keys by prefix.

### JSON: numbers and types

A number has two types in `JSON.TYPE`: integer and fractional.

```text
> JSON.SET j $ '{"a":2,"s":"x"}'
> JSON.TYPE j $.a
1) "integer"
> JSON.SET j $.a 1.5
> JSON.TYPE j $.a
1) "number"
> JSON.SET j $.big 12345678901234567890
> JSON.GET j $.big
"[12345678901234567890]"
```

The large integer was kept without loss of precision. `JSON.DEBUG MEMORY user:1` shows the document size in bytes (176 for the example from the [basics](basics.en.md)).

### An index is a separate structure next to the data

An `FT.*` index is built over keys: the key stores data, the index stores additional structures. It follows that:

- `FT.DROPINDEX idx` removes the index while keys stay; `DD` removes them too.
- A key that did not fit the field type stays in the database but not in the index (`hash_indexing_failures`).
- `FT.ALIASADD al idx` creates an alias: queries to `al` work as to `idx`. This lets you replace an index without changing client code (`FT.ALIASUPDATE`).
- `FT.SYNUPDATE idx g1 coffee espresso` declares synonyms: the query `espresso` found a document with the word `coffee`.
- `FT.SPELLCHECK idx cofee` suggests the correction `coffee` with a score of `0.5`.

### A vector set is an HNSW graph

`VINFO` shows the structure's parameters:

```text
> VINFO vs
quant-type: int8 · hnsw-m: 16 · vector-dim: 3 · projection-input-dim: 0 · size: 3 · max-level: 0 · attributes-count: 0 · vset-uid: 0 · hnsw-max-node-uid: 4
```

`VLINKS vs cat` returned the neighbors of the element in the graph (`kitten`, `car`). `hnsw-max-node-uid` did not decrease after `VREM`: after one of four elements was removed `size` is 3 while `hnsw-max-node-uid` is 4. `VADD` of an existing element updates it and returns `0`; a new one returns `1`.

### Time series: chunks

```text
> TS.INFO t:temp
totalSamples: 5 · memoryUsage: 6232 · firstTimestamp: 1000 · lastTimestamp: 61000 · retentionTime: 0 · chunkCount: 1 · chunkSize: 4096 · chunkType: compressed · duplicatePolicy: block · labels: {room: kitchen, kind: temp}
```

A series is stored in chunks of 4096 bytes with compression. Even five points occupy a whole allocated chunk (`memoryUsage: 6232`), so many small series are expensive in memory.

## Gotchas

### 1. `$` returns an array, a path without `$` returns a value

```text
> JSON.GET user:1 $.name
"[\"Ann\"]"
> JSON.GET user:1 name
"\"Ann\""
```

### 2. `NX`/`XX` in `JSON.SET` silently return `nil`

A conditional write that did not happen gives no error, and it is easy not to notice:

```text
> JSON.SET user:1 $.age 99 NX
(nil)
```

### 3. A new key is created only by writing to the root

```text
> JSON.SET user:2 $.a 1
(error) ERR new objects must be created at the root
```

### 4. Operations on the wrong type return `nil`, not an error

`JSON.NUMINCRBY j $.s 1` on a string value returned `[null]`, `JSON.ARRAPPEND user:1 $.name '"c"'` on a string returned `[nil]`. There is no error: the result is an array with `nil` for each matching path. In multi-path queries this is convenient, in single ones it is easy to miss.

### 5. Invalid JSON is rejected

```text
> JSON.SET user:1 $.bad '{x'
(error) ERR key must be a string at line 1 column 2
```

### 6. `JSON.MERGE` with `null` deletes a field

After `JSON.MERGE user:1 $ '{"addr":{"city":null,"country":"FR"}}'` the address lost `city`, gained `country`, and `street` stayed: `[{"street":"x","country":"FR"}]`. This is the RFC 7396 merge rule, not writing `null`.

### 7. `JSON.TOGGLE` on a missing path

```text
> JSON.TOGGLE user:1 $.nope
(empty array)
```

### 8. Search: 10 results by default

`FT.SEARCH` returned 15 matches but only 10 documents. Without `LIMIT` you can silently lose data.

### 9. A hyphen in a tag must be escaped

`@tag:{e-mail}` is a syntax error, `@tag:{e\-mail}` is the correct query.

### 10. Tags are case-insensitive

`@city:{paris}` and `@city:{PARIS}` both found the document with the value `Paris`. `FT.TAGVALS` returns values in lowercase.

### 11. Stop words and word stems

The query `the` finds nothing (a stop word), `worlds` finds `world` (a stem). For the word `hel` without an asterisk there are no results; you need `hel*`.

### 12. KNN in a hybrid query does not return by distance

In the query `(@title:car|@title:cat)=>[KNN 2 @emb $q AS dist]` with the vector `(0, 1, 0)` `cat` with distance 1 came first, and `car` with distance 0 second. Add `SORTBY dist`.

### 13. Bad data does not break the write but falls out of the index

`HSET p:1 age x` for a numeric field succeeded, and in `FT.INFO` the `hash_indexing_failures` counter grew to 1.

### 14. A duplicate timestamp in a time series

```text
> TS.ADD t:temp 2000 99
(error) TSDB: Error at upsert, update is not supported when DUPLICATE_POLICY is set to BLOCK mode, or either current or new value is NaN and DUPLICATE_POLICY is MAX/MIN/SUM
```

For repeated writes to be added up, set `DUPLICATE_POLICY SUM` at creation.

### 15. `ALIGN start` requires an explicit start

```text
> TS.RANGE t:temp - + ALIGN start AGGREGATION count 2000 EMPTY
(error) TSDB: start alignment can only be used with explicit start timestamp
```

With an explicit start (`TS.RANGE t 1000 + ALIGN start AGGREGATION count 30000 EMPTY`) it worked: empty windows are returned with zero (`[[1000, 2.0], [31000, 0.0], [61000, 1.0]]`).

### 16. A downsampled series contains only closed windows

The point 2100 in the source did not appear in `t:down` because the window `[2000, 3000)` is not closed yet.

### 17. A rule applies only to new points

If you create `TS.CREATERULE` **after** data has already been written to the source, the destination stays empty: in the test the source had points up to 90000 ms, the rule was created later, points 120000 and 150000 were added, and `TS.RANGE` on the destination returned `[]`. Create the rule before writing data (with the rule created first the destination received `[(0, 15.0), (60000, 40.0)]`).

## Trade-offs and alternatives

| Task | Redis | Alternative | When to choose |
|---|---|---|---|
| Documents | JSON | hashes + strings, MongoDB, PostgreSQL `jsonb` | JSON if the data is already in Redis and fast partial updates are needed |
| Full-text search | `FT.*` | [OpenSearch](../../../opensearch/overview.en.md) | `FT.*` for hundreds of thousands of documents in memory; OpenSearch for large corpora and complex text analysis |
| Nearest neighbors | `FT.*` with `VECTOR` or a vector set | specialized vector databases, `pgvector` | a vector set for simple embeddings, `FT.*` for hybrid queries |
| Metrics | time series | [ClickHouse](../../../clickhouse/overview.en.md), Prometheus | time series for hot data in memory |
| Analytics with joins | — | [PostgreSQL](../../../postgresql/overview.en.md) | Redis does not replace the relational model |

All of these structures live in memory: indexes and vectors increase its use (see [module 13](../13-performance-and-memory/overview.en.md)).

## Interview questions

<details>
<summary>1. Why does `JSON.GET key $.name` return `["Ann"]` rather than `"Ann"`?</summary>

Expressions with `$` are JSONPath, which may match several places (for example `$..name`), so the answer is always an array. A path without `$` (the old syntax) returns a single value.
</details>

<details>
<summary>2. How does JSON differ from a string with serialized JSON?</summary>

A string has to be read and written whole, while the JSON type lets you read and change parts of a document with atomic commands (`JSON.NUMINCRBY`, `JSON.ARRAPPEND`) without sending the whole document.
</details>

<details>
<summary>3. What does `JSON.MERGE` do with `null`?</summary>

It deletes the corresponding field (the RFC 7396 rule). Other fields are kept, new ones are added.
</details>

<details>
<summary>4. What happens to documents on `FT.DROPINDEX`?</summary>

Nothing: only the index is deleted. Documents are deleted if you add `DD`.
</details>

<details>
<summary>5. Which prefix determines which keys get into the index, and what about old keys?</summary>

`PREFIX` in `FT.CREATE`. Existing keys with that prefix are indexed when the index is created; new, changed and deleted keys are tracked automatically.
</details>

<details>
<summary>6. Why did the search return 10 documents while `total` shows 15?</summary>

`LIMIT` returns the first 10 by default. The total number of matches comes separately; to get the rest, set `LIMIT offset num` (or `LIMIT 0 0` to get only the counter).
</details>

<details>
<summary>7. What is the difference between `TEXT` and `TAG`?</summary>

`TEXT` is tokenized, normalized, goes through stop words and stemming: for natural language. `TAG` is compared as a whole value (case-insensitively), for categories, statuses, identifiers; special characters are escaped.
</details>

<details>
<summary>8. What does the notation `*=>[KNN 2 @emb $q AS dist]` mean?</summary>

Take the documents matching the condition left of `=>` (`*` is all) and from them the 2 nearest by the field `emb` to the vector from the parameter `q`; save the distance as `dist`. It requires `DIALECT 2` and `PARAMS`.
</details>

<details>
<summary>9. How does HNSW differ from FLAT?</summary>

`FLAT` is an exact scan of all vectors; `HNSW` is approximate graph search, faster on large sets but it may miss the true nearest neighbor.
</details>

<details>
<summary>10. How does a vector set differ from an `FT.*` index with a `VECTOR` field?</summary>

A vector set is a separate key type with elements and vectors, with its own commands (`VADD`, `VSIM`), JSON attributes and `FILTER` expressions. An `FT.*` index is built over documents and lets you combine vectors with text, tags and numbers in one query.
</details>

<details>
<summary>11. How do you read the score of `VSIM … WITHSCORES`?</summary>

It is a normalized cosine similarity in the range from 0 to 1: `(cos + 1) / 2`. For the vectors `(1, 0.05, 0)` and `(1, 0, 0)` the cosine is ≈ 0.99875 and the score is `0.9993762…`. By default vectors are also quantized to 8 bits (`quant-type: int8`): this saves memory at the cost of a small error.
</details>

<details>
<summary>12. How do you compute the average over one-minute windows in time series?</summary>

`TS.RANGE key - + AGGREGATION avg 60000`. Windows are aligned to multiples of the window size. For a permanent summary use `TS.CREATERULE source destination AGGREGATION avg 60000`.
</details>

<details>
<summary>13. Why did `TS.ADD` return an error on a repeated write to the same timestamp?</summary>

The default duplicate policy is `BLOCK`. For summing, replacing or choosing min/max set `DUPLICATE_POLICY` (`SUM`, `LAST`, `MAX` and so on) or specify it in the command itself.
</details>

<details>
<summary>14. Which series does `TS.MRANGE … FILTER` select?</summary>

Those whose labels satisfy the condition (`kind=temp`). Labels are set at creation (`LABELS`). Parameters like `COUNT` and `WITHLABELS` go before `FILTER`.
</details>

## Cheat sheet

```text
JSON.SET k $ '{...}' · JSON.GET k $.a.b · JSON.NUMINCRBY k $.n 1 · JSON.ARRAPPEND k $.arr '"x"'
FT.CREATE idx ON HASH|JSON PREFIX 1 p: SCHEMA f TEXT|TAG|NUMERIC [SORTABLE] · FT.SEARCH idx "@f:{v} @n:[1 5]" LIMIT 0 20
FT.AGGREGATE idx * GROUPBY 1 @f REDUCE COUNT 0 AS n · FT.DROPINDEX idx [DD] · FT.INFO idx
FT.SEARCH idx "*=>[KNN 5 @emb $q AS d]" PARAMS 2 q <blob> SORTBY d DIALECT 2
VADD vs VALUES 3 x y z name · VSIM vs ELE name COUNT 5 WITHSCORES
TS.CREATE t LABELS k v · TS.ADD t * 1.5 · TS.RANGE t - + AGGREGATION avg 60000 · TS.CREATERULE src dst AGGREGATION avg 60000
```

## Related materials

- Back: [advanced theory](advanced.en.md); self-check: [quiz](quiz.en.md), [exercises](exercises.en.md).
- [11 · Probabilistic and special types](../11-probabilistic-and-special-types/overview.en.md); [13 · Performance and memory](../13-performance-and-memory/overview.en.md).
- [OpenSearch](../../../opensearch/overview.en.md), [ClickHouse](../../../clickhouse/overview.en.md), [PostgreSQL](../../../postgresql/overview.en.md).

## Sources

- [JSON commands](https://redis.io/docs/latest/commands/?group=json), [JSON path](https://redis.io/docs/latest/develop/data-types/json/path/)
- [Search commands](https://redis.io/docs/latest/commands/?group=search), [`FT.CREATE`](https://redis.io/docs/latest/commands/ft.create/), [`FT.SEARCH`](https://redis.io/docs/latest/commands/ft.search/), [`FT.AGGREGATE`](https://redis.io/docs/latest/commands/ft.aggregate/)
- [Vector sets](https://redis.io/docs/latest/develop/data-types/vector-sets/), [`VADD`](https://redis.io/docs/latest/commands/vadd/), [`VSIM`](https://redis.io/docs/latest/commands/vsim/)
- [Time series](https://redis.io/docs/latest/develop/data-types/timeseries/), [`TS.CREATE`](https://redis.io/docs/latest/commands/ts.create/)
