---
title: "Exercises: OpenSearch.Client for .NET"
lang: en
track: opensearch
kind: library
doc: exercises
slug: opensearch-net
part: 2
tags: [opensearch, dotnet, csharp, opensearch-client, client-library]
versions: "OpenSearch 3.10.1; OpenSearch.Client 2.4.0; .NET 11"
status: draft
updated: 2026-12-07
---

# Exercises: OpenSearch.Client for .NET

🌐 [Русский](exercises.ru.md) · **English**

> Solve these yourself; hints and solutions are under spoilers. The solutions were verified by running them.

## 1. Delete

**Task:** delete a missing document and print `Result`.

**Expected result:** `NotFound`.

<details><summary>Hint</summary>

`DeleteAsync`.

</details>

<details><summary>Solution</summary>

```csharp
var response = await client.DeleteAsync<Book>(999, d => d.Index("books"));
Console.WriteLine(response.Result);
```

```text
NotFound
```

</details>

## 2. Counting

**Task:** count Herbert's books.

**Expected result:** `2`.

<details><summary>Hint</summary>

`CountAsync` with `Term`.

</details>

<details><summary>Solution</summary>

```csharp
var response = await client.CountAsync<Book>(c => c.Query(q => q.Term(t => t.Field(f => f.Author).Value("Herbert"))));
Console.WriteLine(response.Count);
```

```text
2
```

</details>

## 3. Text versus keyword

**Task:** compare `Term` and `Match` on `Title` with `Dune`.

**Expected result:** `0` and `2`.

<details><summary>Hint</summary>

the analyzer lowercases.

</details>

<details><summary>Solution</summary>

```csharp
var term = await client.CountAsync<Book>(c => c.Query(q => q.Term(t => t.Field(f => f.Title).Value("Dune"))));
var match = await client.CountAsync<Book>(c => c.Query(q => q.Match(m => m.Field(f => f.Title).Query("Dune"))));
Console.WriteLine($"{term.Count} {match.Count}");
```

```text
0 2
```

</details>
