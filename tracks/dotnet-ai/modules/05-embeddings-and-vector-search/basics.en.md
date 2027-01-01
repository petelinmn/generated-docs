---
title: "05 · Embeddings and vector search: basics"
lang: en
track: dotnet-ai
kind: module
doc: basics
slug: 05-embeddings-and-vector-search
part: 2
tags: [dotnet, llm, embeddings, vector-search, vector-database]
versions: ".NET 11; Microsoft.Extensions.AI 11.1; Microsoft.Extensions.VectorData 11.1; CommunityToolkit.VectorData.InMemory 1.0"
status: draft
updated: 2027-01-01
---

# 05 · Embeddings and vector search: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [pipeline and container](../04-pipeline-and-di/overview.en.md), [what embeddings are](../../../llm/modules/06-embeddings/overview.en.md) · **Time:** ~1 h

## What this module is about

The rules of the shop are written in dozens of documents. A customer writes "I want my money back", and the document says "a product may be returned within 30 days": there are almost no common words, and a search by words will miss. A search by meaning is needed. After the module the reader can:

- turn texts into vectors;
- compare them;
- keep records in a vector store and find the nearest ones.

## Model: a map of meanings

Imagine a map of a city where similar thoughts stand side by side instead of neighboring houses: "where is the parcel" and "the courier is late" are on one street, "return the money" is in another district. An **embedding** is the coordinates of a text on such a map. There are not two coordinates but hundreds or thousands, and the map was invented by a model during training.

```mermaid
flowchart LR
  D["documents"] --> G["generator"] --> V[("vectors")]
  Q["question"] --> G2["the same generator"] --> S["nearest"]
  V --> S
```

Documents are turned into vectors in advance, a question at the moment of the search.

## Preparation

A real embedding model needs a network or a download. In the examples it is replaced by a class with four "meanings": delivery, return, tea, payment. Every number of a vector is how many words of that meaning the text has. The file `MeaningGenerator.cs` lies next to `app.cs`:

`MeaningGenerator.cs`:

```csharp
using Microsoft.Extensions.AI;

/// <summary>A model without a network: four "meanings", a vector counts the words of each one.</summary>
public sealed class MeaningGenerator : IEmbeddingGenerator<string, Embedding<float>>
{
    private static readonly string[][] Meanings =
    [
        ["deliver", "arriv", "parcel", "courier", "late", "ship"],
        ["return", "refund", "money", "back"],
        ["tea", "sencha", "puer", "brew", "leaf"],
        ["pay", "card", "invoice", "price"],
    ];

    public int Texts { get; private set; }                  // how many texts have been sent to the model

    public Task<GeneratedEmbeddings<Embedding<float>>> GenerateAsync(IEnumerable<string> values,
        EmbeddingGenerationOptions? options = null, CancellationToken cancellationToken = default)
    {
        GeneratedEmbeddings<Embedding<float>> result = [];
        foreach (var text in values)
        {
            Texts++;
            var words = text.ToLowerInvariant().Split([' ', '.', ',', '?', '!'], StringSplitOptions.RemoveEmptyEntries);
            result.Add(new(Array.ConvertAll(Meanings,
                starts => 0.1f + words.Count(word => starts.Any(word.StartsWith)))));
        }
        return Task.FromResult(result);
    }

    public object? GetService(Type serviceType, object? serviceKey = null) =>
        serviceKey is null && serviceType.IsInstanceOfType(this) ? this : null;

    public void Dispose() { }
}
```

A real model understands synonyms and word order, and its numbers have no clear names. But the search code is the same with it.

## Vectors and closeness

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include MeaningGenerator.cs
using System.Numerics.Tensors;
using Microsoft.Extensions.AI;

IEmbeddingGenerator<string, Embedding<float>> generator = new MeaningGenerator();

string[] texts = ["When will the courier arrive?", "My parcel is late", "I want my money back"];
GeneratedEmbeddings<Embedding<float>> embeddings = await generator.GenerateAsync(texts);

