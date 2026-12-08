---
title: "OpenSearch.Client for .NET: basics"
lang: en
track: opensearch
kind: library
doc: basics
slug: opensearch-net
part: 2
tags: [opensearch, dotnet, csharp, opensearch-client, client-library]
versions: "OpenSearch 3.10.1; OpenSearch.Client 2.4.0; .NET 11"
status: draft
updated: 2026-12-08
---

# OpenSearch.Client for .NET: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

Package: `dotnet add package OpenSearch.Client`. All snippets use the client and the `Book` record from the first example.

## Connecting

```csharp
using OpenSearch.Client;

var settings = new ConnectionSettings(new Uri("http://localhost:9200")).DefaultIndex("books");
var client = new OpenSearchClient(settings);

var info = await client.RootNodeInfoAsync();
Console.WriteLine($"{info.Version.Distribution} {info.Version.Number}");
```

```text
opensearch 3.10.1
```

This is a learning node without security or TLS.

## The index mapping

```csharp
var created = await client.Indices.CreateAsync("books", c => c
    .Settings(s => s.NumberOfReplicas(0))
    .Map<Book>(m => m.Properties(p => p
        .Number(n => n.Name(b => b.Id).Type(NumberType.Integer))
        .Text(t => t.Name(b => b.Title))
        .Keyword(k => k.Name(b => b.Author))
        .Number(n => n.Name(b => b.Year).Type(NumberType.Integer)))));
Console.WriteLine(created.Acknowledged);
```

```text
True
```

`Author` is declared as `keyword` — it is used for filtering and aggregating.

## Documents

```csharp
var book = new Book(1, "Dune", "Herbert", 1965);
var indexed = await client.IndexDocumentAsync(book);
Console.WriteLine($"{indexed.Result} id={indexed.Id}");

var got = await client.GetAsync<Book>(1);
Console.WriteLine(got.Source);

await client.UpdateAsync<Book, object>(1, u => u.Doc(new { year = 1966 }));
Console.WriteLine((await client.GetAsync<Book>(1)).Source.Year);

var missing = await client.GetAsync<Book>(404);
Console.WriteLine($"found={missing.Found} valid={missing.IsValid}");
```

```text
Created id=1
Book { Id = 1, Title = Dune, Author = Herbert, Year = 1965 }
1966
found=False valid=False
```

The identifier is taken from the `Id` property. For a missing document `IsValid` is `false` too, yet nothing is broken: look at `Found`.

## Search

```csharp
await client.IndexAsync(new Book(2, "Dune Messiah", "Herbert", 1969), i => i.Refresh(OpenSearch.Net.Refresh.True));
await client.IndexAsync(new Book(3, "Emma", "Austen", 1815), i => i.Refresh(OpenSearch.Net.Refresh.True));

var found = await client.SearchAsync<Book>(s => s
    .Query(q => q.Bool(b => b
        .Must(m => m.Match(t => t.Field(f => f.Title).Query("dune")))
        .Filter(f => f.Range(r => r.Field(x => x.Year).GreaterThan(1966)))))
    .Sort(o => o.Ascending(x => x.Year)));

Console.WriteLine(found.Total);
foreach (var item in found.Documents) Console.WriteLine(item.Title);
```

```text
1
Dune Messiah
```

The expression `f => f.Title` becomes the field name `title`: renaming the property changes the query too.

## Related materials

- [Advanced theory](advanced.en.md)
- [01 · OpenSearch basics](../../modules/01-opensearch-basics/overview.en.md)
- [03 · Search queries](../../modules/03-search-queries/overview.en.md)
- [05 · Indexing at scale](../../modules/05-indexing-at-scale/overview.en.md)
- [opensearch-py](../../libraries/opensearch-py/overview.en.md)
- [C#: DI, configuration and logging](../../../csharp/modules/13-di-config-logging/overview.en.md)

## Sources

- [.NET clients](https://docs.opensearch.org/latest/clients/dot-net/)
- [opensearch-net repository](https://github.com/opensearch-project/opensearch-net)
- [OpenSearch.Client user guide](https://github.com/opensearch-project/opensearch-net/blob/main/USER_GUIDE.md)
