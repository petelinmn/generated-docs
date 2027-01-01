---
title: "05 · Embeddings and vector search: expert"
lang: en
track: dotnet-ai
kind: module
doc: expert
slug: 05-embeddings-and-vector-search
part: 2
tags: [dotnet, llm, embeddings, vector-search, vector-database]
versions: ".NET 11; Microsoft.Extensions.AI 11.1; Microsoft.Extensions.VectorData 11.1; CommunityToolkit.VectorData.InMemory 1.0"
status: draft
updated: 2027-01-01
---

# 05 · Embeddings and vector search: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~45 min

The file `MeaningGenerator.cs` is from the section ["Preparation"](basics.en.md#preparation).

## Reference

| Element | Purpose |
|---|---|
| `GenerateAsync(values)` | the vectors of a list of texts and `Usage` |
| `GenerateVectorAsync(value)` | one vector |
| `GenerateAndZipAsync(values)` | pairs "text — embedding" |
| `EmbeddingGenerationOptions.Dimensions` | shorten the vector if the model can |
| `Embedding<float>`, `Embedding<Half>`, `BinaryEmbedding` | 4 bytes, 2 bytes, 1 bit per number |
| `[VectorStoreKey]`, `[VectorStoreData]`, `[VectorStoreVector]` | the description of a record |
| `IsIndexed`, `IsFullTextIndexed` | for a filter and a search by words |
| `SearchAsync(value, top, options)` | the nearest records |
| `VectorSearchOptions`: `Filter`, `Skip`, `ScoreThreshold`, `IncludeVectors`, `VectorProperty` | search settings |
| `GetAsync(filter, top)` | a selection without a vector |
| `IKeywordHybridSearchable<T>` | hybrid search if the store can |

A record without attributes is described by a `VectorStoreCollectionDefinition` object:

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package CommunityToolkit.VectorData.InMemory@1.0.2
#:property PublishAot=false
#:include MeaningGenerator.cs
using CommunityToolkit.VectorData.InMemory;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.VectorData;

MeaningGenerator generator = new();
VectorStoreCollectionDefinition definition = new()
{
    Properties =
    [
        new VectorStoreKeyProperty("Id", typeof(string)),
        new VectorStoreDataProperty("Text", typeof(string)),
        new VectorStoreVectorProperty("Vector", typeof(ReadOnlyMemory<float>), dimensions: 4),
    ],
};
using InMemoryVectorStore store = new();
var collection = store.GetDynamicCollection("any", definition);
await collection.EnsureCollectionExistsAsync();
await collection.UpsertAsync(new Dictionary<string, object?>
{
    ["Id"] = "a", ["Text"] = "The courier is late", ["Vector"] = await generator.GenerateVectorAsync("The courier is late"),
});
await foreach (var found in collection.SearchAsync(await generator.GenerateVectorAsync("parcel"), 1))
    Console.WriteLine($"{found.Record["Id"]}: {found.Record["Text"]}");
```

```text
a: The courier is late
```

This is convenient if the set of fields is known only at run time or the class cannot be changed. Here the vector is passed ready, so the store needs no generator.

## Distance functions

```csharp
#:package System.Numerics.Tensors@11.0.1
using System.Numerics.Tensors;

float[] question = [1, 1];
(string Name, float[] Vector)[] texts = [("short, the same direction", [0.5f, 0.5f]), ("long, another direction", [6, 1])];

foreach (var (name, vector) in texts)
    Console.WriteLine($"{name,-26} cosine {TensorPrimitives.CosineSimilarity(question, vector):0.00}"
        + $"  dot {TensorPrimitives.Dot(question, vector):0.00}"
        + $"  distance {TensorPrimitives.Distance(question, vector):0.00}");

Console.WriteLine("after normalization to length 1");
foreach (var (name, vector) in texts)
{
    var unit = new float[2];
    TensorPrimitives.Divide(vector, TensorPrimitives.Norm(vector), unit);
    Console.WriteLine($"{name,-26} dot {TensorPrimitives.Dot(question, unit) / TensorPrimitives.Norm(question):0.00}");
}
```

```text
short, the same direction  cosine 1.00  dot 1.00  distance 0.71
long, another direction    cosine 0.81  dot 7.00  distance 5.00
after normalization to length 1
short, the same direction  dot 1.00
long, another direction    dot 0.81
```

The dot product rewards long vectors: the text with a distant direction won. After bringing to unit length the product equals the cosine and is calculated faster. Many models return already normalized vectors. The function of the store must match the one the model is designed for.

## Indexes

| Index | How it searches | The price |
|---|---|---|
| `Flat` | compares with all | exact but linear |
| `Hnsw` | a graph of close neighbors | memory, slow insertion |
| `IvfFlat` | only in the nearest groups | data is needed before building |
| `DiskAnn`, `QuantizedFlat` | compressed vectors, data on disk | a small loss of accuracy |

An approximate index may miss the right answer: its recall is checked by comparing with a full scan. A strict filter together with an approximate index may return fewer than `top` records.

The size is calculated in advance: a million vectors of 1536 `float` numbers is about 6 GB without an index; `Half` is half as much.

## Hybrid search

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include MeaningGenerator.cs
using System.Numerics.Tensors;
using Microsoft.Extensions.AI;

MeaningGenerator generator = new();
string[] docs =
[
    "Sencha SN-200: a tea leaf from Japan", "Puer PU-17: how to brew the leaf",
    "How to return tea", "The courier and the parcel",
];
var query = "how to brew PU-17";

var question = await generator.GenerateVectorAsync(query);
var vectors = await generator.GenerateAsync(docs);
var byMeaning = Enumerable.Range(0, docs.Length)
    .OrderByDescending(i => TensorPrimitives.CosineSimilarity(question.Span, vectors[i].Vector.Span)).ToList();
var byWords = Enumerable.Range(0, docs.Length)
    .OrderByDescending(i => query.Split(' ').Count(word => docs[i].Contains(word))).ToList();

const int k = 60;                                           // reciprocal rank fusion
var both = Enumerable.Range(0, docs.Length)
    .OrderByDescending(i => 1.0 / (k + byMeaning.IndexOf(i) + 1) + 1.0 / (k + byWords.IndexOf(i) + 1));
Console.WriteLine($"by meaning: {docs[byMeaning[0]]}");
Console.WriteLine($"by words:   {docs[byWords[0]]}");
Console.WriteLine($"together:   {docs[both.First()]}");
```

```text
by meaning: Sencha SN-200: a tea leaf from Japan
by words:   Puer PU-17: how to brew the leaf
together:   Puer PU-17: how to brew the leaf
```

A vector does not distinguish article numbers: sencha and puer have the same "meaning", and the first in order came out on top. The search by words found `PU-17`. **Reciprocal rank fusion** (RRF) adds up the places in two lists and not the scores: those have different scales. Stores with `HybridSearchAsync` do it themselves.

## Gotchas

- Negation hardly changes a vector: "there is delivery" and "there is no delivery" are close.
- Some models require different prefixes or modes for a document and for a query.
- A text that is too long is cut silently or rejected by the provider.
- A vector is not anonymous: the text is partly restored from it. Personal data is protected in it too.
- The in-memory store is more lenient than a real one: checks are written against the target database.
- The packages of the old Semantic Kernel connectors are built for the previous version of the abstractions and fail in a search with 11.x: `TypeLoadException`. They were replaced by the `CommunityToolkit.VectorData` packages.

## Interview questions

<details>
<summary>What is an embedding?</summary>


A vector of a fixed length where the closeness of directions reflects the closeness of meaning.


</details>

<details>
<summary>Why the cosine and not the Euclidean distance?</summary>


The cosine does not depend on the length of a vector. For normalized vectors the order of the results is the same.


</details>

<details>
<summary>What happens after changing the embedding model?</summary>


The old vectors become incomparable with the new ones. A full recalculation into a new collection is needed.


</details>

<details>
<summary>Why hybrid search?</summary>


Vectors catch the meaning, words catch names and article numbers. The ranks are combined.


</details>

<details>
<summary>Is HNSW exact?</summary>


No, it is approximate. Recall is measured and tuned at the expense of speed.


</details>

<details>
<summary>A filter before the search or after?</summary>


Before or during: after the search nothing may be left of the `top`.


</details>

<details>
<summary>When is a full scan enough?</summary>


Up to tens of thousands of vectors: milliseconds and no tuning.


</details>

<details>
<summary>How to choose a threshold?</summary>


Collect questions with a known answer and without one and look at the distribution of the scores.


</details>

<details>
<summary>How to measure the quality of a search?</summary>


The share of questions for which the right document got into the first k, and its mean reciprocal rank.


</details>

<details>
<summary>A separate vector database or PostgreSQL?</summary>


If the data is already in PostgreSQL and there are not hundreds of millions of vectors, PostgreSQL. One system, transactions, joins.


</details>

<details>
<summary>How to reduce the size?</summary>


Fewer dimensions, `Half` or binary vectors with a refinement by the full ones.


</details>

## Code review checklist

- One generator for documents and queries, its name is recorded.
- There is a filter by the owner in every search.
- The threshold is justified by a measurement.
- Vectors are calculated in batches, the unchanged is not recalculated.
- Deleting a document deletes the vector too.
- The number of dimensions and the distance function match the model.

## Related materials

- [Embeddings](../../../llm/modules/06-embeddings/overview.en.md)
- [PostgreSQL](../../../postgresql/overview.en.md)
- [Redis](../../../redis/overview.en.md)

## Sources

- [IEmbeddingGenerator](https://learn.microsoft.com/dotnet/ai/iembeddinggenerator)
- [Microsoft.Extensions.VectorData](https://learn.microsoft.com/dotnet/api/microsoft.extensions.vectordata)
- [Hybrid search](https://learn.microsoft.com/semantic-kernel/concepts/vector-store-connectors/hybrid-search)