for (var i = 0; i < texts.Length; i++)
    Console.WriteLine($"[{string.Join("; ", embeddings[i].Vector.ToArray())}]  {texts[i]}");

Console.WriteLine($"courier and parcel: {Close(0, 1):0.00}");
Console.WriteLine($"courier and money:  {Close(0, 2):0.00}");

float Close(int a, int b) =>
    TensorPrimitives.CosineSimilarity(embeddings[a].Vector.Span, embeddings[b].Vector.Span);
```

```text
[2.1; 0.1; 0.1; 0.1]  When will the courier arrive?
[2.1; 0.1; 0.1; 0.1]  My parcel is late
[0.1; 2.1; 0.1; 0.1]  I want my money back
courier and parcel: 1.00
courier and money:  0.10
```

- `GenerateAsync` takes many texts at once and returns the vectors in the same order.
- In the first two vectors the first number, delivery, is large. These texts have no words in common.
- **Cosine similarity** compares directions: 1.00 is the same, 0.10 is almost nothing in common. The length of a text hardly influences the direction.

## The store

There is no need to compare a question with all vectors by hand: this is the job of a store.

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

- The attributes describe a record: the key, the data, the vector and the number of dimensions. It must match the model.
- The property `Embedding` has the type `string`: the store calls the generator itself when writing and when searching.
- `UpsertAsync` adds a record or replaces the record with the same key.
- The document about returns is found first, although it does not contain the words "I want" and "money".
- `top` is how many results to return. The store returns them even if nothing is suitable: look at the score of the second one.

`InMemoryVectorStore` keeps the data in memory and loses it on a stop. For real work the package and the creation line are changed, while the record class and the search stay.

## When to use it

**Suitable:**

- a search in help pages, letters, descriptions of goods;
- similar questions and duplicates;
- selecting texts for a model's answer — [module 06](../06-rag/overview.en.md).

**Not suitable, better take something else:**

- an order number, an article number, a surname → an ordinary database index;
- "how many orders in March" → SQL;
- a dozen short documents → put them into the request entirely.

| Search | Finds synonyms | Finds article numbers | Explainable |
|---|---|---|---|
| `LIKE`, equality | no | yes | yes |
| full-text | word forms | yes | yes |
| vector | yes | poorly | no |
| hybrid | yes | yes | partly |

## Try it yourself

<details>
<summary>Ask "Good morning" in the last example. What will the search return?</summary>


Two documents with scores of about 0.72 and 0.57: there are always nearest ones. Cutting off the unsuitable is the job of a threshold — [advanced theory](advanced.en.md).


</details>

<details>
<summary>Set `dimensions: 5`. What will happen?</summary>


A record will get into the store with a length other than promised. The in-memory store may not check it; a real database will return an error.


</details>

<details>
<summary>Replace `Embedding => Text` with `Embedding => $"{Topic}: {Text}"`. Why is this done?</summary>


The name of the topic adds meaning to a short text. The title and the section of a document are often put into the vector.


</details>

## Beginner mistakes

- ❌ Documents with one model, the question with another → ✅ one generator.
- ❌ Taking the score for a probability → ✅ it is a measure of similarity, and its threshold is chosen on examples.
- ❌ Calling the generator for every document separately → ✅ in batches.
- ❌ Searching for an article number by a vector → ✅ an exact or a hybrid search.

## Summary

- An embedding is the coordinates of a meaning, closeness is the cosine of an angle.
- The store turns text into a vector itself and finds the nearest ones.
- Nearest does not always mean suitable.

**Next:** the needed document is found. How to give it to a model so that it answers by the rules of the shop and names the source is in [module 06](../06-rag/overview.en.md).

## Related materials

- [Embeddings](../../../llm/modules/06-embeddings/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)
- [Redis](../../../redis/overview.en.md)

## Sources

- [Embeddings in .NET](https://learn.microsoft.com/dotnet/ai/conceptual/embeddings)
- [Vector databases for .NET AI apps](https://learn.microsoft.com/dotnet/ai/vector-stores/overview)
