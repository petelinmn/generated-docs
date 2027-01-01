---
title: "06 · Ответы по своим данным (RAG)"
lang: ru
track: dotnet-ai
kind: module
doc: overview
slug: 06-rag
part: 2
levels: [1, 2, 3, 4]
tags: [dotnet, llm, rag, vector-search, chunking, citations]
versions: ".NET 11; Microsoft.Extensions.AI 11.1; CommunityToolkit.VectorData.InMemory 1.0; Microsoft.ML.Tokenizers 3.0"
status: draft
updated: 2027-01-01
---

# 06 · Ответы по своим данным (RAG)

🌐 **Русский** · [English](overview.en.md)

> RAG (retrieval-augmented generation) — сначала найти подходящие куски документов, потом попросить модель ответить только по ним и назвать источники.

## Коротко

Модуль соединяет векторный поиск и языковую модель: помощник отвечает по правилам магазина, а не по памяти модели.

## Ключевые идеи

- Модель не знает ваших документов; нужные куски кладут в запрос.
- Документы заранее делят на куски: раздел или несколько предложений.
- Источники нумеруют, а ссылки в ответе проверяет код.
- Ничего не нашлось — честный отказ без вызова модели.
- Плохой ответ чаще начинается с плохого поиска: его измеряют отдельно.

## Минимальный пример

Нужны файлы `FakeChatClient.cs`, `MeaningGenerator.cs` и `Knowledge.cs` из раздела «Подготовка» [базовой теории](basics.ru.md).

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

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| ответы по большой справке | RAG |
| справка на десять страниц | положить целиком в запрос |
| живые данные: заказ, остаток | инструмент |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | поиск и ответ по найденному, разбиение документов, источники |
| [2. Продвинутая теория](advanced.ru.md) | честный отказ, проверяемые цитаты, вопрос с учётом диалога, поиск как инструмент |
| [3. Экспертная теория](expert.ru.md) | справочник, подсчёт токенов, переранжирование, оценка поиска, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn dotnet-ai 06-rag level 5` |
| 6. Тесты | пока не создан — `/learn dotnet-ai 06-rag level 6` |

## Связанные материалы

- [RAG](../../../llm/modules/07-rag/overview.ru.md)
- [Управление контекстом](../../../llm/modules/12-context-engineering/overview.ru.md)
- [Оценка LLM](../../../llm/modules/10-evals/overview.ru.md)
