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
updated: 2026-12-25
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

## Ranking with decay

`Merge` in the example above adds old weights multiplied by a factor to the new ones. With a daily build and `decay = 0.9` queries a week old contribute 0.9⁷ ≈ 0.48, a month old 0.9³⁰ ≈ 0.04. The half-life is about 6.6 days. The smaller the factor, the faster novelties surface and the more the list jumps on random spikes.

Weights are counted over distinct users or sessions, not keystrokes: otherwise one script pushes a phrase to the top.

## Caching by prefix

Short prefixes repeat most often and have few variants: 26 for one Latin letter, 676 for two. Their answers almost always come from a cache.

| Level | What it does | How it goes stale |
|---|---|---|
| page memory | retyping and deleting letters do not reach the network | until reload |
| browser cache and CDN | `Cache-Control: public, max-age=3600` | by age |
| service | in-memory index | when the index is swapped |

The consequence: a banned phrase disappears from suggestions only after the cache expires. Urgent removal needs a CDN purge and a filter by the block list at output.

`public` suits only shared suggestions. Personal ones (from the user's history) must not go into a shared cache — they need `private`.

## Common mistakes

- ❌ Mutating the tree while it is read.
- ❌ Showing everything users type: personal data and abuse.
- ❌ Ignoring response order on the client.

## Sources

- [Materialized View pattern](https://learn.microsoft.com/azure/architecture/patterns/materialized-view)
- [Cache-Control (MDN)](https://developer.mozilla.org/docs/Web/HTTP/Reference/Headers/Cache-Control)
- [String.Normalize](https://learn.microsoft.com/dotnet/api/system.string.normalize)
