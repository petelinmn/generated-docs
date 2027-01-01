---
title: "05 · Эмбеддинги и векторный поиск: экспертная теория"
lang: ru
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

# 05 · Эмбеддинги и векторный поиск: экспертная теория

🌐 **Русский** · [English](expert.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · [2. Продвинутая](advanced.ru.md) · **3. Экспертная** · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [продвинутая теория](advanced.ru.md) · **Время:** ~45 мин

Файл `MeaningGenerator.cs` — из раздела [«Подготовка»](basics.ru.md#подготовка).

## Справочник

| Элемент | Назначение |
|---|---|
| `GenerateAsync(values)` | векторы списка текстов и `Usage` |
| `GenerateVectorAsync(value)` | один вектор |
| `GenerateAndZipAsync(values)` | пары «текст — эмбеддинг» |
| `EmbeddingGenerationOptions.Dimensions` | укоротить вектор, если модель это умеет |
| `Embedding<float>`, `Embedding<Half>`, `BinaryEmbedding` | 4 байта, 2 байта, 1 бит на число |
| `[VectorStoreKey]`, `[VectorStoreData]`, `[VectorStoreVector]` | описание записи |
| `IsIndexed`, `IsFullTextIndexed` | для фильтра и поиска по словам |
| `SearchAsync(value, top, options)` | ближайшие записи |
| `VectorSearchOptions`: `Filter`, `Skip`, `ScoreThreshold`, `IncludeVectors`, `VectorProperty` | настройки поиска |
| `GetAsync(filter, top)` | выборка без вектора |
| `IKeywordHybridSearchable<T>` | гибридный поиск, если хранилище умеет |

Запись без атрибутов описывают объектом `VectorStoreCollectionDefinition`:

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

Это удобно, если состав полей известен только при запуске или класс нельзя менять. Здесь вектор передан готовым, поэтому генератор хранилищу не нужен.

## Функции расстояния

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

Скалярное произведение поощряет длинные векторы: далёкий по направлению текст победил. После приведения к единичной длине произведение равно косинусу и считается быстрее. Многие модели отдают уже нормированные векторы. Функция хранилища должна совпадать с той, на которую рассчитана модель.

## Индексы

| Индекс | Как ищет | Плата |
|---|---|---|
| `Flat` | сравнивает со всеми | точно, но линейно |
| `Hnsw` | граф близких соседей | память, долгая вставка |
| `IvfFlat` | только в ближайших группах | нужны данные до построения |
| `DiskAnn`, `QuantizedFlat` | сжатые векторы, данные на диске | небольшая потеря точности |

Приближённый индекс может пропустить верный ответ: его полноту проверяют сравнением с полным перебором. Жёсткий фильтр вместе с приближённым индексом способен вернуть меньше `top` записей.

Размер считают заранее: миллион векторов по 1536 чисел `float` — около 6 ГБ без индекса; `Half` — вдвое меньше.

## Гибридный поиск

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

Вектор не различает артикулы: у сенчи и пуэра одинаковый «смысл», и сверху оказался первый по порядку. Поиск по словам нашёл `PU-17`. **Слияние рангов** (reciprocal rank fusion, RRF) складывает места в двух списках, а не оценки: у них разный масштаб. Хранилища с `HybridSearchAsync` делают это сами.

## Подвохи

- Отрицание почти не меняет вектор: «доставка есть» и «доставки нет» близки.
- Некоторые модели требуют разных приставок или режимов для документа и для запроса.
- Слишком длинный текст поставщик обрезает молча или отвергает.
- Вектор не анонимен: по нему частично восстанавливают текст. Персональные данные защищают и в нём.
- Хранилище в памяти ведёт себя мягче настоящего: проверки пишут на целевой базе.
- Пакеты старых коннекторов Semantic Kernel собраны под прежнюю версию абстракций и с 11.x падают при поиске: `TypeLoadException`. Их сменили пакеты `CommunityToolkit.VectorData`.

## Вопросы с собеседований

<details>
<summary>Что такое эмбеддинг?</summary>


Вектор фиксированной длины, где близость направлений отражает близость смысла.


</details>

<details>
<summary>Почему косинус, а не евклидово расстояние?</summary>


Косинус не зависит от длины вектора. Для нормированных векторов порядок результатов одинаков.


</details>

<details>
<summary>Что будет после смены модели эмбеддингов?</summary>


Старые векторы станут несравнимыми с новыми. Нужен полный пересчёт в новую коллекцию.


</details>

<details>
<summary>Зачем гибридный поиск?</summary>


Векторы ловят смысл, слова — имена и артикулы. Ранги объединяют.


</details>

<details>
<summary>Точен ли HNSW?</summary>


Нет, он приближённый. Полноту измеряют и настраивают за счёт скорости.


</details>

<details>
<summary>Фильтр до поиска или после?</summary>


До или во время: после поиска из `top` может не остаться ничего.


</details>

<details>
<summary>Когда хватит полного перебора?</summary>


До десятков тысяч векторов: миллисекунды и никакой настройки.


</details>

<details>
<summary>Как выбрать порог?</summary>


Собрать вопросы с известным ответом и без ответа, посмотреть распределение оценок.


</details>

<details>
<summary>Как измерить качество поиска?</summary>


Доля вопросов, у которых верный документ попал в первые k, и его средний обратный ранг.


</details>

<details>
<summary>Отдельная векторная база или PostgreSQL?</summary>


Если данные уже в PostgreSQL и векторов не сотни миллионов — он. Одна система, транзакции, соединения.


</details>

<details>
<summary>Как уменьшить объём?</summary>


Меньше измерений, `Half` или двоичные векторы с уточнением по полным.


</details>

## Чек-лист code review

- Генератор один для документов и запросов, его имя записано.
- Фильтр по владельцу есть в каждом поиске.
- Порог обоснован измерением.
- Векторы считаются пакетами, неизменённое не пересчитывается.
- Удаление документа удаляет и вектор.
- Число измерений и функция расстояния совпадают с моделью.

## Связанные материалы

- [Эмбеддинги](../../../llm/modules/06-embeddings/overview.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)
- [Redis](../../../redis/overview.ru.md)

## Источники

- [IEmbeddingGenerator](https://learn.microsoft.com/dotnet/ai/iembeddinggenerator)
- [Microsoft.Extensions.VectorData](https://learn.microsoft.com/dotnet/api/microsoft.extensions.vectordata)
- [Hybrid search](https://learn.microsoft.com/semantic-kernel/concepts/vector-store-connectors/hybrid-search)
