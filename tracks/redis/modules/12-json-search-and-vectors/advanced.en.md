---
title: "JSON, search and vectors: advanced"
lang: en
track: redis
kind: module
doc: advanced
slug: 12-json-search-and-vectors
part: 3
tags: [redis, json, search, aggregation, vector-search, knn, hnsw, vector-set, time-series]
versions: "Redis 8.12.2; redis-py 8.2.0"
status: draft
updated: 2026-12-28
---

# JSON, search and vectors: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Practicum:** the module's commands step by step, from an empty terminal to cleaning up, are in the [practicum](practice.en.md).

**Prerequisites:** [basic theory](basics.en.md) · **Time:** ~4 h

All outputs were obtained on Redis 8.12.2 and redis-py 8.2.0.

## An index over JSON

An index can also be built over JSON documents: fields are described by paths, and `AS` sets the name used in queries:

```text
> JSON.SET j:1 $ '{"name":"Ann","age":30,"tags":["a","b"]}'
> JSON.SET j:2 $ '{"name":"Bob","age":20,"tags":["b"]}'
> FT.CREATE jidx ON JSON PREFIX 1 j: SCHEMA $.name AS name TEXT $.age AS age NUMERIC $.tags[*] AS tags TAG
OK
> FT.SEARCH jidx "@tags:{b}" RETURN 1 name
```

The query by tag `b` found both documents: the path `$.tags[*]` indexes each array element as a separate tag. A query without `RETURN` returned the whole document under the field `$`:

```text
> FT.SEARCH jidx "@age:[25 50]"
```

```text
1 [('j:1', {'$': '{"name":"Ann","age":30,"tags":["a","b"]}'})]
```

(the result: one document `j:1`, with the whole JSON in the field `$`). To get individual fields, specify `RETURN`.

## How field types work

- **`TEXT`**: text is split into words, lowercased, stop words (for example `the`) are removed and words are reduced to their stem (stemming). So `worlds` finds `world`, and `the` finds nothing:

```text
> FT.SEARCH i worlds NOCONTENT     → 15 documents with "hello world"
> FT.SEARCH i the NOCONTENT        → 0
```

- A prefix is searched with an asterisk: `@t:wor*`. A word without an asterisk (`hel`) is not a prefix, it finds nothing. Fuzzy search is set with percent signs: `%helo%` finds `hello` (one edit).
- **`TAG`**: values are compared whole, without splitting into words. Special characters (hyphen, dot) in tags must be escaped with a backslash:

```text
> FT.SEARCH i "@tag:{e-mail}" NOCONTENT
(error) SEARCH_SYNTAX Syntax error at offset 12 near mail
> FT.SEARCH i "@tag:{e\-mail}" NOCONTENT
1) (integer) 1
2) "d:0"
```

- **`NUMERIC`**: ranges `[10 20]`, `(` excludes a bound: `@age:[(20 40]` is greater than 20 and not greater than 40; infinities are `-inf`, `+inf`.
- **`SORTABLE`** on a field stores the value for fast sorting; without it `SORTBY` on the field is unavailable.

## Query behavior

By default `FT.SEARCH` returns **10** results, even if there are more matches:

```text
> FT.SEARCH i hello NOCONTENT
(15 matches, 10 identifiers returned)
> FT.SEARCH i hello LIMIT 0 100 NOCONTENT
(15 matches, 15 returned)
```

The number in the first element of the reply is the total count of matches, not the list length. `LIMIT 0 0` returns only the counter. The maximum result size is set by the `MAXSEARCHRESULTS` parameter (`FT.CONFIG GET MAXSEARCHRESULTS` returned `1000000` in 8.12.2).

The version of the query syntax is called a **dialect**; `DEFAULT_DIALECT` in this version is `1`. Vector search and many newer features require `DIALECT 2` (see below).

> ⚠️ Verify: which dialect the documentation recommends for general queries in 8.12 and how it differs from the first.

