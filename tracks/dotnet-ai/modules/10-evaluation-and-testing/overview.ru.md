---
title: "10 · Оценка и тесты"
lang: ru
track: dotnet-ai
kind: module
doc: overview
slug: 10-evaluation-and-testing
part: 3
levels: [1, 2, 3, 4]
tags: [dotnet, llm, evals, testing, xunit, llm-judge]
versions: ".NET 11; Microsoft.Extensions.AI.Evaluation 11.1; xUnit 4.0; Microsoft.Agents.AI 1.29"
status: draft
updated: 2027-01-01
---

# 10 · Оценка и тесты

🌐 **Русский** · [English](overview.en.md)

> Код вокруг модели проверяют обычными тестами с подставной моделью, а саму модель — измерением на наборе примеров: не «прошёл или нет», а «сколько верных и не стало ли хуже».

## Коротко

Модуль о том, как узнать, что помощник работает, и заметить, когда правка промпта или смена модели его испортила.

## Ключевые идеи

- Тест проверяет правила программы; модель в нём подставная.
- Оценка (evaluation) измеряет ответы настоящей модели на наборе примеров.
- Метрика кодом дешевле и надёжнее; модель-судья нужна там, где код бессилен.
- Поиск и ответ измеряют отдельно.
- Малый набор шумит: разница в один пример ничего не значит.

## Минимальный пример

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;
Example[] examples =
[
    new("Where is my parcel?", "delivery"),
    new("The courier did not come", "delivery"),
    new("I want my money back", "refund"),
    new("The tea is mouldy, what do I do?", "refund"),
    new("Do you have green tea?", "catalog"),
];
string[] prompts =
[
    "Topic: delivery, refund or catalog.",
    "Topic: delivery, refund or catalog. Complaints about quality are refund.",
];
// A stand-in for a real model: it follows the rule about quality only if the prompt contains it.
using var model = new FakeChatClient((messages, _) => new(ChatRole.Assistant, messages[1].Text switch
{
    var t when t.Contains("parcel") || t.Contains("courier") => "delivery",
    var t when t.Contains("money") => "refund",
    var t when t.Contains("mouldy") && messages[0].Text.Contains("quality") => "refund",
    _ => "catalog",
}));

for (var version = 1; version <= prompts.Length; version++)
{
    var right = 0;
    foreach (var example in examples)
    {
        var answer = (await model.GetResponseAsync([new(ChatRole.System, prompts[version - 1]), new(ChatRole.User, example.Question)])).Text;
        if (answer == example.Topic)
            right++;
        else
            Console.WriteLine($"  v{version} wrong: \"{example.Question}\" -> {answer}, expected {example.Topic}");
    }
    Console.WriteLine($"v{version}: {right} of {examples.Length}");
}

record Example(string Question, string Topic);
```

```text
  v1 wrong: "The tea is mouldy, what do I do?" -> catalog, expected refund
v1: 4 of 5
v2: 5 of 5
```

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| проверить лимиты, права, формат запроса | тест с подставной моделью |
| сравнить промпты или модели | набор примеров |
| заметить проблему у живых покупателей | наблюдение за работой |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | тест с подставной моделью, набор примеров, своя метрика |
| [2. Продвинутая теория](advanced.ru.md) | модель-судья, качество поиска, отчёт и кэш, проверка агента |
| [3. Экспертная теория](expert.ru.md) | справочник метрик, шум измерений, предвзятость судьи, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn dotnet-ai 10-evaluation-and-testing level 5` |
| 6. Тесты | пока не создан — `/learn dotnet-ai 10-evaluation-and-testing level 6` |

## Связанные материалы

- [Оценка LLM-приложений](../../../llm/modules/10-evals/overview.ru.md)
- [RAG](../06-rag/overview.ru.md)
- [Агенты](../08-agents/overview.ru.md)
