---
title: "08 · Агенты: продвинутая теория"
lang: ru
track: dotnet-ai
kind: module
doc: advanced
slug: 08-agents
part: 2
tags: [dotnet, llm, ai-agents, agent-framework, agent-memory]
versions: ".NET 11; Microsoft Agent Framework 1.29; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 08 · Агенты: продвинутая теория

🌐 **Русский** · [English](advanced.en.md)

**Уровни:** [обзор](overview.ru.md) · [1. Базовая](basics.ru.md) · **2. Продвинутая** · [3. Экспертная](expert.ru.md) · [4. Квиз](quiz.ru.md)

**Пререквизиты:** [базовая теория](basics.ru.md) · **Время:** ~45 мин

Файл `FakeChatClient.cs` — из раздела [«Подготовка»](basics.ru.md#подготовка).

## Память о покупателе

`app.cs`:

```csharp
#:package Microsoft.Agents.AI@1.29.0
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
Dictionary<string, string> database = [];
AIAgent agent = new FakeChatClient((messages, options) => new(ChatRole.Assistant, $"(instructions: {options?.Instructions})"))
    .AsAIAgent(new ChatClientAgentOptions
    {
        ChatOptions = new() { Instructions = "You help customers." },
        AIContextProviders = [new TastePreferences(database)],
    });

foreach (var text in new[] { "I like green tea", "Advise me something" })
{
    AgentSession session = await agent.CreateSessionAsync();               // a new dialog every time
    session.StateBag.SetValue("customer", "anna");
    Console.WriteLine($"{text}: {await agent.RunAsync(text, session)}");
}

sealed class TastePreferences(Dictionary<string, string> database) : AIContextProvider
{
    protected override ValueTask<AIContext> ProvideAIContextAsync(InvokingContext context, CancellationToken cancellationToken = default)
    {
        var customer = context.Session!.StateBag.GetValue<string>("customer")!;
        return ValueTask.FromResult(new AIContext
        {
            Instructions = database.TryGetValue(customer, out var taste) ? $"The customer likes {taste}." : null,
        });
    }

    protected override ValueTask StoreAIContextAsync(InvokedContext context, CancellationToken cancellationToken = default)
    {
        var text = context.RequestMessages.Last(m => m.Role == ChatRole.User).Text;
        if (text.StartsWith("I like "))                     // a real application asks a model to extract facts
            database[context.Session!.StateBag.GetValue<string>("customer")!] = text["I like ".Length..];
        return ValueTask.CompletedTask;
    }
}
```

```text
I like green tea: (instructions: You help customers.)
Advise me something: (instructions: You help customers.
The customer likes green tea.)
```

Диалоги разные, но во втором модель знает вкус Анны. Поставщик контекста работает дважды за вызов: `ProvideAIContextAsync` добавляет инструкции, сообщения или инструменты, `StoreAIContextAsync` после ответа запоминает новое. Сам он один на всех, поэтому данные покупателя хранит в `StateBag` сеанса и в базе, а не в своих полях.

| Память | Живёт | Где |
|---|---|---|
| история диалога | один сеанс | `ChatHistoryProvider` |
| факты о покупателе | долго | `AIContextProvider` и база |
| знания магазина | до обновления документов | поиск |

Запоминают только нужное и с согласия: предпочтение — да, жалобу на здоровье — нет. Ошибочный факт будет влиять на все следующие ответы, поэтому память можно посмотреть и исправить.

## Подтверждения

`app.cs`:

```csharp
#:package Microsoft.Agents.AI@1.29.0
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
AIAgent agent = new FakeChatClient((messages, _) => messages[^1].Role == ChatRole.Tool
        ? new(ChatRole.Assistant, $"Done: {((FunctionResultContent)messages[^1].Contents[0]).Result}")
        : new(ChatRole.Assistant, [new FunctionCallContent("1", "refund", new Dictionary<string, object?> { ["id"] = 1042 })]))
    .AsAIAgent(tools: [new ApprovalRequiredAIFunction(AIFunctionFactory.Create((int id) => $"order {id} refunded", "refund"))]);

AgentSession session = await agent.CreateSessionAsync();
AgentResponse response = await agent.RunAsync("Return the money for order 1042", session);

List<AIContent> decisions = [];
foreach (var request in response.Messages.SelectMany(m => m.Contents).OfType<ToolApprovalRequestContent>())
{
    Console.WriteLine($"approve {((FunctionCallContent)request.ToolCall).Name}? yes");
    decisions.Add(request.CreateResponse(true));
}
Console.WriteLine(await agent.RunAsync(new ChatMessage(ChatRole.User, decisions), session));
```

```text
approve refund? yes
Done: order 1042 refunded
```

Механизм — из [модуля 03](../03-tool-calling/overview.ru.md). Сеанс помнит, какой вызов ждёт ответа, поэтому решение передают новым сообщением. Между двумя вызовами сеанс можно сохранить и дождаться сотрудника. Агент принимает ответ лишь на тот запрос, который сам показал: подставить другой вызов не получится.

## Middleware агента

`app.cs`:

```csharp
#:package Microsoft.Agents.AI@1.29.0
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
AIAgent agent = new FakeChatClient((messages, _) => messages[^1].Role == ChatRole.Tool
        ? new(ChatRole.Assistant, $"{((FunctionResultContent)messages[^1].Contents[0]).Result}")
        : new(ChatRole.Assistant, [new FunctionCallContent("1", "refund", new Dictionary<string, object?> { ["amount"] = int.Parse(messages[^1].Text) })]))
    .AsAIAgent(name: "support", tools: [AIFunctionFactory.Create((int amount) => $"{amount} returned", "refund")])
    .AsBuilder()
    .Use(async (messages, session, options, next, cancellationToken) =>
    {
        Console.WriteLine($"> {messages.Last().Text}");
        await next(messages, session, options, cancellationToken);
    })
    .Use(async (_, context, next, cancellationToken) =>
    {
        if (context.Function.Name == "refund" && Convert.ToInt32(context.Arguments["amount"]?.ToString()) > 50)
            return "Refused: more than 50 is returned by an employee.";
        return await next(context, cancellationToken);
    })
    .Build();

Console.WriteLine(await agent.RunAsync("20"));
Console.WriteLine(await agent.RunAsync("500"));
```

```text
> 20
20 returned
> 500
Refused: more than 50 is returned by an employee.
```

Первый слой видит запуск агента целиком, второй — каждый вызов инструмента. Это удобное место для лимитов: правило «не больше 50» выполняет код, а не просьба в инструкциях. Слои вокруг модели из [модуля 04](../04-pipeline-and-di/overview.ru.md) работают ниже и видят каждое обращение к ней.

## Агент как инструмент

`app.cs`:

```csharp
#:package Microsoft.Agents.AI@1.29.0
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
AIAgent teaExpert = new FakeChatClient((messages, _) => new(ChatRole.Assistant, "Brew sencha at 70 degrees for one minute."))
    .AsAIAgent(name: "tea_expert", description: "Answers questions about brewing tea");

AIAgent support = new FakeChatClient((messages, options) => messages[^1].Role == ChatRole.Tool
        ? new(ChatRole.Assistant, $"Our expert says: {((FunctionResultContent)messages[^1].Contents[0]).Result}")
        : new(ChatRole.Assistant, [new FunctionCallContent("1", options!.Tools![0].Name, new Dictionary<string, object?> { ["query"] = "How to brew sencha?" })]))
    .AsAIAgent(name: "support", tools: [teaExpert.AsAIFunction()]);

Console.WriteLine(teaExpert.AsAIFunction().JsonSchema);
Console.WriteLine(await support.RunAsync("My sencha is bitter"));
```

```text
{"type":"object","properties":{"query":{"description":"Input query to invoke the agent.","type":"string"}},"required":["query"]}
Our expert says: Brew sencha at 70 degrees for one minute.
```

Специалист со своими инструкциями и инструментами выглядит для главного агента одним методом с параметром `query`. Главный не видит его рассуждений, только результат — контекст остаётся коротким. Плата: лишние вызовы модели и потеря подробностей при пересказе.

Делить на агентов стоит, когда инструментов стало слишком много или инструкции противоречат друг другу. Один агент с пятью инструментами обычно лучше пяти агентов.

## Типичные ошибки

| Ошибка | Чем грозит | Как правильно |
|---|---|---|
| состояние покупателя в поле поставщика контекста | смешение данных | `StateBag` |
| два сообщения в один сеанс одновременно | перепутанная история | очередь или отказ на время ответа |
| лимит денег только в инструкциях | обход словами | middleware или инструмент |
| сохранять сеанс только в конце дня | потеря при сбое | после каждого запуска |

## Связанные материалы

- [Агенты LLM](../../../llm/modules/08-agents/overview.ru.md)
- [Безопасность LLM](../../../llm/modules/16-security/overview.ru.md)

## Источники

- [Context providers](https://learn.microsoft.com/agent-framework/agents/conversations/context-providers)
- [Agent middleware](https://learn.microsoft.com/agent-framework/agents/middleware/)