## Aggregations

`FT.AGGREGATE` processes the result as a pipeline: groupings, reducers, sorting:

```python
from redis.commands.search import aggregation as agg, reducers
req = (agg.AggregateRequest("*")
       .group_by("@city", reducers.count().alias("n"), reducers.avg("@age").alias("avg"))
       .sort_by("@n"))
print(r.ft("idx").aggregate(req).rows)
```

```text
[['city', 'Berlin', 'n', '1', 'avg', '20'], ['city', 'Paris', 'n', '2', 'avg', '35']]
```

Fields for grouping and reducers must be in the index (preferably `SORTABLE` for numeric ones). The equivalent in `redis-cli`: `FT.AGGREGATE idx * GROUPBY 1 @city REDUCE COUNT 0 AS n REDUCE AVG 1 @age AS avg`.

## Index lifecycle

- The index follows keys with the prefix: adding, changing and deleting a key updates it (after `DEL d:0` a search for that document returned 0 results).
- An invalid value does not break the write: the hash `p:1` with `age = "x"` for a numeric field is written but does not get into the index; the `hash_indexing_failures` counter in `FT.INFO` shows such cases (in the test: `num_docs: 1`, `hash_indexing_failures: 1`).
- `FT.ALTER idx SCHEMA ADD field type` adds a field to the schema.
- `FT.DROPINDEX idx` removes only the index, documents remain; with `DD` the documents are deleted too (after `FT.DROPINDEX i DD` the key `d:1` was gone).
- `FT.INFO idx` shows the definition, the number of documents and the indexing state; `FT.EXPLAIN` shows how a query is parsed:

```text
> FT.EXPLAIN idx "@city:{Paris} coffee"
INTERSECT {
  TAG:@city {
    paris
  }
  UNION {
    coffee
    +coffe(expanded)
    coffe(expanded)
  }
}
```

`+coffe(expanded)` is the expansion of the word to its stem. `FT.TAGVALS idx city` returns the tag values (`berlin`, `paris`, lowercased).

## Vector search in an index

An embedding is stored in a hash field as a binary string of `float32` numbers, and the index has a `VECTOR` field. The algorithm is `HNSW` (approximate, fast on large data) or `FLAT` (exact scan); `TYPE`, `DIM` and `DISTANCE_METRIC` (`COSINE`, `L2`, `IP`) are mandatory:

```python
import struct
rb = redis.Redis()   # byte replies: embeddings are binary
def vec(*x): return struct.pack(f"{len(x)}f", *x)

rb.execute_command("FT.CREATE", "vi", "ON", "HASH", "PREFIX", 1, "v:", "SCHEMA",
    "emb", "VECTOR", "HNSW", 6, "TYPE", "FLOAT32", "DIM", 3, "DISTANCE_METRIC", "COSINE",
    "title", "TEXT")
for i, (t, v) in enumerate([("cat", (1, 0, 0)), ("kitten", (0.9, 0.1, 0)),
                            ("car", (0, 1, 0)), ("truck", (0, 0.9, 0.1))]):
    rb.hset(f"v:{i}", mapping={"title": t, "emb": vec(*v)})

res = rb.execute_command("FT.SEARCH", "vi", "*=>[KNN 2 @emb $q AS dist]",
    "PARAMS", 2, "q", vec(1, 0.05, 0), "SORTBY", "dist", "RETURN", 2, "title", "dist", "DIALECT", 2)
```

The query `*=>[KNN 2 @emb $q AS dist]` reads as: take all documents (`*`) and from them the 2 nearest to the vector `$q` by the field `emb`, and put the distance into `dist`. The result (identifiers, titles and distances):

```text
v:0 cat    dist = 0.00124764442444
v:1 kitten dist = 0.00184160470963
```

For the cosine metric a distance of `0` means the same direction, and the larger it is the farther apart. The query `(1, 0.05, 0)` is closest to `cat`, then `kitten`.

