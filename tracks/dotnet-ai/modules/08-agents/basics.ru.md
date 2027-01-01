---
title: "08 · Агенты: базовая теория"
lang: ru
track: dotnet-ai
kind: module
doc: basics
slug: 08-agents
part: 2
tags: [dotnet, llm, ai-agents, agent-framework, agent-memory]
versions: ".NET 11; Microsoft Agent Framework 1.29; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 08 · Агенты: базовая теория

🌐 **Русский** · [English](basics.en.md)

**Уровни:** [обзор](overview.ru.md) · **1. Базовая** · [2. Продвинутая](advanced.ru.md) · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [вызов инструментов](../03-tool-calling/overview.ru.md), [агенты LLM](../../../llm/modules/08-agents/overview.ru.md) · **Время:** ~1 ч

## О чём этот модуль

В прошлых модулях правила, история, инструменты и поиск собирались в каждом запросе руками. Помощник поддержки — всегда один и тот же набор: роль, методы магазина, память о разговоре. Агент — имя для этого набора. После модуля читатель умеет:

- собрать агента из модели, инструкций и инструментов;
- вести несколько диалогов одним агентом;
- сохранить диалог и продолжить его позже.

## Модель: должность и папка дела

Агент — это должность: «сотрудник поддержки», его обязанности и доступные телефоны. Сеанс — папка с делом конкретного покупателя. Сотрудник один, папок много; взяв папку, он вспоминает разговор, а положив на полку, забывает.

```mermaid
flowchart LR
  A["AIAgent: роль + инструменты"]
  S1["сеанс Анны"] --> A
  S2["сеанс Бориса"] --> A
  A --> M["модель"]
  A --> T["методы магазина"]
```

## Подготовка

Рядом с `app.cs` лежит подставной клиент из [модуля 01](../01-first-chat/overview.ru.md). Библиотека — пакет `Microsoft.Agents.AI`; он построен на Microsoft.Extensions.AI, поэтому годится любой `IChatClient`.

<details>
<summary>Файл `FakeChatClient.cs` — тот же, что в модуле 01</summary>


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


</details>

## Первый агент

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

- `AsAIAgent` задаёт инструкции, имя и инструменты один раз. Цикл вызова инструментов уже включён: `UseFunctionInvocation` не нужен.
- `RunAsync` с сеансом сам добавил в историю вопрос, вызов инструмента, результат и ответ. Поэтому на второй вопрос агент ответил верно.
- Третий вызов — без сеанса: история пуста, и агент не знает, о чём речь.

`RunStreamingAsync` отдаёт ответ кусочками, как в модуле 01.

## Сохранить и продолжить

Покупатель закрыл страницу и вернулся завтра. Сеанс превращают в JSON и хранят где угодно:

`app.cs`:

```csharp
#:package Microsoft.Agents.AI@1.29.0
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
using System.Text.Json;

AIAgent agent = new FakeChatClient((messages, _) => new(ChatRole.Assistant, $"I see {messages.Count} message(s)"))
    .AsAIAgent(name: "support");

AgentSession session = await agent.CreateSessionAsync();
Console.WriteLine(await agent.RunAsync("Hello", session));
string saved = (await agent.SerializeSessionAsync(session)).GetRawText();      // into a database or a cache

AgentSession restored = await agent.DeserializeSessionAsync(JsonElement.Parse(saved));
Console.WriteLine(await agent.RunAsync("I am back", restored));
```

```text
I see 1 message(s)
I see 3 message(s)
```

После восстановления модель получила три сообщения: прежний вопрос, ответ и новый вопрос. В JSON лежит весь разговор, то есть личные данные: доступ к нему ограничивают, а срок хранения назначают.

## Когда использовать

**Подходит:**

- поддержка, где каждый вопрос требует своих шагов;
- разбор обращения: найти заказ, проверить правила, предложить решение;
- помощник разработчика, аналитика.

**Не подходит, лучше взять другое:**

- точная последовательность → обычный код: дешевле и проверяемо;
- один вызов модели → `IChatClient`;
- цена ошибки велика, а проверить нельзя → человек, которому модель помогает.

| | `IChatClient` | агент | сценарий, [модуль 09](../09-workflows/overview.ru.md) |
|---|---|---|---|
| кто выбирает шаги | ваш код | модель | граф, модель внутри шага |
| история | список в вашем коде | сеанс | сеанс и состояние шагов |
| предсказуемость | высокая | низкая | средняя |

## Попробуйте сами

<details>
<summary>Передайте один сеанс двум покупателям. Что случится?</summary>


Борис увидит ответы по заказам Анны: вся история общая. Сеанс принадлежит одному диалогу.


</details>

<details>
<summary>Создайте ещё один сеанс и спросите «What did I ask about?».</summary>


Агент ответит «Which order?»: новый сеанс пуст.


</details>

<details>
<summary>Уберите инструмент из агента. Что ответит он на вопрос про 1042?</summary>


Подставная модель всё равно попросит `find_order`; слой сообщит, что такого инструмента нет, и модель ответит по этому сообщению. Настоящая модель, не видя инструмента, его не просит.


</details>

## Ошибки новичка

- ❌ Агент на каждого покупателя → ✅ один агент, разные сеансы.
- ❌ Сеанс в памяти процесса → ✅ сохранять: сервер перезапустится.
- ❌ Инструкции на три страницы → ✅ роль, правила, примеры; справочные данные — поиском.
- ❌ Агент там, где хватит `if` → ✅ начинать с простого.

## Итоги

- Агент = модель + инструкции + инструменты.
- Сеанс хранит диалог и превращается в JSON.
- Свобода агента удобна и дорога: её дают там, где шаги неизвестны.

**Дальше:** возврат денег требует порядка: проверить, спросить сотрудника, выполнить. Как связать агентов и людей в сценарий — [модуль 09](../09-workflows/overview.ru.md).

## Связанные материалы

- [Агенты LLM](../../../llm/modules/08-agents/overview.ru.md)
- [Безопасность LLM](../../../llm/modules/16-security/overview.ru.md)

## Источники

- [Microsoft Agent Framework](https://learn.microsoft.com/agent-framework/overview/)
- [Agent Framework: сеансы](https://learn.microsoft.com/agent-framework/agents/conversations/session)
