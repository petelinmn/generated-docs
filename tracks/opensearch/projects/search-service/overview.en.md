---
title: "Project: a search service"
lang: en
track: opensearch
kind: project
doc: overview
slug: search-service
part: 2
tags: [opensearch, search, indexing, rest-api, relevance]
status: draft
updated: 2026-12-04
---

# Project: a search service

🌐 [Русский](overview.ru.md) · **English**

> We build a product-catalog search service: indexing from a database, a search API with filters and suggestions, relevance tuning. It reinforces mappings, queries, aggregations and bulk indexing.

**Uses modules:** [02 · Mappings and analysis](../../modules/02-mappings-and-analysis/overview.en.md), [03 · Search queries](../../modules/03-search-queries/overview.en.md), [04 · Aggregations](../../modules/04-aggregations/overview.en.md), [05 · Indexing at scale](../../modules/05-indexing-at-scale/overview.en.md), [06 · Relevance tuning](../../modules/06-relevance-tuning/overview.en.md)  
**Time:** ~8–10 h

## Requirements

### Mandatory

- The OpenSearch node is a disposable container with the `learn-` prefix on a free port.
- The indexer reads products from a database (SQLite or PostgreSQL) and loads them in batches through the bulk API; a rerun updates rather than duplicates documents (the id comes from the database).
- An explicit mapping: `text` with an analyzer for the name, `keyword` for category and brand, numbers for price.
- API `GET /search?q=&category=&price_max=&page=`: search by name and description, filters, pagination and category facets (an aggregation).
- Relevance tuning: field weights, checked on a set of 10–15 queries with expected top results.

### Extra

- Type-ahead suggestions (autocomplete).
- Reindexing without downtime through an alias.
- Highlighting the matched fragments.

## Architecture

```mermaid
flowchart LR
    DB[(Database)] --> I[Indexer: bulk]
    I --> X[(OpenSearch index)]
    C[Client] --> A[Search API]
    A --> X
    X --> A
    A --> F[Results + facets]
```

The index is created under a new name and switched by an alias so the schema can be changed with no downtime.

## Stages

1. И
2. н
3. д
4. е
5. к
6. с
7. а
8. т
9. о
10. р
11.  
12. с
13.  
14. b
15. u
16. l
17. k
18.  
19. и
20.  
21. и
22. д
23. е
24. м
25. п
26. о
27. т
28. е
29. н
30. т
31. н
32. о
33. с
34. т
35. ь
36. ю
37. .

## Definition of done

- П
- о
- и
- с
- к
-  
- у
- с
- т
- о
- й
- ч
- и
- в
-  
- к
-  
- о
- п
- е
- ч
- а
- т
- к
- а
- м
-  
- в
-  
- п
- р
- е
- д
- е
- л
- а
- х
-  
- в
- ы
- б
- р
- а
- н
- н
- ы
- х
-  
- н
- а
- с
- т
- р
- о
- е
- к
- .

## Hints

<details><summary>Stuck on relevance</summary>

Change one parameter at a time and recheck the whole query set: improving one query often worsens another ([06 · Relevance](../../modules/06-relevance-tuning/overview.en.md)).

</details>

## Solution

Your code goes to [src/](src/).
