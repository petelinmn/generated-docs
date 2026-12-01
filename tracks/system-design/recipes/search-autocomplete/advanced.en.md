---
title: "Search autocomplete: advanced"
lang: en
track: system-design
kind: recipe
doc: advanced
slug: search-autocomplete
part: 2
tags: [autocomplete,trie,caching,top-k,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-01
---

# Search autocomplete: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

## Diagram

```mermaid
flowchart LR
  U["browser"] --> C["CDN / edge cache"]
  C --> S["suggest service"]
  S --> I[("in-memory index")]
  L["search logs"] --> A["aggregation job"]
  A --> B["index builder"]
  B --> I
```

Serving and building are separate: lagging aggregation does not affect responses.

## Updating without a pause

```csharp
public sealed class SuggestionService(int size, IReadOnlySet<string> blocked)
{
    private SuggestionIndex _index = new([], size);

    // Readers never wait: they use whichever complete index is current.
    public IReadOnlyList<string> Suggest(string prefix) => Volatile.Read(ref _index).Suggest(prefix);

    public void Rebuild(IEnumerable<Phrase> counts)
    {
        var allowed = counts.Where(p => !blocked.Contains(SuggestionIndex.Normalize(p.Text)));
        var next = new SuggestionIndex(allowed, size);
        Volatile.Write(ref _index, next);
    }

    // Old popularity fades, so that last year's trend does not stay on top for ever.
    public static IEnumerable<Phrase> Merge(
        IEnumerable<Phrase> previous, IEnumerable<Phrase> today, double decay) =>
        previous.Select(p => p with { Weight = (long)(p.Weight * decay) })
            .Concat(today)
            .GroupBy(p => SuggestionIndex.Normalize(p.Text))
            .Select(g => new Phrase(g.Key, g.Sum(p => p.Weight)))
            .Where(p => p.Weight > 0);
}
```

[Ex02_Refresh.cs](code/Examples/Ex02_Refresh.cs)

A new index is built whole on the side and swapped with one reference. Old popularity fades.

## The client side

A pause before requesting, a minimum length, cancelling stale requests (see [data fetching](../../../react/recipes/data-fetching/overview.en.md)).

## Common mistakes

- ❌ Mutating the tree while it is read.
- ❌ Showing everything users type: personal data and abuse.
- ❌ Ignoring response order on the client.

## Sources

- [Materialized View pattern](https://learn.microsoft.com/azure/architecture/patterns/materialized-view)
