---
title: "08 · Agents"
lang: en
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

# 08 · Agents

🌐 [Русский](overview.ru.md) · **English**

> An agent is a model with a role, tools and a memory that is given a task and chooses the steps itself. In .NET they are written with Microsoft Agent Framework on top of `IChatClient`.

## In brief

The module is about assembling a support agent, saving its dialog, giving it a memory and not giving it too much.

## Key ideas

- `AsAIAgent` turns an `IChatClient` into an agent with instructions and tools.
- An agent is stateless and one for everyone; the dialog is kept by an `AgentSession`.
- A session is saved to JSON and restored.
- Memory is an `AIContextProvider`: it adds context before a call and remembers after it.
- The more freedom an agent has, the more important the limits are: approvals, a limit of steps, permissions.

## Minimal example

The file `FakeChatClient.cs` from the section "Preparation" of the [basics](basics.en.md) is needed.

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

## When to use it and when not

| Task | Choice |
|---|---|
| the steps are not known in advance | an agent |
| the steps are known | code or a [workflow](../09-workflows/overview.en.md) |
| one question — one answer | `IChatClient` |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | an agent, instructions, a session, tools |
| [2. Advanced](advanced.en.md) | memory of a customer, approvals, middleware, an agent as a tool |
| [3. Expert](expert.en.md) | reference, shortening the history, search as context, a loop until the result, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn dotnet-ai 08-agents level 5` |
| 6. Tests | not created yet — `/learn dotnet-ai 08-agents level 6` |

## Related materials

- [LLM agents](../../../llm/modules/08-agents/overview.en.md)
- [LLM security](../../../llm/modules/16-security/overview.en.md)
