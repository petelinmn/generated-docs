---
title: "05 · Эмбеддинги и векторный поиск"
lang: ru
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

# 05 · Эмбеддинги и векторный поиск

🌐 **Русский** · [English](overview.en.md)

> Эмбеддинг — вектор чисел, выражающий смысл текста. Близкие по смыслу тексты получают близкие векторы, и поиск находит нужное без совпадения слов.

## Коротко

Модуль о том, как получить векторы через `IEmbeddingGenerator`, сравнить их и хранить в векторном хранилище.

## Ключевые идеи

- Генератор превращает текст в вектор фиксированной длины.
- Близость измеряют косинусом угла: 1 — одно направление, 0 — ничего общего.
- `VectorStoreCollection` хранит записи с векторами и ищет ближайшие.
- Фильтр сужает поиск до нужных записей: покупатель, страна, язык.
- Векторы разных моделей несравнимы: сменили модель — пересчитайте всё.

## Минимальный пример

Нужен файл `MeaningGenerator.cs` из раздела «Подготовка» [базовой теории](basics.ru.md).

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

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| поиск по смыслу, похожие вопросы | эмбеддинги |
| артикул, номер, точное имя | обычный индекс |
| и то и другое | гибридный поиск |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | `IEmbeddingGenerator`, близость, хранилище векторов |
| [2. Продвинутая теория](advanced.ru.md) | фильтры и порог, пакеты и кэш, обновление, выбор хранилища |
| [3. Экспертная теория](expert.ru.md) | справочник, функции расстояния, индексы, гибридный поиск, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn dotnet-ai 05-embeddings-and-vector-search level 5` |
| 6. Тесты | пока не создан — `/learn dotnet-ai 05-embeddings-and-vector-search level 6` |

## Связанные материалы

- [Эмбеддинги](../../../llm/modules/06-embeddings/overview.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)
- [Redis](../../../redis/overview.ru.md)