A **hybrid query** combines a filter and KNN: the condition goes before `=>`.

```text
(@title:car|@title:cat)=>[KNN 2 @emb $q AS dist]     q = (0, 1, 0)
```

Here `cat` (dist 1) and `car` (dist 0) came back, in exactly that order: the default order is not by distance. Without `SORTBY dist` the nearest neighbor does not necessarily come first.

> **Important.** The dimension `DIM` and the type (`FLOAT32`) are set when the index is created, and the bytes of a vector must match them exactly.

## Vector sets

A **vector set** is a separate key type for vectors without `FT.*`: each element (a name) is mapped to a vector. `VADD` adds, `VSIM` looks for similar ones, and the similarity score is the normalized cosine `(cos + 1) / 2` in the range from 0 to 1:

```text
> VADD vs VALUES 3 1 0 0 cat
(integer) 1
> VADD vs VALUES 3 0.9 0.1 0 kitten
> VADD vs VALUES 3 0 1 0 car
> VADD vs VALUES 3 0 0.9 0.1 truck
> VCARD vs
(integer) 4
> VDIM vs
(integer) 3
> VSIM vs VALUES 3 1 0.05 0 WITHSCORES COUNT 2
1) "cat"
2) "0.9993762075901031"
3) "kitten"
4) "0.9989067316055298"
> VSIM vs ELE car WITHSCORES COUNT 2
1) "car"
2) "1"
3) "truck"
4) "0.996941864490509"
```

`VSIM … VALUES` searches by a given vector, `VSIM … ELE name` by the vector of an existing element (the result includes the element itself: `car` with similarity 1). `VEMB vs cat` returns the stored vector, `VREM` removes an element, `TYPE vs` shows `vectorset`.

Attributes in JSON are attached to elements and used for filtering:

```text
> VSETATTR vs cat '{"kind":"animal","legs":4}'
(integer) 1
> VSIM vs ELE cat FILTER '.kind == "animal"' COUNT 3
1) "cat"
```

The other elements without a `kind` attribute did not get into the selection. `VINFO vs` shows the parameters (`quant-type: int8`, `hnsw-m: 16`): by default vectors are **quantized** to 8 bits, so the similarity differs slightly from the exact one while memory is saved. The `Q8` option sets 8-bit quantization explicitly, `REDUCE n` sets a random projection to a smaller dimension (in the test: `VADD vs2 REDUCE 2 VALUES 4 …` gave `vector-dim: 2`, `projection-input-dim: 4`). A vector of the wrong length is rejected: `Vector dimension mismatch - got 4 but set has 3`.

Choosing between the approaches: an `FT.*` index is needed when the vector is one of the document's fields and the query combines text, tags and numbers; a vector set is simpler and more economical if you only need nearest neighbors by name with light attributes.

## Time series

A **time series** is a key with a time series: each entry is a timestamp (ms) and a number. Labels (`LABELS`) let you find series:

```text
> TS.CREATE t:temp RETENTION 0 LABELS room kitchen kind temp
OK
> TS.ADD t:temp 1000 20
(integer) 1000
> TS.ADD t:temp 2000 22
> TS.ADD t:temp 3000 21
> TS.ADD t:temp 4000 25
> TS.ADD t:temp 61000 30
> TS.GET t:temp
1) (integer) 61000
2) "30"
> TS.RANGE t:temp - +
1) 1) (integer) 1000
   2) "20"
...
```

In Python the values come as numbers already: `[[1000, 20.0], [2000, 22.0], [3000, 21.0], [4000, 25.0], [61000, 30.0]]`. Aggregation by windows (buckets) is done in the query itself:

```text
> TS.RANGE t:temp 0 10000 AGGREGATION avg 2000
[[0, 20.0], [2000, 21.5], [4000, 25.0]]
> TS.RANGE t:temp - + AGGREGATION max 60000
[[0, 25.0], [60000, 30.0]]
> TS.REVRANGE t:temp - + COUNT 2
[[61000, 30.0], [4000, 25.0]]
```

