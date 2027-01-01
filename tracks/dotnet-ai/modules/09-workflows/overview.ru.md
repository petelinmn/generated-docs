---
title: "09 · Сценарии из нескольких агентов"
lang: ru
track: dotnet-ai
kind: module
doc: overview
slug: 09-workflows
part: 2
levels: [1, 2, 3, 4]
tags: [dotnet, llm, workflow, agent-framework, human-in-the-loop, checkpoint]
versions: ".NET 11; Microsoft.Agents.AI.Workflows 1.29"
status: draft
updated: 2027-01-01
---

# 09 · Сценарии из нескольких агентов

🌐 **Русский** · [English](overview.en.md)

> Сценарий (workflow) — граф шагов, который задаёт программист: модель думает внутри шага, а порядок, ветвление и ожидание человека определяет код.

## Коротко

Модуль о том, как провести возврат денег через несколько шагов и участников и не потерять его при перезапуске.

## Ключевые идеи

- Шаг (executor) принимает сообщение одного типа и отдаёт другое; рёбра соединяют шаги.
- Условие на ребре — обычная функция C#.
- `RequestPort` останавливает сценарий до ответа человека.
- Контрольные точки позволяют продолжить после перезапуска.
- Готовые схемы: цепочка, параллель, передача диалога, групповой чат.

## Минимальный пример

`app.cs`:

```csharp
#:package Microsoft.Agents.AI.Workflows@1.29.0
#:property PublishAot=false
using Microsoft.Agents.AI.Workflows;
Func<string, Letter> read = text => new(text, text.Contains("money") ? "refund" : "delivery");
Func<Letter, string> refund = letter => "I will check the order and return the money.";
Func<Letter, string> delivery = letter => "I will ask the courier.";

Workflow Build()                                                    // a new graph for every run
{
    var start = read.BindAsExecutor("read");
    var toRefund = refund.BindAsExecutor("refund");
    var toDelivery = delivery.BindAsExecutor("delivery");
    return new WorkflowBuilder(start)
        .AddEdge<Letter>(start, toRefund, letter => letter!.Topic == "refund")
        .AddEdge<Letter>(start, toDelivery, letter => letter!.Topic == "delivery")
        .WithOutputFrom(toRefund, toDelivery)
        .Build();
}

foreach (var text in new[] { "Where is my parcel?", "I want my money back" })
{
    await using Run run = await InProcessExecution.RunAsync(Build(), text);
    var events = run.NewEvents.ToList();                            // reading NewEvents empties it
    var steps = events.OfType<ExecutorCompletedEvent>().Select(e => e.ExecutorId);
    var output = events.OfType<WorkflowOutputEvent>().Single();
    Console.WriteLine($"{string.Join(" -> ", steps)}: {output.Data}");
}
Console.WriteLine(Build().ToMermaidString());

record Letter(string Text, string Topic);
```

```text
read -> delivery: I will ask the courier.
read -> refund: I will check the order and return the money.
flowchart TD
  read["read (Start)"];
  refund["refund"];
  delivery["delivery"];
  read -. conditional .-> refund;
  read -. conditional .-> delivery;
```

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| порядок шагов важен и известен | сценарий |
| шаги неизвестны | агент |
| три вызова подряд без пауз | обычный метод `async` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | граф шагов, ветвление, ожидание человека |
| [2. Продвинутая теория](advanced.ru.md) | восстановление, параллельные шаги, агенты в сценарии, передача диалога |
| [3. Экспертная теория](expert.ru.md) | справочник, такты и состояние, ошибки шага, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn dotnet-ai 09-workflows level 5` |
| 6. Тесты | пока не создан — `/learn dotnet-ai 09-workflows level 6` |

## Связанные материалы

- [Агенты LLM](../../../llm/modules/08-agents/overview.ru.md)
- [Микросервисы](../../../microservices/overview.ru.md)
