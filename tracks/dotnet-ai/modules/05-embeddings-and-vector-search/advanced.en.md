---
title: "05 · Embeddings and vector search: advanced"
lang: en
track: dotnet-ai
kind: module
doc: advanced
slug: 05-embeddings-and-vector-search
part: 2
tags: [dotnet, llm, embeddings, vector-search, vector-database]
versions: ".NET 11; Microsoft.Extensions.AI 11.1; Microsoft.Extensions.VectorData 11.1; CommunityToolkit.VectorData.InMemory 1.0"
status: draft
updated: 2027-01-01
---

# 05 · Embeddings and vector search: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

The file `MeaningGenerator.cs` is from the section ["Preparation"](basics.en.md#preparation).

## A filter and a threshold

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package CommunityToolkit.VectorData.InMemory@1.0.2
#:property PublishAot=false
#:include MeaningGenerator.cs
using CommunityToolkit.VectorData.InMemory;
using Microsoft.Extensions.VectorData;

using InMemoryVectorStore store = new(new() { EmbeddingGenerator = new MeaningGenerator() });
var docs = store.GetCollection<int, Doc>("docs");
await docs.EnsureCollectionExistsAsync();
await docs.UpsertAsync(
[
    new() { Id = 1, Country = "LV", Text = "A parcel is delivered in two days." },
    new() { Id = 2, Country = "DE", Text = "A parcel is delivered in five days, the courier calls." },
    new() { Id = 3, Country = "LV", Text = "Brew sencha at 70 degrees." },
]);

await Show("no options", new());
await Show("filter LV", new() { Filter = d => d.Country == "LV" });
await Show("filter LV, score >= 0.7", new() { Filter = d => d.Country == "LV", ScoreThreshold = 0.7 });

async Task Show(string name, VectorSearchOptions<Doc> options)
{
    Console.WriteLine(name);
    await foreach (var found in docs.SearchAsync("When will the parcel be delivered?", 3, options))
        Console.WriteLine($"  {found.Score:0.00} {found.Record.Country} {found.Record.Text}");
}

public sealed class Doc
{
    [VectorStoreKey] public int Id { get; set; }
    [VectorStoreData(IsIndexed = true)] public string Country { get; set; } = "";
    [VectorStoreData] public string Text { get; set; } = "";
    [VectorStoreVector(4, DistanceFunction = DistanceFunction.CosineSimilarity)] public string Embedding => Text;
}
```

```text
no options
  1.00 LV A parcel is delivered in two days.
  1.00 DE A parcel is delivered in five days, the courier calls.
  0.10 LV Brew sencha at 70 degrees.
filter LV
  1.00 LV A parcel is delivered in two days.
  0.10 LV Brew sencha at 70 degrees.
filter LV, score >= 0.7
  1.00 LV A parcel is delivered in two days.
```

A filter is a C# expression that the store translates into its own query; the field is marked with `IsIndexed`. It is mandatory where the data of different customers lies together: similarity knows nothing about permissions. `ScoreThreshold` cuts off the distant: the third query returned only the delivery.

A threshold is chosen on your own questions: the scores of every model are distributed in their own way, and the 0.7 from here means nothing there. The direction of the comparison depends on the function: for a similarity the threshold is a minimum, for a distance a maximum.

## Batches and a cache

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package Microsoft.Extensions.Caching.Memory@11.0.0
#:property PublishAot=false
#:include MeaningGenerator.cs
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

MeaningGenerator model = new();
IDistributedCache cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
using var generator = ((IEmbeddingGenerator<string, Embedding<float>>)model)
    .AsBuilder().UseDistributedCache(cache).Build();

string[] catalog = [.. Enumerable.Range(1, 250).Select(i => $"Tea number {i}")];
foreach (string[] batch in catalog.Chunk(100))              // the provider limits the size of one request
{
    var pairs = await generator.GenerateAndZipAsync(batch);
    Console.WriteLine($"{pairs.Length} vectors, the last one is for '{pairs[^1].Value}'");
}
Console.WriteLine($"sent to the model: {model.Texts}");

await generator.GenerateAsync(catalog[..100]);
Console.WriteLine($"after a repetition: {model.Texts}");
```

```text
100 vectors, the last one is for 'Tea number 100'
100 vectors, the last one is for 'Tea number 200'
50 vectors, the last one is for 'Tea number 250'
sent to the model: 250
after a repetition: 250
```

A provider limits the number of texts and tokens in a request, so the catalog is divided into parts. Generators have the pipeline from [module 04](../04-pipeline-and-di/overview.en.md) too: the repeated batch came from the cache, and the counter did not grow. The cache stores every text separately, so the whole batch does not have to match.

## Updating

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package CommunityToolkit.VectorData.InMemory@1.0.2
#:property PublishAot=false
#:include MeaningGenerator.cs
using System.Security.Cryptography;
using System.Text;
using CommunityToolkit.VectorData.InMemory;
using Microsoft.Extensions.VectorData;

MeaningGenerator model = new();
using InMemoryVectorStore store = new(new() { EmbeddingGenerator = model });
var pages = store.GetCollection<string, Page>("pages");
await pages.EnsureCollectionExistsAsync();

Dictionary<string, string> site = new()
{
    ["delivery"] = "The courier arrives in two days.", ["refund"] = "Return tea in 30 days.", ["old"] = "A sale of 2025.",
};
await SyncAsync();
site["refund"] = "Return tea in 60 days.";
site.Remove("old");
await SyncAsync();

async Task SyncAsync()
{
    int changed = 0, removed = 0;
    await foreach (var page in pages.GetAsync(p => p.Id != "", top: 1000).ToListAsync())
        if (!site.ContainsKey(page.Id)) { await pages.DeleteAsync(page.Id); removed++; }
    foreach (var (id, text) in site)
    {
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
        if ((await pages.GetAsync(id))?.Hash == hash)
            continue;                                       // the text is the same: do not pay again
        await pages.UpsertAsync(new Page { Id = id, Text = text, Hash = hash });
        changed++;
    }
    Console.WriteLine($"changed {changed}, removed {removed}, texts sent in total {model.Texts}");
}

public sealed class Page
{
    [VectorStoreKey] public string Id { get; set; } = "";
    [VectorStoreData] public string Text { get; set; } = "";
    [VectorStoreData] public string Hash { get; set; } = "";
    [VectorStoreVector(4)] public string Embedding => Text;
}

static class AsyncExtensions
{
    public static async IAsyncEnumerable<T> ToListAsync<T>(this IAsyncEnumerable<T> source)
    {
        List<T> list = [];
        await foreach (var item in source) list.Add(item);  // finish reading before deleting
        foreach (var item in list) yield return item;
    }
}
```

```text
changed 3, removed 0, texts sent in total 3
changed 1, removed 1, texts sent in total 4
```

The hash of a text decides whether the vector has to be recalculated: during the second synchronization one text of two went to the model. Deleted pages are removed, otherwise the assistant would refer to an old sale.

When the model changes, everything is recalculated: a second collection is created and filled, reading is switched, the first one is deleted. The name of the model is kept in the name of the collection: `faq-v2`.

## Which store

| Store | When |
|---|---|
| in memory | development, a few thousand records, filled at the start |
| PostgreSQL with pgvector, SQL Server | the database already exists, transactions and joins are needed |
| Redis | already in use, speed is needed |
| Qdrant, Weaviate, Azure AI Search | millions of vectors, complex filters, hybrid search |

The packages `CommunityToolkit.VectorData.*` give the same code for all. There is usually no reason to start with a separate vector database: an extra system is an extra synchronization.

> ⚠️ Check: server stores were not run here; see the documentation of the particular package for the support of filters, the threshold and key types.

## Typical mistakes

| Mistake | What it threatens with | The right way |
|---|---|---|
| no filter by the owner | someone else's data in an answer | a filter from the sign-in |
| filtering in C# after the search | zero left of the five found | `Filter` in the query |
| a long document as one vector | the meaning is averaged, nothing is found | splitting, module 06 |
| a new model over old vectors | random results | a new collection |

## Related materials

- [Embeddings](../../../llm/modules/06-embeddings/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)
- [Redis](../../../redis/overview.en.md)

## Sources

- [Use vector stores in .NET AI apps](https://learn.microsoft.com/dotnet/ai/vector-stores/how-to/use-vector-stores)
- [Build a .NET AI vector search app](https://learn.microsoft.com/dotnet/ai/vector-stores/how-to/build-vector-search-app)
