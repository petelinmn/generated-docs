---
title: "Search autocomplete: expert"
lang: en
track: system-design
kind: recipe
doc: expert
slug: search-autocomplete
part: 2
tags: [autocomplete,trie,caching,top-k,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-01
---

# Search autocomplete: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

## When it does not fit one machine

Shard by prefix. Equal letter ranges skew, so choose boundaries from real traffic. Replicas serve reads and fault tolerance.

## Fresh trends

A batch build lags by hours. Add a small second index over the last minutes and merge results.

## Privacy and abuse

Require a minimum number of distinct users before a phrase may become a suggestion; a block list; protection against gaming.

## Failures

| Failure | Response |
|---|---|
| the build breaks | serve the old index, alert on its age |
| a node dies | a replica |
| a bad build | roll back to the previous version |
| suggestions down | search still works without them |

## Interview questions

**1. Why not a database per request?**

<details><summary>Answer</summary>

Load and latency: a ready in-memory structure is needed.

</details>

**2. Where is the top stored?**

<details><summary>Answer</summary>

In the tree nodes, at the cost of memory.

</details>

**3. How do you update?**

<details><summary>Answer</summary>

Build a new version and swap atomically.

</details>

**4. What is wrong with sharding by first letter?**

<details><summary>Answer</summary>

Heavy skew.

</details>

## Related materials

- [Partitioning](../../modules/06-replication-and-partitioning/overview.en.md)
- [Caching](../../modules/03-caching/overview.en.md)

## Sources

- [Volatile.Write](https://learn.microsoft.com/dotnet/api/system.threading.volatile.write)
