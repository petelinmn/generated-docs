---
title: "06 · Ответы по своим данным (RAG): базовая теория"
lang: ru
track: dotnet-ai
kind: module
doc: basics
slug: 06-rag
part: 2
tags: [dotnet, llm, rag, vector-search, chunking, citations]
versions: ".NET 11; Microsoft.Extensions.AI 11.1; CommunityToolkit.VectorData.InMemory 1.0; Microsoft.ML.Tokenizers 3.0"
status: draft
updated: 2027-01-01
---

# 06 · Ответы по своим данным (RAG): базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [эмбеддинги и поиск](../05-embeddings-and-vector-search/overview.ru.md), [RAG](../../../llm/modules/07-rag/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

На вопрос «можно ли вернуть открытую пачку» модель ответит уверенно — и, скорее всего, по правилам какого-то другого магазина. Правильный ответ лежит в документе, который умеет находить поиск из [модуля 05](../05-embeddings-and-vector-search/overview.ru.md). Осталось соединить их. После модуля читатель умеет:

- разбить документ на куски;
- найти куски по вопросу и передать их модели;
- показать покупателю, откуда взят ответ.

## Модель: экзамен с открытой книгой

Без книги студент вспоминает и иногда сочиняет. С открытой книгой он читает нужную страницу и отвечает по ней. Найти страницу — работа поиска, пересказать понятно — работа модели. Если открыта не та страница, не поможет и отличник.

```mermaid
flowchart TB
  subgraph before["заранее"]
    D["документы"] --> C["куски"] --> V[("векторы")]
  end
  subgraph ask["при вопросе"]
    Q["вопрос"] --> S["поиск"] --> P["куски + вопрос"] --> M["модель"] --> A["ответ [1]"]
  end
  V --> S
```

## Подготовка

Рядом с `app.cs` лежат три файла. Первые два — подставная модель из [модуля 01](../01-first-chat/overview.ru.md) и генератор векторов из модуля 05.

<details>
<summary>Файлы `FakeChatClient.cs` и `MeaningGenerator.cs`</summary>


`FakeChatClient.cs`:

```csharp
using System.Runtime.CompilerServices;
using Microsoft.Extensions.AI;

/// <summary>A model without a network: the answer is computed by your function.</summary>
public sealed class FakeChatClient(Func<IList<ChatMessage>, ChatOptions?, ChatMessage> reply) : IChatClient
{
    public Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
        Task.FromResult(new ChatResponse(reply([.. messages], options)));

    public async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null,
        [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var message = reply([.. messages], options);
        if (message.Text.Length == 0)                       // a tool call comes in one piece
        {
            yield return new ChatResponseUpdate(message.Role, message.Contents);
            yield break;
        }
        foreach (var word in message.Text.Split(' '))
        {
            await Task.Delay(1, cancellationToken);
            yield return new ChatResponseUpdate(ChatRole.Assistant, word + " ");
        }
    }

    public object? GetService(Type serviceType, object? serviceKey = null) =>
        serviceKey is null && serviceType.IsInstanceOfType(this) ? this : null;

    public void Dispose() { }
}
```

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


</details>

Третий прячет хранилище векторов за двумя методами: добавить тексты документа и найти подходящие.

`Knowledge.cs`:

```csharp
using CommunityToolkit.VectorData.InMemory;
using Microsoft.Extensions.VectorData;

public sealed class Chunk
{
    [VectorStoreKey] public string Id { get; set; } = "";
    [VectorStoreData] public string Source { get; set; } = "";
    [VectorStoreData] public string Text { get; set; } = "";
    [VectorStoreVector(4, DistanceFunction = DistanceFunction.CosineSimilarity)] public string Embedding => Text;
}

/// <summary>Pieces of the shop's documents with a search by meaning.</summary>
public sealed class Knowledge : IDisposable
{
    private readonly InMemoryVectorStore _store = new(new() { EmbeddingGenerator = new MeaningGenerator() });

    public async Task AddAsync(string source, params IEnumerable<string> texts)
    {
        var chunks = _store.GetCollection<string, Chunk>("chunks");
        await chunks.EnsureCollectionExistsAsync();
        await chunks.UpsertAsync(texts.Select((text, i) => new Chunk { Id = $"{source}#{i + 1}", Source = source, Text = text }));
    }

    public async Task<List<Chunk>> FindAsync(string question, int top = 2, double threshold = 0.75)
    {
        List<Chunk> found = [];
        await foreach (var result in _store.GetCollection<string, Chunk>("chunks")
            .SearchAsync(question, top, new() { ScoreThreshold = threshold }))
            found.Add(result.Record);
        return found;
    }

    public void Dispose() => _store.Dispose();
}
```

## Вопрос и ответ по источникам

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package CommunityToolkit.VectorData.InMemory@1.0.2
#:property PublishAot=false
#:include FakeChatClient.cs
#:include MeaningGenerator.cs
#:include Knowledge.cs
using Microsoft.Extensions.AI;
using IChatClient model = new FakeChatClient((messages, _) =>
{
    Console.WriteLine($"--- the model receives\n{messages[^1].Text}\n---");
    return new(ChatRole.Assistant, "You can return tea within 30 days [1].");
});
using Knowledge knowledge = new();
await knowledge.AddAsync("refund.md", "You can return tea within 30 days and get your money back.");
await knowledge.AddAsync("delivery.md", "The courier delivers a parcel in two days.");

var question = "How do I get my money back?";
List<Chunk> found = await knowledge.FindAsync(question);

