---
title: "08 · Agents: advanced"
lang: en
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

# 08 · Agents: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

The file `FakeChatClient.cs` is from the section ["Preparation"](basics.en.md#preparation).

## Memory of a customer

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

The dialogs are different, but in the second one the model knows Anna's taste. A context provider works twice per call: `ProvideAIContextAsync` adds instructions, messages or tools, `StoreAIContextAsync` remembers new things after the answer. There is one provider for everyone, so it keeps the customer's data in the `StateBag` of the session and in a database, not in its own fields.

| Memory | Lives | Where |
|---|---|---|
| the history of a dialog | one session | `ChatHistoryProvider` |
| facts about a customer | long | `AIContextProvider` and a database |
| the knowledge of the shop | until the documents are updated | search |

Only what is needed is remembered, and with consent: a preference yes, a health complaint no. A wrong fact will influence all the following answers, so the memory can be viewed and corrected.

## Approvals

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

The mechanism is from [module 03](../03-tool-calling/overview.en.md). The session remembers which call waits for an answer, so the decision is passed as a new message. Between the two calls the session can be saved while waiting for an employee. The agent accepts an answer only to a request it has shown itself: another call cannot be slipped in.

## Agent middleware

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

The first layer sees the whole run of the agent, the second one every tool call. This is a convenient place for limits: the rule "not more than 50" is enforced by code and not by a request in the instructions. The layers around the model from [module 04](../04-pipeline-and-di/overview.en.md) work lower and see every call to it.

## An agent as a tool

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

A specialist with its own instructions and tools looks like one method with the parameter `query` to the main agent. The main one does not see its reasoning, only the result, so the context stays short. The price: extra calls of the model and details lost in the retelling.

It is worth splitting into agents when there are too many tools or the instructions contradict each other. One agent with five tools is usually better than five agents.

## Typical mistakes

| Mistake | What it threatens with | The right way |
|---|---|---|
| the customer's state in a field of a context provider | data mixed up | `StateBag` |
| two messages to one session at the same time | a tangled history | a queue or a refusal during the answer |
| a money limit only in the instructions | bypassed with words | middleware or the tool |
| saving the session only at the end of the day | a loss on a failure | after every run |

## Related materials

- [LLM agents](../../../llm/modules/08-agents/overview.en.md)
- [LLM security](../../../llm/modules/16-security/overview.en.md)

## Sources

- [Context providers](https://learn.microsoft.com/agent-framework/agents/conversations/context-providers)
- [Agent middleware](https://learn.microsoft.com/agent-framework/agents/middleware/)
