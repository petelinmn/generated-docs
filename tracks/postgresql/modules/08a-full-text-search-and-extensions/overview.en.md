---
title: "Full-text search and extensions"
lang: en
track: postgresql
kind: module
doc: overview
slug: 08a-full-text-search-and-extensions
part: 2
levels: [1, 2, 3, 4]
tags: [postgresql, full-text-search, pg-trgm, extensions, gin-index]
versions: "PostgreSQL 17"
status: draft
updated: 2026-12-30
---

# Full-text search and extensions

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

`LIKE '%teapot%'` knows nothing about word forms and does not rank results. PostgreSQL full-text search splits text into lexemes and searches by an index, and extensions add fuzzy trigram search and more without a separate server.

## Key ideas

- `tsvector` is a document as normalized words with positions, `tsquery` is a query.
- A language configuration removes stop words and reduces forms to stems.
- A GIN index makes search fast.
- `pg_trgm` finds typos and speeds up `ILIKE '%...%'`.
- An extension is enabled with `CREATE EXTENSION` in each database separately.

## Minimal example

```sql
SELECT to_tsvector('english', 'two red teapots') @@ to_tsquery('english', 'teapot');  -- true
```

## When to use and when not

- ✅ Search over a catalogue, articles or tickets inside the main database.
- ❌ Complex relevance, facets and heavy search traffic — better [OpenSearch](../../../opensearch/overview.en.md).

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | tsvector, tsquery, ranking, the index |
| [2. Advanced](advanced.en.md) | trigrams, unaccent, citext, exclusion constraint |
| [3. Expert](expert.en.md) | configurations, the parser, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn postgresql 08a-full-text-search-and-extensions level 5` |
| 6. Tests | not generated yet — `/learn postgresql 08a-full-text-search-and-extensions level 6` |
| [Practicum](practice.en.md) | all commands of the module in order: from an empty terminal to cleanup |

## Related materials

- Prerequisites: [05 · Indexes](../05-indexes/overview.en.md), [08 · JSON](../08-json-and-operators/overview.en.md)
- In other tracks: [OpenSearch search queries](../../../opensearch/modules/03-search-queries/overview.en.md)
