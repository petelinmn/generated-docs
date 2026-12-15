---
title: "Exercises: advanced modeling"
lang: en
track: entity-framework-core
kind: module
doc: exercises
slug: 11-advanced-modeling
part: 2
tags: [ef-core, owned-types, inheritance, tph, tpt, tpc, value-conversion, json-columns, query-filters]
status: draft
updated: 2026-12-15
---

# Exercises: advanced modeling

🌐 [Русский](exercises.ru.md) · **English**

Solutions are in [code/Solutions/Solutions.cs](code/Solutions/Solutions.cs), tests in `code/Tests`; run `dotnet test` in the `code/` folder.

## 1. Searching an owned type

Return the names of clients living in a given city (the city is a property of the owned `Address`).

<details><summary>Hint</summary>

`Where(c => c.Home!.City == city)`.

</details>

<details><summary>Solution</summary>

```csharp
context.Clients.Where(c => c.Home!.City == city).Select(c => c.Name).ToArray();
```

For `London`: `["Ada"]`.

</details>

## 2. Payment statistics

Over a TPH hierarchy return the total of all payments and the number of cash ones.

<details><summary>Hint</summary>

`OfType<CashPayment>()`; sum `decimal` in memory on SQLite.

</details>

<details><summary>Solution</summary>

```csharp
(context.Payments.AsEnumerable().Sum(p => p.Amount), context.Payments.OfType<CashPayment>().Count());
```

For 10 (card) + 5 + 7 (cash): `(22, 2)`.

</details>

## 3. Soft delete

Mark one document as deleted and show the number of visible and all documents.

<details><summary>Hint</summary>

`IgnoreQueryFilters()` for the total count.

</details>

<details><summary>Solution</summary>

```csharp
context.Docs.First().IsDeleted = true;
context.SaveChanges();
return (context.Docs.Count(), context.Docs.IgnoreQueryFilters().Count());
```

Result: `(1, 2)`.

</details>

## 4. Searching JSON

Find documents whose JSON settings contain a given tag.

<details><summary>Hint</summary>

`Where(d => d.Settings.Tags.Contains(tag))`.

</details>

<details><summary>Solution</summary>

```csharp
context.Docs.Where(d => d.Settings.Tags.Contains(tag)).OrderBy(d => d.Title).Select(d => d.Title).ToArray();
```

For `red`: `["x"]`.

</details>
