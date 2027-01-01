---
title: "Упражнения: 05 · Эмбеддинги и векторный поиск"
lang: ru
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

# Упражнения: 05 · Эмбеддинги и векторный поиск

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Файл `MeaningGenerator.cs` — из раздела [«Подготовка»](basics.ru.md#подготовка).

## 1. Повторяющиеся вопросы

**Задача:** найдите среди вопросов пары с близостью выше 0,95.

<details>
<summary>Подсказка</summary>


Сравните каждую пару один раз.


</details>

<details>
<summary>Решение</summary>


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

## 2. Тема по ближайшему примеру

**Задача:** определите тему письма по самому похожему размеченному примеру. Если близость ниже 0,65 — передайте письмо сотруднику.

<details>
<summary>Подсказка</summary>


Языковая модель не нужна: хватит вектора письма и векторов примеров.


</details>

<details>
<summary>Решение</summary>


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

Такая классификация дешевле вызова языковой модели и не выдумывает тем.


</details>

## 3. Только свои письма

**Задача:** покупатель ищет по своим письмам. Докажите двумя запросами, что чужие не видны.

<details>
<summary>Подсказка</summary>


`Filter` с именем покупателя.


</details>

<details>
<summary>Решение</summary>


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

## 4. Поиск без хранилища

**Задача:** найдите три ближайших вектора среди 20 000 по 768 чисел полным перебором. Сколько памяти занимают векторы и укладывается ли поиск в 0,1 с?

<details>
<summary>Подсказка</summary>


Нормируйте векторы, тогда хватит `Dot`; три лучших держит `PriorityQueue`.


</details>

<details>
<summary>Решение</summary>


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

`TensorPrimitives` использует векторные команды процессора. Для такого объёма отдельная база не нужна.


</details>
