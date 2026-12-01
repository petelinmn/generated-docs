---
title: "Search autocomplete: basics"
lang: en
track: system-design
kind: recipe
doc: basics
slug: search-autocomplete
part: 2
tags: [autocomplete,trie,caching,top-k,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-01
---

# Search autocomplete: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [caching](../../modules/03-caching/basics.en.md), [design process](../../modules/01-design-process/basics.en.md) · **Time:** ~1.5 h

## 1. Requirements

**Functional:** for typed text show up to 10 popular queries; popularity updates over time; unwanted suggestions are excluded.

**Non-functional:** answer faster than a person types the next letter (target p99 100 ms); availability beats freshness.

**Out of scope:** personalization and typo correction.

## 2. Estimates

Assumptions: 5 billion searches a day with 5 suggestion requests each → 25B / 86 400 ≈ 290 000 per second. Popularity is written in batches and read constantly: the ideal case for a prepared in-memory structure.

## 3. API

`GET /suggest?q=ca&limit=10` → a list of strings. The response can be cached by prefix in the browser and CDN.

## 4. Data

Raw query log → aggregated counters `(phrase, weight)` → a built in-memory index.

## 5. A trie with a ready top list

```csharp
public sealed class SuggestionIndex
{
    private sealed class Node
    {
        public readonly Dictionary<char, Node> Next = [];
        public readonly List<Phrase> Top = [];
    }

    private readonly Node _root = new();
    private readonly int _size;

    // The index is built once from aggregated data and then only read.
    public SuggestionIndex(IEnumerable<Phrase> phrases, int size)
    {
        _size = size;
        foreach (var phrase in phrases.OrderByDescending(p => p.Weight).ThenBy(p => p.Text, StringComparer.Ordinal))
        {
            var node = _root;
            Offer(node, phrase);
            foreach (var letter in Normalize(phrase.Text))
            {
                if (!node.Next.TryGetValue(letter, out var next)) node.Next[letter] = next = new Node();
                node = next;
                Offer(node, phrase);
            }
        }
    }

    // Cost depends on the length of the prefix, not on the number of phrases.
    public IReadOnlyList<string> Suggest(string prefix)
    {
        var node = _root;
        foreach (var letter in Normalize(prefix))
            if (!node.Next.TryGetValue(letter, out node)) return [];
        return node.Top.Select(p => p.Text).ToList();
    }

    public static string Normalize(string text) => text.Trim().ToLowerInvariant();

    private void Offer(Node node, Phrase phrase)
    {
        if (node.Top.Count < _size) node.Top.Add(phrase);   // phrases arrive heaviest first
    }
}
```

[Ex01_Trie.cs](code/Examples/Ex01_Trie.cs)

The top is computed ahead in every node, so a request costs as much as the prefix length. The price is memory.

## Beginner mistakes

- ❌ `LIKE 'ca%'` sorted by popularity on every keystroke.
- ❌ Computing the top at request time.
- ❌ Updating the tree on every user search.

## Related materials

- [OpenSearch text analysis](../../../opensearch/modules/02-mappings-and-analysis/overview.en.md)

## Sources

- [Cache-Aside pattern](https://learn.microsoft.com/azure/architecture/patterns/cache-aside)
