---
title: "OpenSearch.Client for .NET"
lang: en
track: opensearch
kind: library
doc: overview
slug: opensearch-net
part: 2
levels: [1, 2, 3, 4]
tags: [opensearch, dotnet, csharp, opensearch-client, client-library]
versions: "OpenSearch 3.10.1; OpenSearch.Client 2.4.0; .NET 11"
status: draft
updated: 2026-12-07
---

# OpenSearch.Client for .NET

🌐 [Русский](overview.ru.md) · **English**

> The official OpenSearch clients for .NET: the typed `OpenSearch.Client` and the low-level `OpenSearch.Net`.

## In short

`OpenSearch.Client` is a fork of the NEST client: queries are built with lambdas and documents map onto your types. Underneath is `OpenSearch.Net`, which sends arbitrary JSON. The key trait is that by default errors throw no exceptions: check `IsValid`. The examples ran with version 2.4.0 on OpenSearch 3.10.1 and .NET 11.

## Key ideas

- The client is thread-safe and registered as a singleton.
- Check `IsValid`: `ThrowExceptions` does not cover every failure.
- Field names default to camelCase of the properties.
- Declare the mapping explicitly instead of relying on dynamic mapping.
- Do mass writes with `BulkAll`.

## Minimal example

```csharp
using OpenSearch.Client;

var client = new OpenSearchClient(new ConnectionSettings(new Uri("http://localhost:9200")).DefaultIndex("books"));
var response = await client.SearchAsync<Book>(s => s.Query(q => q.Match(m => m.Field(f => f.Title).Query("dune"))));
Console.WriteLine(response.IsValid ? response.Total.ToString() : response.DebugInformation);

public record Book(int Id, string Title, string Author, int Year);
```

## When to use and when not

| Task | What to use |
|---|---|
| Typed queries | `OpenSearch.Client` |
| A new endpoint, ready JSON | `client.LowLevel` |
| Load many documents | `BulkAll` |
| Fewest dependencies | `OpenSearch.Net` only |

## Material levels

| Level | What is inside |
|---|---|
| [1. Basic theory](basics.en.md) | connecting, mapping, documents and search |
| [2. Advanced theory](advanced.en.md) | error checks, bulk, aggregations, paging, connection settings and the low level |
| [3. Expert theory](expert.en.md) | reference, internals, gotchas, interview questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn opensearch opensearch-net level 5` |
| 6. Tests | not created yet — `/learn opensearch opensearch-net level 6` |

## Related materials

- [01 · OpenSearch basics](../../modules/01-opensearch-basics/overview.en.md)
- [03 · Search queries](../../modules/03-search-queries/overview.en.md)
- [05 · Indexing at scale](../../modules/05-indexing-at-scale/overview.en.md)
- [opensearch-py](../../libraries/opensearch-py/overview.en.md)
- [C#: DI, configuration and logging](../../../csharp/modules/13-di-config-logging/overview.en.md)
