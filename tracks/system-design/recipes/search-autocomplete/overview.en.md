---
title: "Designing search autocomplete"
lang: en
track: system-design
kind: recipe
doc: overview
slug: search-autocomplete
part: 2
levels: [1, 2, 3, 4, 5, 6]
tags: [autocomplete,trie,caching,top-k,system-design]
versions: ".NET 11, C# 15"
status: draft
updated: 2026-12-01
---

# Designing search autocomplete

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

How to answer every keystroke: a trie with a ready top list and background refresh.

## Key ideas

- Compute ahead, read from memory.
- The top lives in tree nodes.
- A new index version is swapped whole.
- Filter the unwanted.

## Minimal example

```csharp
var index = new SuggestionIndex([new("cat", 30), new("car", 10)], size: 5);
var suggestions = index.Suggest("ca");
```

## When to use and when not

- ✅ A huge stream of short requests.
- ❌ A small catalog: a prefix query in the database is enough.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | requirements, estimates, trie |
| [2. Advanced](advanced.en.md) | diagram, refresh |
| [3. Expert](expert.en.md) | shards, trends, interview questions |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | [code/Examples](code/Examples/Ex01_Trie.cs) |
| 6. Tests | [code/Tests](code/Tests/SuggestTests.cs): `dotnet test` in `code/` |

## Related materials

- Prerequisites: [caching](../../modules/03-caching/overview.en.md)
- Alongside: [ride hailing](../ride-hailing/overview.en.md), [video platform](../video-platform/overview.en.md)
