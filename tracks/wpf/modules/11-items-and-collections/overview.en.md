---
title: "Items and collections"
lang: en
track: wpf
kind: module
doc: overview
slug: 11-items-and-collections
part: 2
levels: [1, 2, 3, 4]
tags: [wpf, items-control, collection-view, virtualization]
versions: ".NET 10"
status: draft
updated: 2026-12-29
---

# Items and collections

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

WPF lists are built on `ItemsControl`: data, a row template, containers and a panel. Order, filtering and grouping are managed by a collection view.

## Key ideas

- Data and view are separated.
- The default view is shared.
- Each object gets a container.
- Virtualization creates only what is visible.
- Background changes need synchronization.
- A filter does not watch properties by itself.

## Minimal example

```csharp
var view = CollectionViewSource.GetDefaultView(orders);
view.Filter = o => ((Order)o).Total >= 100;
```

## When to use and when not

- ✅ Lists and tables of in-memory objects.
- ❌ Filtering millions of database rows — that is a query.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | ItemsControl, ICollectionView: sorting, filtering, grouping |
| [2. Advanced](advanced.en.md) | panel and containers, virtualization, background collections |
| [3. Expert](expert.en.md) | container generator, reference, pitfalls, questions |
| 4. Self-check | [quiz](quiz.en.md), [exercises](exercises.en.md) |
| 5. Runnable examples | not generated yet — `/learn wpf 11-items-and-collections level 5` |
| 6. Tests | not generated yet — `/learn wpf 11-items-and-collections level 6` |

## Related materials

- Prerequisites: [10 · Templates](../10-templates/overview.en.md)
- Next: [12 · Validation](../12-validation/overview.en.md)
