---
title: "Exercises: 05 · Embeddings and vector search"
lang: en
track: dotnet-ai
kind: module
doc: exercises
slug: 05-embeddings-and-vector-search
part: 2
tags: [dotnet, llm, embeddings, vector-search, vector-database]
versions: ".NET 11; Microsoft.Extensions.AI 11.1; Microsoft.Extensions.VectorData 11.1; CommunityToolkit.VectorData.InMemory 1.0"
status: draft
updated: 2027-01-01
---

# Exercises: 05 · Embeddings and vector search

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers. The file `MeaningGenerator.cs` is from the section ["Preparation"](basics.en.md#preparation).

## 1. Repeated questions

**Task:** find the pairs of questions with a similarity above 0.95.

<details>
<summary>Hint</summary>


Compare every pair once.


</details>

<details>
<summary>Solution</summary>


`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include MeaningGenerator.cs
using System.Numerics.Tensors;
using Microsoft.Extensions.AI;

MeaningGenerator generator = new();
string[] questions = ["Where is my parcel?", "How do I pay by card?", "The courier is late", "I want a refund"];
var pairs = await generator.GenerateAndZipAsync(questions);
for (var i = 0; i < pairs.Length; i++)
    for (var j = i + 1; j < pairs.Length; j++)
        if (TensorPrimitives.CosineSimilarity(pairs[i].Embedding.Vector.Span, pairs[j].Embedding.Vector.Span) > 0.95f)
            Console.WriteLine($"'{pairs[i].Value}' ~ '{pairs[j].Value}'");
```

```text
'Where is my parcel?' ~ 'The courier is late'
```


</details>

## 2. A topic by the nearest example

**Task:** determine the topic of a letter by the most similar labeled example. If the similarity is below 0.65, pass the letter to an employee.

<details>
<summary>Hint</summary>


A language model is not needed: the vector of the letter and the vectors of the examples are enough.


</details>

<details>
<summary>Solution</summary>


`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include MeaningGenerator.cs
using System.Numerics.Tensors;
using Microsoft.Extensions.AI;

MeaningGenerator generator = new();
(string Topic, string Example)[] examples =
[
    ("delivery", "Where is my parcel?"), ("delivery", "The courier is late"),
    ("refund", "I want my money back"), ("payment", "Can I pay by card?"),
];
var known = await generator.GenerateAsync(examples.Select(e => e.Example));

foreach (var letter in new[] { "When will the tea be delivered?", "Return the money", "Good morning" })
{
    var vector = await generator.GenerateVectorAsync(letter);
    var best = known.Select((e, i) => (examples[i].Topic, Score: TensorPrimitives.CosineSimilarity(vector.Span, e.Vector.Span)))
        .MaxBy(x => x.Score);
    Console.WriteLine($"{letter} -> {(best.Score >= 0.65f ? best.Topic : "ask an employee")} ({best.Score:0.00})");
}
```

```text
When will the tea be delivered? -> delivery (0.77)
Return the money -> refund (1.00)
Good morning -> ask an employee (0.63)
```

Such a classification is cheaper than a call of a language model and does not invent topics.


</details>

## 3. Only one's own letters

**Task:** a customer searches their own letters. Prove with two queries that the others are not visible.

<details>
<summary>Hint</summary>


`Filter` with the customer's name.


</details>

<details>
<summary>Solution</summary>


`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package CommunityToolkit.VectorData.InMemory@1.0.2
#:property PublishAot=false
#:include MeaningGenerator.cs
using CommunityToolkit.VectorData.InMemory;
using Microsoft.Extensions.VectorData;

using InMemoryVectorStore store = new(new() { EmbeddingGenerator = new MeaningGenerator() });
var letters = store.GetCollection<int, Letter>("letters");
await letters.EnsureCollectionExistsAsync();
await letters.UpsertAsync(
[
    new() { Id = 1, Customer = "anna", Text = "Where is my parcel?" },
    new() { Id = 2, Customer = "boris", Text = "The courier is late, the parcel is lost" },
]);
foreach (var customer in new[] { "anna", "boris" })
    await foreach (var found in letters.SearchAsync("parcel", 5, new() { Filter = l => l.Customer == customer }))
        Console.WriteLine($"{customer}: {found.Record.Text}");

public sealed class Letter
{
    [VectorStoreKey] public int Id { get; set; }
    [VectorStoreData(IsIndexed = true)] public string Customer { get; set; } = "";
    [VectorStoreData] public string Text { get; set; } = "";
    [VectorStoreVector(4)] public string Embedding => Text;
}
```

```text
anna: Where is my parcel?
boris: The courier is late, the parcel is lost
```


</details>

## 4. A search without a store

**Task:** find the three nearest vectors among 20,000 of 768 numbers with a full scan. How much memory do the vectors take, and does the search fit into 0.1 s?

<details>
<summary>Hint</summary>


Normalize the vectors, then `Dot` is enough; `PriorityQueue` keeps the best three.


</details>

<details>
<summary>Solution</summary>


```csharp
#:package System.Numerics.Tensors@11.0.1
using System.Diagnostics;
using System.Numerics.Tensors;

const int count = 20_000, size = 768;
Random random = new(1);
var vectors = Enumerable.Range(0, count).Select(_ => Unit(random)).ToArray();
var question = vectors[12_345];

var start = Stopwatch.GetTimestamp();
PriorityQueue<int, float> best = new();
for (var i = 0; i < count; i++)
{
    best.Enqueue(i, TensorPrimitives.Dot(question, vectors[i]));
    if (best.Count > 3) best.Dequeue();                     // drop the worst of four
}
var time = Stopwatch.GetElapsedTime(start);
Console.WriteLine($"found itself: {best.UnorderedItems.Any(x => x.Element == 12_345)}");
Console.WriteLine($"memory: {count * size * sizeof(float) / 1_000_000} MB, faster than 0.1 s: {time.TotalSeconds < 0.1}");

static float[] Unit(Random random)
{
    var v = Enumerable.Range(0, size).Select(_ => (float)(random.NextDouble() - 0.5)).ToArray();
    TensorPrimitives.Divide(v, TensorPrimitives.Norm(v), v);
    return v;
}
```

```text
found itself: True
memory: 61 MB, faster than 0.1 s: True
```

`TensorPrimitives` uses the vector instructions of the processor. For such a volume no separate database is needed.


</details>
