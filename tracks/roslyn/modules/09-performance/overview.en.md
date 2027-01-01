---
title: "09 · Performance"
lang: en
track: roslyn
kind: module
doc: overview
slug: 09-performance
part: 3
levels: [1, 2, 3, 4]
tags: [roslyn, performance, incremental-generators, caching, analyzers]
versions: ".NET 11, Microsoft.CodeAnalysis.CSharp 5.13"
status: draft
updated: 2027-01-01
---

# 09 · Performance

🌐 [Русский](overview.ru.md) · **English**

> An extension of the compiler runs after every pressed key. A second that is unnoticed in a build turns into "why does everything freeze" in an editor.

## In brief

The module is about not slowing down other people's work: comparable models in generators, narrow subscriptions in analyzers, measurement and memory.

## Key ideas

- Measurement first: `ReportAnalyzer` shows the time of every extension.
- A generator saves work only if models are equal by content.
- `ImmutableArray<T>` is compared by reference and breaks the cache.
- A symbol in a model holds the whole old compilation in memory.
- A cheap check of a name comes before an expensive question about meaning.

## Minimal example

```csharp
using System.Collections.Immutable;

var first = new Model("Cart", ["Id", "Total"]);
var second = new Model("Cart", ["Id", "Total"]);
Console.WriteLine($"ImmutableArray in a record: {first == second}");
Console.WriteLine($"the same as one string:     {new Flat("Cart", "Id,Total") == new Flat("Cart", "Id,Total")}");

record Model(string Name, ImmutableArray<string> Properties);
record Flat(string Name, string Properties);
```

```text
ImmutableArray in a record: False
the same as one string:     True
```

## When to use it and when not

| Situation | Solution |
|---|---|
| a generator in a package or a big project | check the cache with a test |
| a rule for calls and names | a narrow subscription, the name check first |
| a one-off tool | do not optimise |
| a slow build | a report first, edits afterwards |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | why an editor is slow, equality of models, measuring a build |
| [2. Advanced](advanced.en.md) | an array with comparison, the price of selection, fast analyzers |
| [3. Expert](expert.en.md) | memory, how the cache works, reference, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn roslyn 09-performance level 5` |
| 6. Tests | not created yet — `/learn roslyn 09-performance level 6` |

## Related materials

- [05 · Analyzers](../05-analyzers/overview.en.md)
- [07 · Incremental generators](../07-source-generators/overview.en.md)
- [08 · Testing](../08-testing/overview.en.md)
