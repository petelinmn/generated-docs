---
title: "Exercises: performance"
lang: en
track: entity-framework-core
kind: module
doc: exercises
slug: 13-performance
part: 3
tags: [ef-core, performance, compiled-queries, query-cache, context-pooling, keyset-paging, no-tracking, query-plan]
status: draft
updated: 2026-12-15
---

# Exercises: performance

🌐 [Русский](exercises.ru.md) · **English**

Solutions are in [code/Solutions/Solutions.cs](code/Solutions/Solutions.cs), tests in `code/Tests`; run `dotnet test` in the `code/` folder.

## 1. Price list columns

Read product names and prices so that the SQL has only these two columns, and show the column list.

<details><summary>Hint</summary>

A projection into an anonymous type and `ToQueryString`.

</details>

<details><summary>Solution</summary>

```csharp
context.Products.Select(p => new { p.Name, p.Price }).ToQueryString();
```

`SELECT` has only `Name, Price`.

</details>

## 2. A compiled query

Make a compiled query: names of products with stock above a given number, alphabetically.

<details><summary>Hint</summary>

`EF.CompileQuery` in a `static readonly` field.

</details>

<details><summary>Solution</summary>

```csharp
static readonly Func<ShopContext, int, IEnumerable<string>> StockQuery =
    EF.CompileQuery((ShopContext c, int stock) =>
        c.Products.Where(p => p.Stock > stock).OrderBy(p => p.Name).Select(p => p.Name));
```

For `5`: `["C# in Depth", "Cards", "Puzzle", "Robot"]`.

</details>

## 3. Keyset paging

Return the next page of two products after a given `Id`.

<details><summary>Hint</summary>

`Where(p => p.Id > afterId)`, `OrderBy`, `Take(2)`.

</details>

<details><summary>Solution</summary>

```csharp
context.Products.Where(p => p.Id > afterId).OrderBy(p => p.Id).Take(2).Select(p => p.Name).ToArray();
```

For `4`: `["Chess", "Cards"]`.

</details>

## 4. Counting compilations

Count the compilations for a loop with a variable and for three constant queries.

<details><summary>Hint</summary>

The event `CoreEventId.QueryCompilationStarting` and a fresh service provider (`EnableServiceProviderCaching(false)`) so that the cache is empty.

</details>

<details><summary>Solution</summary>

```csharp
options.LogTo(_ => compiled++, [CoreEventId.QueryCompilationStarting])
       .EnableServiceProviderCaching(false);
```

Result: `(1, 3)`.

</details>
