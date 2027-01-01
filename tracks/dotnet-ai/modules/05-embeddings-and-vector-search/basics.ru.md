---
title: "05 · Эмбеддинги и векторный поиск: базовая теория"
lang: ru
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

# 05 · Эмбеддинги и векторный поиск: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [конвейер и контейнер](../04-pipeline-and-di/overview.ru.md), [что такое эмбеддинги](../../../llm/modules/06-embeddings/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

Правила магазина записаны в десятках документов. Покупатель пишет «хочу вернуть деньги», а в документе сказано «возврат товара в течение 30 дней»: общих слов почти нет, и поиск по словам промахнётся. Нужен поиск по смыслу. После модуля читатель умеет:

- превращать тексты в векторы;
- сравнивать их;
- хранить записи в векторном хранилище и находить ближайшие.

## Модель: карта смыслов

Представьте карту города, где рядом стоят не соседние дома, а похожие мысли: «где посылка» и «курьер опаздывает» — на одной улице, «верните деньги» — в другом районе. **Эмбеддинг** (embedding) — координаты текста на такой карте. Координат не две, а сотни или тысячи, и придумала карту модель при обучении.

```mermaid
flowchart LR
  D["документы"] --> G["генератор"] --> V[("векторы")]
  Q["вопрос"] --> G2["тот же генератор"] --> S["ближайшие"]
  V --> S
```

Документы превращают в векторы заранее, вопрос — в момент поиска.

## Подготовка

Настоящая модель эмбеддингов требует сети или загрузки. В примерах её заменяет класс с четырьмя «смыслами»: доставка, возврат, чай, оплата. Каждое число вектора — сколько слов этого смысла в тексте. Файл `MeaningGenerator.cs` лежит рядом с `app.cs`:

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

Настоящая модель понимает синонимы и порядок слов, а её числа не имеют понятных названий. Но код поиска с ней тот же.

## Векторы и близость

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

- `GenerateAsync` принимает сразу много текстов и возвращает векторы в том же порядке.
- В первых двух векторах велико первое число — доставка. Общих слов у этих текстов нет.
- **Косинусная близость** сравнивает направления: 1,00 — одно и то же, 0,10 — почти ничего общего. Длина текста на направление почти не влияет.

## Хранилище

Сравнивать вопрос со всеми векторами вручную не нужно — этим занято хранилище.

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

- Атрибуты описывают запись: ключ, данные, вектор и число измерений. Оно обязано совпасть с моделью.
- Свойство `Embedding` имеет тип `string`: хранилище само вызывает генератор при записи и при поиске.
- `UpsertAsync` добавляет запись или заменяет запись с тем же ключом.
- Первым найден документ о возврате, хотя слов «I want» и «money» в нём нет.
- `top` — сколько результатов вернуть. Хранилище вернёт их, даже если подходящего нет: посмотрите на оценку второго.

`InMemoryVectorStore` держит данные в памяти и теряет их при остановке. Для работы меняют пакет и строку создания, а класс записи и поиск остаются.

## Когда использовать

**Подходит:**

- поиск по справке, письмам, описаниям товаров;
- похожие вопросы и дубликаты;
- отбор текстов для ответа модели — [модуль 06](../06-rag/overview.ru.md).

**Не подходит, лучше взять другое:**

- номер заказа, артикул, фамилия → обычный индекс базы;
- «сколько заказов за март» → SQL;
- десяток коротких документов → положить их в запрос целиком.

| Поиск | Находит синонимы | Находит артикулы | Объясним |
|---|---|---|---|
| `LIKE`, равенство | нет | да | да |
| полнотекстовый | формы слов | да | да |
| векторный | да | плохо | нет |
| гибридный | да | да | частично |

## Попробуйте сами

<details>
<summary>Спросите в последнем примере «Good morning». Что вернёт поиск?</summary>


Два документа с оценками около 0,72 и 0,57: ближайшие есть всегда. Отсекать лишнее должен порог — [продвинутая теория](advanced.ru.md).


</details>

<details>
<summary>Укажите `dimensions: 5`. Что произойдёт?</summary>


Запись попадёт в хранилище другой длины, чем обещано. Хранилище в памяти может этого не проверить, настоящая база вернёт ошибку.


</details>

<details>
<summary>Замените `Embedding => Text` на `Embedding => $"{Topic}: {Text}"`. Зачем это делают?</summary>


Название темы добавляет смысла короткому тексту. Часто в вектор кладут заголовок и раздел документа.


</details>

## Ошибки новичка

- ❌ Документы одной моделью, вопрос — другой → ✅ один генератор.
- ❌ Считать оценку вероятностью → ✅ это мера сходства, её порог подбирают на примерах.
- ❌ Вызывать генератор на каждый документ отдельно → ✅ пакетами.
- ❌ Искать артикул по вектору → ✅ точный поиск или гибридный.

## Итоги

- Эмбеддинг — координаты смысла, близость — косинус угла.
- Хранилище само превращает текст в вектор и ищет ближайшие.
- Ближайшее не всегда означает подходящее.

**Дальше:** нужный документ найден. Как дать его модели, чтобы она ответила по правилам магазина и назвала источник, — [модуль 06](../06-rag/overview.ru.md).

## Связанные материалы

- [Эмбеддинги](../../../llm/modules/06-embeddings/overview.ru.md)
- [PostgreSQL](../../../postgresql/overview.ru.md)
- [Redis](../../../redis/overview.ru.md)

## Источники

- [Embeddings in .NET](https://learn.microsoft.com/dotnet/ai/conceptual/embeddings)
- [Vector databases for .NET AI apps](https://learn.microsoft.com/dotnet/ai/vector-stores/overview)