var sources = string.Join("\n", found.Select((chunk, i) => $"[{i + 1}] {chunk.Text}"));
ChatResponse response = await model.GetResponseAsync(
[
    new(ChatRole.System, """
        Answer only from the sources. After every statement put the number of its source, like [1].
        If the sources have no answer, say that you do not know.
        """),
    new(ChatRole.User, $"<sources>\n{sources}\n</sources>\n\nQuestion: {question}"),
]);

Console.WriteLine(response.Text);
for (var i = 0; i < found.Count; i++)
    Console.WriteLine($"[{i + 1}] {found[i].Source}");
```

```text
--- the model receives
<sources>
[1] You can return tea within 30 days and get your money back.
</sources>

Question: How do I get my money back?
---
You can return tea within 30 days [1].
[1] refund.md
```

- Поиск нашёл один кусок: второй отсёк порог 0,75.
- Куски пронумерованы и лежат в тегах; вопрос — после них.
- Системное сообщение требует отвечать **только** по источникам и разрешает «не знаю». Без этого модель дополнит ответ из памяти.
- Номер `[1]` превращается в имя документа, и покупатель может его открыть.

Ответ подставной модели написан заранее. Настоящая построит его сама, но запрос к ней будет ровно такой.

## Разбиение документов

Целый документ одним вектором — плохая идея: смысл десяти тем усредняется. Слишком мелкий кусок теряет контекст.

```csharp
var document = """
    # Returns
    Tea may be returned within 30 days. The pack must be closed.
    # Delivery
    A courier delivers in two days. On holidays delivery takes longer. The courier calls in advance.
    """;

foreach (var chunk in Splitter.Split(document, maximum: 75))
    Console.WriteLine($"{chunk.Length,3} | {chunk}");

static class Splitter
{
    /// <summary>Cuts by headings, then by sentences; every piece starts with its heading.</summary>
    public static IEnumerable<string> Split(string markdown, int maximum)
    {
        foreach (var section in markdown.Split("# ", StringSplitOptions.RemoveEmptyEntries))
        {
            var lines = section.Split('\n', 2);
            var heading = lines[0].Trim();
            var piece = "";
            foreach (var sentence in lines[1].Split(". ", StringSplitOptions.RemoveEmptyEntries))
            {
                var text = sentence.Trim().TrimEnd('.') + ".";
                if (piece.Length > 0 && heading.Length + 2 + piece.Length + text.Length > maximum)
                {
                    yield return $"{heading}: {piece.Trim()}";
                    piece = "";
                }
                piece += text + " ";
            }
            yield return $"{heading}: {piece.Trim()}";
        }
    }
}
```

```text
 69 | Returns: Tea may be returned within 30 days. The pack must be closed.
 41 | Delivery: A courier delivers in two days.
 74 | Delivery: On holidays delivery takes longer. The courier calls in advance.
```

Документ делится по заголовкам, а длинный раздел — по предложениям. Заголовок повторяется в каждом куске: без него «On holidays delivery takes longer» ещё понятно, а «в течение 30 дней» — уже нет. На практике кусок — 200–800 токенов; точное число подбирают измерением.

## Когда использовать

**Подходит:**

- справка, правила, инструкции, база знаний поддержки;
- документы меняются чаще, чем можно обучать модель;
- ответу нужен источник.

**Не подходит, лучше взять другое:**

- вопрос к таблице: «сколько продали» → запрос SQL через инструмент;
- всё помещается в запрос → передать целиком, поиск не ошибётся;
- нужен стиль или формат → примеры в промпте.

| Способ дать знания | Обновление | Источник виден | Цена вопроса |
|---|---|---|---|
| весь текст в запросе | сразу | да | высокая |
| RAG | после пересчёта векторов | да | низкая |
| дообучение модели | дни | нет | низкая, но дорогая подготовка |

## Попробуйте сами

<details>
<summary>Спросите «Do you sell cups?». Что попадёт в источники?</summary>


Ничего: порог не пройден, и список пуст. Модель получит вопрос без источников; правильное поведение для этого случая — в [продвинутой теории](advanced.ru.md).


</details>

<details>
<summary>Поставьте `threshold: 0`. Что изменится в запросе?</summary>


Появится источник `[2]` о доставке. Лишний текст стоит денег и отвлекает модель.


</details>

<details>
<summary>Разбейте документ с `maximum: 200`. Сколько станет кусков?</summary>


Два: по одному на раздел.


</details>

## Ошибки новичка

- ❌ Разрезать текст каждые 500 символов → ✅ по разделам и предложениям.
- ❌ Двадцать кусков «на всякий случай» → ✅ несколько лучших.
- ❌ Править промпт, когда ответ неверен → ✅ сначала посмотреть, что нашёл поиск.
- ❌ Верить номеру источника → ✅ проверить, что такой кусок был.

## Итоги

- RAG: найти, положить в запрос, ответить по найденному.
- Куски — смысловые, с заголовком.
- Источники нумеруют и показывают.

**Дальше:** поиск по документам пригодится не только этому приложению. Как отдать его любому помощнику через общий протокол — [модуль 07](../07-mcp/overview.ru.md).

## Связанные материалы

- [RAG](../../../llm/modules/07-rag/overview.ru.md)
- [Управление контекстом](../../../llm/modules/12-context-engineering/overview.ru.md)
- [Оценка LLM](../../../llm/modules/10-evals/overview.ru.md)

## Источники

- [Retrieval-augmented generation (RAG)](https://learn.microsoft.com/dotnet/ai/conceptual/rag)
- [Data ingestion](https://learn.microsoft.com/dotnet/ai/conceptual/data-ingestion)
