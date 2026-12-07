---
title: "Упражнения: OpenSearch.Client для .NET"
lang: ru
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

# Упражнения: OpenSearch.Client для .NET

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Решения проверены запуском.

## 1. Мягкое удаление

**Задача:** удалите несуществующий документ и выведите `Result`.

**Ожидаемый результат:** `NotFound`.

<details><summary>Подсказка</summary>

`DeleteAsync`.

</details>

<details><summary>Решение</summary>

```csharp
var response = await client.DeleteAsync<Book>(999, d => d.Index("books"));
Console.WriteLine(response.Result);
```

```text
NotFound
```

</details>

## 2. Подсчёт

**Задача:** посчитайте книги автора Herbert.

**Ожидаемый результат:** `2`.

<details><summary>Подсказка</summary>

`CountAsync` с `Term`.

</details>

<details><summary>Решение</summary>

```csharp
var response = await client.CountAsync<Book>(c => c.Query(q => q.Term(t => t.Field(f => f.Author).Value("Herbert"))));
Console.WriteLine(response.Count);
```

```text
2
```

</details>

## 3. Text против keyword

**Задача:** сравните `Term` и `Match` по `Title` со значением `Dune`.

**Ожидаемый результат:** `0` и `2`.

<details><summary>Подсказка</summary>

анализатор переводит в нижний регистр.

</details>

<details><summary>Решение</summary>

```csharp
var term = await client.CountAsync<Book>(c => c.Query(q => q.Term(t => t.Field(f => f.Title).Value("Dune"))));
var match = await client.CountAsync<Book>(c => c.Query(q => q.Match(m => m.Field(f => f.Title).Query("Dune"))));
Console.WriteLine($"{term.Count} {match.Count}");
```

```text
0 2
```

</details>
