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
updated: 2026-12-25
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

## How much memory the tree takes

An estimate for 10 million phrases of 20 characters on average. The fewer common beginnings, the more nodes; say there are 100 million after merging prefixes. A node in the example is an object with a `Dictionary` and a `List`, at least a hundred bytes: that is about 10 GB or more. Ways to shrink it:

| Technique | Effect | Price |
|---|---|---|
| compressed (radix) tree: a chain without branches is one node | several times fewer nodes | a harder build |
| a top only down to a given depth, below it walk the subtree | fewer lists | deep prefixes are computed on the fly, but hold few phrases |
| a sorted array of phrases and a binary search for the prefix | almost no overhead | the top over a large range must be prepared in advance |
| a finite state transducer (FST), as in Lucene | shares both beginnings and endings | immutable, built as a whole |

## The fresh layer and Unicode

Two indexes answer one prefix and the results are merged. Their weights are not directly comparable — five minutes collect less than a month — so fresh ones are multiplied by a factor:

```csharp
public static class FreshSuggestions
{
    // "é" can be one code point or "e" plus a combining accent.
    public static string Canonical(string text) =>
        text.Trim().Normalize(NormalizationForm.FormKC).ToLowerInvariant();

    // Both inputs are the top lists of their own index for the same prefix.
    public static IReadOnlyList<string> Merge(
        IEnumerable<Phrase> batch, IEnumerable<Phrase> recent, double boost, int size) =>
        batch.Concat(recent.Select(p => p with { Weight = (long)(p.Weight * boost) }))
            .GroupBy(p => Canonical(p.Text))
            .Select(g => new Phrase(g.Key, g.Sum(p => p.Weight)))
            .OrderByDescending(p => p.Weight)
            .ThenBy(p => p.Text, StringComparer.Ordinal)
            .Take(size)
            .Select(p => p.Text)
            .ToList();
}
```

[Ex03_Fresh.cs](code/Examples/Ex03_Fresh.cs)

`Canonical` solves the second problem: `é` is written as one character or two, and without normalisation these are two different phrases with split popularity. Both the index build and the request handling must apply the same function. Merging only two top lists is approximate: a phrase that made neither of them does not appear in the result even if its sum says it should.

## Ready solutions

| Tool | When it fits | Limitation |
|---|---|---|
| [OpenSearch / Elasticsearch completion suggester](../../../opensearch/overview.en.md) | search already exists, weights and typos are needed | the index lives in the memory of search nodes |
| [Redis](../../../redis/overview.en.md): a sorted set per prefix | the top changes on the fly | memory grows with the number of prefixes |
| [PostgreSQL](../../../postgresql/overview.en.md): a B-tree with `text_pattern_ops` | few phrases and a light load | the top is sorted on every request |

A service of your own is justified when you need your own ranking logic and latency of a few milliseconds at hundreds of thousands of requests per second.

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

**5. Why can a node's top be filled in order, without sorting at each step?**

<details><summary>Answer</summary>

Phrases are inserted by descending weight, so the first N to reach a node are the best ones.

</details>

**6. How much memory is needed while the index is being swapped?**

<details><summary>Answer</summary>

About two indexes: the old one lives while the new one is built and while readers finish with it. The memory limit must allow for that.

</details>

**7. How is a new index version rolled out to replicas?**

<details><summary>Answer</summary>

Build once, publish as a file with a version number, load replica by replica with a check (size, sample prefixes) and a way back to the previous version.

</details>

**8. A trick: why is `ToLower()` without a culture dangerous?**

<details><summary>Answer</summary>

The result depends on the thread's culture: in Turkish `I` becomes `ı`. Index keys use `ToLowerInvariant`.

</details>

**9. How would you add typo correction?**

<details><summary>Answer</summary>

Search the tree with an allowed edit distance, or keep a separate dictionary of corrections. It costs noticeably more than an exact prefix, so it is switched on when the exact search returns little.

</details>

**10. Which metrics show that suggestions are useful?**

<details><summary>Answer</summary>

The share of searches started from a suggestion and the number of characters typed before choosing. Latency and errors only say the service works.

</details>

## Code review checklist

- [ ] The request and the index build normalise text with the same function.
- [ ] The live index is not mutated; a new one replaces it as a whole.
- [ ] The prefix length and response size are limited.
- [ ] The block list and the distinct-user threshold apply before a phrase enters the index.
- [ ] Personal responses are not marked `Cache-Control: public`.
- [ ] The client cancels or ignores responses to stale input.

## Related materials

- [Partitioning](../../modules/06-replication-and-partitioning/overview.en.md)
- [Caching](../../modules/03-caching/overview.en.md)

## Sources

- [Volatile.Write](https://learn.microsoft.com/dotnet/api/system.threading.volatile.write)
