---
title: "06 · Ответы по своим данным (RAG): продвинутая теория"
lang: ru
track: dotnet-ai
kind: module
doc: advanced
slug: 06-rag
part: 2
tags: [dotnet, llm, rag, vector-search, chunking, citations]
versions: ".NET 11; Microsoft.Extensions.AI 11.1; CommunityToolkit.VectorData.InMemory 1.0; Microsoft.ML.Tokenizers 3.0"
status: draft
updated: 2027-01-01
---

# 06 · Ответы по своим данным (RAG): продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

Файлы `FakeChatClient.cs`, `MeaningGenerator.cs` и `Knowledge.cs` — из раздела [«Подготовка»](basics.ru.md#подготовка).

## Честное «не знаю»

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package CommunityToolkit.VectorData.InMemory@1.0.2
#:property PublishAot=false
#:include FakeChatClient.cs
#:include MeaningGenerator.cs
#:include Knowledge.cs
using Microsoft.Extensions.AI;
using IChatClient model = new FakeChatClient((_, _) => new(ChatRole.Assistant, "the model has answered"));
using Knowledge knowledge = new();
await knowledge.AddAsync("delivery.md", "The courier delivers a parcel in two days.");

foreach (var question in new[] { "When will the parcel arrive?", "Do you sell cups?" })
{
    var found = await knowledge.FindAsync(question);
    Console.WriteLine($"{question} -> {(found.Count == 0
        ? "I do not know. Shall I call an employee?"
        : await model.GetResponseAsync(question))}");
}
```

```text
When will the parcel arrive? -> the model has answered
Do you sell cups? -> I do not know. Shall I call an employee?
```

Если поиск ничего не дал, модель не вызывают: она не может ответить по пустоте, зато может сочинить. Это и дешевле, и надёжнее просьбы в промпте. Вопросы без ответа записывают — так видно, какого документа не хватает.

## Проверяемые цитаты

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package CommunityToolkit.VectorData.InMemory@1.0.2
#:property PublishAot=false
#:include FakeChatClient.cs
#:include MeaningGenerator.cs
#:include Knowledge.cs
using Microsoft.Extensions.AI;
using IChatClient model = new FakeChatClient((_, _) => new(ChatRole.Assistant, """
    {"text":"Tea is returned within 30 days, delivery is free.",
     "citations":[{"id":"refund.md#1","quote":"return tea within 30 days"},
                  {"id":"delivery.md#1","quote":"delivery is free"}]}
    """));
using Knowledge knowledge = new();
await knowledge.AddAsync("refund.md", "You can return tea within 30 days and get your money back.");
await knowledge.AddAsync("delivery.md", "The courier delivers a parcel in two days.");

var found = await knowledge.FindAsync("Is it possible to return the tea, and is the delivery free?", threshold: 0);
var answer = (await model.GetResponseAsync<Answer>("...")).Result;
foreach (var citation in answer.Citations)
{
    var source = found.Find(chunk => chunk.Id == citation.Id);
    var real = source?.Text.Contains(citation.Quote, StringComparison.OrdinalIgnoreCase) ?? false;
    Console.WriteLine($"{(real ? "confirmed" : "INVENTED "),-9} {citation.Id}: '{citation.Quote}'");
}

record Answer(string Text, Citation[] Citations);
record Citation(string Id, string Quote);
```

```text
confirmed refund.md#1: 'return tea within 30 days'
INVENTED  delivery.md#1: 'delivery is free'
```

Модель возвращает идентификатор куска и дословную цитату; код проверяет, что цитата там есть. Выдуманное утверждение о бесплатной доставке поймано. Сравнение дословное: модель могла изменить регистр или пробелы, поэтому перед сравнением их приводят к одному виду.

## Вопрос из диалога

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
    new(ChatRole.Assistant, "How long does the courier delivery of a parcel take?"));
using Knowledge knowledge = new();
await knowledge.AddAsync("delivery.md", "The courier delivers a parcel in two days.");

