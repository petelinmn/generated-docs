---
title: "05 · Embeddings and vector search"
lang: en
track: dotnet-ai
kind: module
doc: overview
slug: 05-embeddings-and-vector-search
part: 2
levels: [1, 2, 3, 4]
tags: [dotnet, llm, embeddings, vector-search, vector-database]
versions: ".NET 11; Microsoft.Extensions.AI 11.1; Microsoft.Extensions.VectorData 11.1; CommunityToolkit.VectorData.InMemory 1.0"
status: draft
updated: 2027-01-01
---

# 05 · Embeddings and vector search

🌐 [Русский](overview.ru.md) · **English**

> An embedding is a vector of numbers that expresses the meaning of a text. Texts close in meaning get close vectors, and a search finds what is needed without matching words.

## In brief

The module is about getting vectors through `IEmbeddingGenerator`, comparing them and keeping them in a vector store.

## Key ideas

- A generator turns a text into a vector of a fixed length.
- Closeness is measured by the cosine of the angle: 1 is the same direction, 0 is nothing in common.
- `VectorStoreCollection` keeps records with vectors and finds the nearest ones.
- A filter narrows the search to the needed records: a customer, a country, a language.
- Vectors of different models cannot be compared: changed the model — recalculate everything.

## Minimal example

The file `MeaningGenerator.cs` from the section "Preparation" of the [basics](basics.en.md) is needed.

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package CommunityToolkit.VectorData.InMemory@1.0.2
#:property PublishAot=false
#:include MeaningGenerator.cs
using CommunityToolkit.VectorData.InMemory;
using Microsoft.Extensions.VectorData;

using InMemoryVectorStore store = new(new() { EmbeddingGenerator = new MeaningGenerator() });
VectorStoreCollection<int, FaqEntry> faq = store.GetCollection<int, FaqEntry>("faq");
await faq.EnsureCollectionExistsAsync();

await faq.UpsertAsync(
[
    new() { Id = 1, Topic = "delivery", Text = "The courier delivers parcels in two days." },
    new() { Id = 2, Topic = "refund", Text = "You can return tea in 30 days and get a refund." },
    new() { Id = 3, Topic = "payment", Text = "We accept a card; the invoice comes by mail." },
]);

await foreach (VectorSearchResult<FaqEntry> found in faq.SearchAsync("I want my money back", top: 2))
    Console.WriteLine($"{found.Score:0.00}  {found.Record.Topic}: {found.Record.Text}");

public sealed class FaqEntry
{
    [VectorStoreKey] public int Id { get; set; }
    [VectorStoreData(IsIndexed = true)] public string Topic { get; set; } = "";
    [VectorStoreData] public string Text { get; set; } = "";

    [VectorStoreVector(dimensions: 4, DistanceFunction = DistanceFunction.CosineSimilarity)]
    public string Embedding => Text;                        // the store turns this text into a vector
}
```

```text
0.91  refund: You can return tea in 30 days and get a refund.
0.10  payment: We accept a card; the invoice comes by mail.
```

## When to use it and when not

| Task | Choice |
|---|---|
| search by meaning, similar questions | embeddings |
| an article number, an exact name | an ordinary index |
| both | hybrid search |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | `IEmbeddingGenerator`, closeness, a vector store |
| [2. Advanced](advanced.en.md) | filters and a threshold, batches and a cache, updating, choosing a store |
| [3. Expert](expert.en.md) | reference, distance functions, indexes, hybrid search, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn dotnet-ai 05-embeddings-and-vector-search level 5` |
| 6. Tests | not created yet — `/learn dotnet-ai 05-embeddings-and-vector-search level 6` |

## Related materials

- [Embeddings](../../../llm/modules/06-embeddings/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)
- [Redis](../../../redis/overview.en.md)
