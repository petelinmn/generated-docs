---
title: "08 · Агенты"
lang: ru
track: dotnet-ai
kind: module
doc: overview
slug: 08-agents
part: 2
levels: [1, 2, 3, 4]
tags: [dotnet, llm, ai-agents, agent-framework, agent-memory]
versions: ".NET 11; Microsoft Agent Framework 1.29; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 08 · Агенты

🌐 **Русский** · [English](overview.en.md)

> Агент — модель с ролью, инструментами и памятью, которой дают задачу, а шаги она выбирает сама. В .NET их пишут на Microsoft Agent Framework поверх `IChatClient`.

## Коротко

Модуль о том, как собрать агента поддержки, сохранить его диалог, дать ему память и не дать лишнего.

## Ключевые идеи

- `AsAIAgent` превращает `IChatClient` в агента с инструкциями и инструментами.
- Агент без состояния и один на всех; диалог хранит `AgentSession`.
- Сеанс сохраняют в JSON и восстанавливают.
- Память — `AIContextProvider`: добавляет контекст до вызова и запоминает после.
- Чем больше свободы у агента, тем важнее ограничения: подтверждения, предел шагов, права.

## Минимальный пример

Нужен файл `FakeChatClient.cs` из раздела «Подготовка» [базовой теории](basics.ru.md).

`app.cs`:

```csharp
#:package Microsoft.Agents.AI@1.29.0
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using System.ComponentModel;

using IChatClient model = new FakeChatClient((messages, options) =>
{
    var question = messages.Last(m => m.Role == ChatRole.User).Text;
    if (messages[^1].Role == ChatRole.Tool)
        return new(ChatRole.Assistant, "It is on its way, the courier comes tomorrow.");
    return question.Contains("1042")
        ? new(ChatRole.Assistant, [new FunctionCallContent("1", "find_order", new Dictionary<string, object?> { ["id"] = 1042 })])
        : new(ChatRole.Assistant, messages.Any(m => m.Text.Contains("1042")) ? "You asked about order 1042." : "Which order?");
});

AIAgent agent = model.AsAIAgent(
    instructions: "You are a support employee of a tea shop. Be brief and polite.",
    name: "support",
    tools: [AIFunctionFactory.Create(FindOrder, "find_order")]);

AgentSession session = await agent.CreateSessionAsync();
Console.WriteLine(await agent.RunAsync("Where is order 1042?", session));
Console.WriteLine(await agent.RunAsync("What did I ask about?", session));
Console.WriteLine(await agent.RunAsync("What did I ask about?"));      // no session: the agent remembers nothing

[Description("Finds an order by its number")]
static string FindOrder(int id) => $"order {id}: on its way";
```

```text
It is on its way, the courier comes tomorrow.
You asked about order 1042.
Which order?
```

## Когда использовать и когда нет

| Задача | Выбор |
|---|---|
| шаги заранее неизвестны | агент |
| шаги известны | код или [сценарий](../../overview.ru.md#дорожная-карта) |
| один вопрос — один ответ | `IChatClient` |

## Уровни материала

| Уровень | Что внутри |
|---|---|
| [1. Базовая теория](basics.ru.md) | агент, инструкции, сеанс, инструменты |
| [2. Продвинутая теория](advanced.ru.md) | память о покупателе, подтверждения, middleware, агент как инструмент |
| [3. Экспертная теория](expert.ru.md) | справочник, сокращение истории, поиск как контекст, цикл до результата, подвохи, вопросы |
| [4. Самопроверка](quiz.ru.md) | квиз и [упражнения](exercises.ru.md) |
| 5. Запускаемые примеры | пока не создан — `/learn dotnet-ai 08-agents level 5` |
| 6. Тесты | пока не создан — `/learn dotnet-ai 08-agents level 6` |

## Связанные материалы

- [Агенты LLM](../../../llm/modules/08-agents/overview.ru.md)
- [Безопасность LLM](../../../llm/modules/16-security/overview.ru.md)
