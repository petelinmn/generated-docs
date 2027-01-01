---
title: "05 · Эмбеддинги и векторный поиск: продвинутая теория"
lang: ru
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

# 05 · Эмбеддинги и векторный поиск: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

Файл `MeaningGenerator.cs` — из раздела [«Подготовка»](basics.ru.md#подготовка).

## Фильтр и порог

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

Фильтр — выражение C#, которое хранилище переводит в свой запрос; поле помечают `IsIndexed`. Он обязателен там, где данные разных покупателей лежат вместе: сходство не знает о правах. `ScoreThreshold` отсекает далёкое — третий запрос вернул только доставку.

Порог подбирают на своих вопросах: у каждой модели оценки распределены по-своему, и 0,7 здесь ничего не значит там. Направление сравнения зависит от функции: для сходства порог — минимум, для расстояния — максимум.

## Пакеты и кэш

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

Поставщик ограничивает число текстов и токенов в запросе, поэтому каталог делят на части. Конвейер из [модуля 04](../04-pipeline-and-di/overview.ru.md) есть и у генераторов: повторный пакет взят из кэша, и счётчик не вырос. Кэш хранит каждый текст отдельно, так что совпадать целому пакету не нужно.

## Обновление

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

Хеш текста решает, нужно ли пересчитывать вектор: при второй синхронизации к модели ушёл один текст из двух. Удалённые страницы убирают, иначе помощник будет ссылаться на старую распродажу.

При смене модели пересчитывают всё: создают вторую коллекцию, заполняют, переключают чтение и удаляют первую. Имя модели хранят в названии коллекции: `faq-v2`.

## Какое хранилище

| Хранилище | Когда |
|---|---|
| в памяти | разработка, несколько тысяч записей, заполняется при старте |
| PostgreSQL с pgvector, SQL Server | база уже есть, нужны транзакции и соединения таблиц |
| Redis | уже используется, нужна скорость |
| Qdrant, Weaviate, Azure AI Search | миллионы векторов, сложные фильтры, гибридный поиск |

Пакеты `CommunityToolkit.VectorData.*` дают одинаковый код для всех. Начинать с отдельной векторной базы обычно незачем: лишняя система — лишняя синхронизация.

> ⚠️ Проверить: серверные хранилища здесь не запускались; поддержку фильтров, порога и типов ключей смотрите в документации конкретного пакета.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| нет фильтра по владельцу | чужие данные в ответе | фильтр из входа в систему |
| фильтр после поиска в C# | из пяти найденных остался ноль | `Filter` в запросе |
| длинный документ одним вектором | смысл усреднён, ничего не находится | разбиение, модуль 06 |
| новая модель поверх старых векторов | случайные результаты | новая коллекция |

## Связанные материалы

- [Эмбеддинги](../../../llm/modules/06-embeddings/overview.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)
- [Redis](../../../redis/overview.ru.md)

## Источники

- [Use vector stores in .NET AI apps](https://learn.microsoft.com/dotnet/ai/vector-stores/how-to/use-vector-stores)
- [Build a .NET AI vector search app](https://learn.microsoft.com/dotnet/ai/vector-stores/how-to/build-vector-search-app)
