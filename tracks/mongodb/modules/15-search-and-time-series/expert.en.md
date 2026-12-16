---
title: "Search and time series: expert theory"
lang: en
track: mongodb
kind: module
doc: expert
slug: 15-search-and-time-series
part: 3
tags: [mongodb, time-series, full-text-search, vector-search]
versions: "MongoDB 8.3"
status: draft
updated: 2026-12-16
---

# Search and time series: expert theory

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## Under the hood

## Buckets

Measurements with the same `metaField` and close time are put into one document and compressed by column. Choose a `metaField` with unchanging properties of the source; a changing value in it fragments buckets. Old data is removed by `expireAfterSeconds`.

## Limits of the text index

One text index per collection, one language per document, no typos and no autocomplete. When needed: Atlas Search (on Lucene) or a separate search engine.

## Reference

| Time series parameter | Meaning |
|---|---|
| `timeField` | time of the measurement (required) |
| `metaField` | the source |
| `granularity` | `seconds`, `minutes`, `hours` |
| `bucketMaxSpanSeconds` | a custom bucket size |
| `expireAfterSeconds` | retention |

| Search | Where |
|---|---|
| `$text` | any server |
| `$regex` | any server, no relevance |
| `$search` | Atlas Search |
| `$vectorSearch` | Atlas Vector Search |

## Gotchas

### Gotcha 1. A high cardinality `metaField`

Almost every point is a new bucket and the benefit vanishes.

### Gotcha 2. `$text` in the middle of a pipeline

It must be in the first `$match` stage.

### Gotcha 3. Searching a part of a word

`$text` searches words, not substrings.

## Code review checklist

- [ ] The `metaField` does not change
- [ ] Granularity matches the frequency
- [ ] Retention is set
- [ ] Search is chosen by requirements
- [ ] Relevance is checked on real queries
- [ ] The vector index matches the embedding model

## Interview questions

**1. What is a time series collection?**

<details><summary>Answer</summary>

Optimised storage of measurements in buckets.

</details>

**2. What is `metaField`?**

<details><summary>Answer</summary>

A description of the data source.

</details>

**3. How to delete old data?**

<details><summary>Answer</summary>

`expireAfterSeconds`.

</details>

**4. How many text indexes are allowed?**

<details><summary>Answer</summary>

One per collection.

</details>

**5. What does stemming do?**

<details><summary>Answer</summary>

Reduces words to a base.

</details>

**6. Trick: does `$text` search a substring?**

<details><summary>Answer</summary>

No.

</details>

**7. Why is Atlas Search better?**

<details><summary>Answer</summary>

Relevance, typos, autocomplete, facets.

</details>

**8. What is vector search?**

<details><summary>Answer</summary>

Searching the nearest embeddings.

</details>

**9. When is a separate engine needed?**

<details><summary>Answer</summary>

Complex search and analytics of a big volume.

</details>

**10. How to aggregate by time?**

<details><summary>Answer</summary>

`$dateTrunc` and `$group`.

</details>

## Cheat sheet

```text
createCollection(..., {timeseries: {timeField, metaField, granularity}})
text index: one per collection; $text + textScore
$search / $vectorSearch need mongot (Atlas)
```

## Related materials

- [Basics](basics.en.md)
- [Advanced](advanced.en.md)

## Sources

- [MongoDB Manual: Time series collections](https://www.mongodb.com/docs/manual/core/timeseries-collections/)
- [MongoDB Manual: Text indexes](https://www.mongodb.com/docs/manual/core/indexes/index-types/index-text/)
- [MongoDB Docs: Atlas Search](https://www.mongodb.com/docs/atlas/atlas-search/)
- [MongoDB Docs: Vector Search](https://www.mongodb.com/docs/atlas/atlas-vector-search/vector-search-overview/)
