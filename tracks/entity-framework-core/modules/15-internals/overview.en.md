---
title: "Internals"
lang: en
track: entity-framework-core
kind: module
doc: overview
slug: 15-internals
part: 3
levels: [1, 2, 3, 4, 5, 6]
tags: [ef-core, internals, expression-trees, iqueryable, model, detect-changes, snapshot, query-pipeline]
versions: "EF Core 11.0, .NET 11"
status: draft
updated: 2026-12-15
---

# Internals

🌐 [Русский](overview.ru.md) · **English**

## In a nutshell

EF Core does not run your LINQ: it reads it as an expression tree, builds SQL from it and materializes the result. The entity model is built once per context type and cached, changes are found by comparing with a snapshot at `DetectChanges`. Understanding these mechanisms explains why a query does not translate, why `Func` instead of `Expression` loads the whole table and why a change "is not noticed".

## Key ideas

- **`Expression<Func<T,bool>>` is data, `Func<T,bool>` is code:** EF Core needs data.
- **`IQueryable` accumulates an expression tree;** SQL goes out only on enumeration.
- **Translation can fail** — then it is a run-time error, not a compile-time one.
- **The model** is built once per context type and shared by all its instances.
- **Snapshots:** original values are kept separately, `DetectChanges` compares.
- **Identity resolution:** one row is one instance per context.
- **Internal services** live in their own service provider and are cached by configuration.

## Minimal example

```csharp
Expression<Func<Product, bool>> expression = p => p.Stock > 5;
Console.WriteLine(expression.Body);   // (p.Stock > 5) — a tree you can read, not a call
```

## When to use and when not

- ✅ Dig into internals when a query does not translate or behaves unexpectedly.
- ✅ Build predicates dynamically (`Expression.Lambda`) for filters and sorting.
- ❌ Reaching for internal APIs (`Microsoft.EntityFrameworkCore.Internal`) in application code.
- ❌ Replacing standard behavior with extensions without need.

## Levels of this material

| Level | What's inside |
|---|---|
| [1. Basics](basics.en.md) | expression trees, `Func` versus `Expression`, translation errors |
| [2. Advanced](advanced.en.md) | the model and metadata, services, model caching |
| [3. Expert](expert.en.md) | snapshots and `DetectChanges`, query events, deferred execution, gotchas, interview questions, a code review checklist |
| [4. Self-check](quiz.en.md) | a quiz and [exercises](exercises.en.md) |
| [5. Runnable examples](code/) | `code/Examples/` and `code/Solutions/` |
| [6. Tests](code/) | `code/Tests/` — `dotnet test` in the `code/` folder |

## Related materials

- Previous module: [Testing EF Core code](../14-testing/overview.en.md)
- Next module: [Interceptors and auditing](../16-interceptors-and-auditing/overview.en.md)
- [LINQ in C#](../../../csharp/modules/07-linq/overview.en.md)
- [Track glossary](../../glossary.en.md)