List<ChatMessage> history =
[
    new(ChatRole.User, "Do you have courier delivery?"), new(ChatRole.Assistant, "Yes, we do."),
    new(ChatRole.User, "And how long does it take?"),
];
Console.WriteLine($"as it is:  {(await knowledge.FindAsync(history[^1].Text)).Count} found");

var standalone = await model.GetResponseAsync(
[
    .. history,
    new(ChatRole.User, "Rewrite my last question so that it is clear without the dialog. Return only the question."),
]);
Console.WriteLine($"rewritten: {(await knowledge.FindAsync(standalone.Text)).Count} found: {standalone.Text}");
```

```text
as it is:  0 found
rewritten: 1 found: How long does the courier delivery of a parcel take?
```

«And how long does it take?» не содержит предмета, и поиск пуст. Дешёвая модель переписывает вопрос самостоятельным, и только он идёт в поиск. В ответ модели передают обычную историю.

## Поиск как инструмент

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package CommunityToolkit.VectorData.InMemory@1.0.2
#:property PublishAot=false
#:include FakeChatClient.cs
#:include MeaningGenerator.cs
#:include Knowledge.cs
using Microsoft.Extensions.AI;
using System.ComponentModel;

using Knowledge knowledge = new();
await knowledge.AddAsync("refund.md", "You can return tea within 30 days and get your money back.");
await knowledge.AddAsync("delivery.md", "The courier delivers a parcel in two days.");

Queue<string> queries = new(["return the money", "courier for the parcel"]);
using IChatClient client = new FakeChatClient((messages, _) => queries.TryDequeue(out var query)
        ? new(ChatRole.Assistant, [new FunctionCallContent(query, "search_docs", new Dictionary<string, object?> { ["query"] = query })])
        : new(ChatRole.Assistant, "Return the tea within 30 days, a courier will take the parcel."))
    .AsBuilder().UseFunctionInvocation().Build();

[Description("Searches the rules of the shop; call it several times with different queries if needed")]
async Task<object> SearchDocs([Description("A short query in English")] string query)
{
    var found = await knowledge.FindAsync(query, top: 1);
    Console.WriteLine($"  search '{query}': {string.Join(", ", found.Select(c => c.Id))}");
    return found.Select(c => new { c.Id, c.Text });
}

Console.WriteLine(await client.GetResponseAsync("How do I return the tea, and who will take it?",
    new() { Tools = [AIFunctionFactory.Create(SearchDocs, "search_docs")] }));
```

```text
  search 'return the money': refund.md#1
  search 'courier for the parcel': delivery.md#1
Return the tea within 30 days, a courier will take the parcel.
```

Здесь модель сама решает, искать ли, что искать и сколько раз. Подходит для сложных вопросов из нескольких частей.

| | Поиск до модели | Поиск инструментом |
|---|---|---|
| вызовов модели | один | два и больше |
| лишний поиск | всегда | по необходимости |
| составной вопрос | слабо | хорошо |
| предсказуемость | высокая | ниже |

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| нет фильтра прав | сотрудничьи инструкции покупателю | права — поле куска и фильтр |
| старая версия документа в базе | два противоречивых ответа | удалять вместе с заменой |
| таблица разрезана построчно | числа без заголовков | повторять шапку |
| инструкции внутри документа исполняются | чужой текст управляет моделью | «это данные», проверка результата |

## Связанные материалы

- [RAG](../../../llm/modules/07-rag/overview.ru.md)
- [Управление контекстом](../../../llm/modules/12-context-engineering/overview.ru.md)
- [Оценка LLM](../../../llm/modules/10-evals/overview.ru.md)

## Источники

- [Implement RAG using vector search in a .NET app](https://learn.microsoft.com/dotnet/ai/vector-stores/tutorial-vector-search)
- [Process custom data for AI (data ingestion)](https://learn.microsoft.com/dotnet/ai/conceptual/data-ingestion)