Windows are aligned to multiples of the window size: the bucket `[2000, 4000)` contains 22 and 21, the average is 21.5. `FILTER_BY_VALUE 21 26` keeps values from the range, `COUNT` limits the number.

Queries over many series at once go by labels:

```text
> TS.QUERYINDEX room=kitchen
[... names of all series with room=kitchen]
> TS.MGET FILTER room=kitchen
> TS.MRANGE - + COUNT 1 FILTER kind=temp
> TS.MRANGE - + WITHLABELS FILTER kind=temp
```

Parameters such as `COUNT` and `WITHLABELS` go **before** `FILTER`, otherwise there is a parsing error (`TSDB: failed parsing labels`).

`TS.INCRBY`/`TS.DECRBY` change the last value (counters). **Rules** (`TS.CREATERULE`) build a downsampled series automatically:

```text
> TS.CREATE t:src
> TS.CREATE t:down
> TS.CREATERULE t:src t:down AGGREGATION avg 1000
> TS.ADD t:src 100 1
> TS.ADD t:src 200 3
> TS.ADD t:src 1100 10
> TS.ADD t:src 2100 20
> TS.RANGE t:down - +
[[0, 2.0], [1000, 10.0]]
```

Only **closed** buckets get into the downsampled series: the bucket `[2000, 3000)` with the point 2100 is still open, so it is not in `t:down` yet.

`TS.ADD` with `*` takes the server's current time. If you need a repeated write to the same timestamp to be added up or replaced, set the duplicate policy `DUPLICATE_POLICY` (for example, `SUM`):

```text
> TS.CREATE t:c2 DUPLICATE_POLICY SUM
> TS.ADD t:c2 1 5
> TS.ADD t:c2 1 7
> TS.GET t:c2
[1, 12.0]
```

## Best practices

- Index only the fields you need and declare `SORTABLE` only where you sort: an index increases memory use.
- Set `LIMIT` explicitly and remember the default of 10.
- For vectors choose the metric by how the embedding model was trained, and fix `DIM`.
- For a series with a high write rate set `RETENTION` and build downsampled series with rules.
- Keep labels low in cardinality: `FILTER` works by them.

## Common mistakes

- ❌ Assuming `FT.SEARCH` returned all matches → ✅ look at the total counter and `LIMIT`.
- ❌ Not escaping a hyphen in a tag → ✅ `@tag:{e\-mail}`.
- ❌ Searching a prefix without `*` → ✅ `wor*`.
- ❌ Relying on the order of a hybrid KNN query → ✅ add `SORTBY dist`.
- ❌ Writing to a series again at the same timestamp without setting a policy → ✅ by default there will be an error (`DUPLICATE_POLICY BLOCK`).

## Related materials

- Back: [basic theory](basics.en.md). Next: [expert theory](expert.en.md).
- [11 · Probabilistic and special types](../11-probabilistic-and-special-types/overview.en.md); [13 · Performance and memory](../13-performance-and-memory/overview.en.md).
- Analogues: [OpenSearch](../../../opensearch/overview.en.md), [PostgreSQL](../../../postgresql/overview.en.md).

## Sources

- [Redis Search: indexing](https://redis.io/docs/latest/develop/ai/search-and-query/indexing/), [queries](https://redis.io/docs/latest/develop/ai/search-and-query/query/), [aggregations](https://redis.io/docs/latest/develop/ai/search-and-query/query/aggregation/)
- [Vector search](https://redis.io/docs/latest/develop/ai/search-and-query/vectors/), [Vector sets](https://redis.io/docs/latest/develop/data-types/vector-sets/)
- [Time series](https://redis.io/docs/latest/develop/data-types/timeseries/), [`TS.RANGE`](https://redis.io/docs/latest/commands/ts.range/), [`TS.CREATERULE`](https://redis.io/docs/latest/commands/ts.createrule/)
