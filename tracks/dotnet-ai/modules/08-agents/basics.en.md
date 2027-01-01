---
title: "08 · Agents: basics"
lang: en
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

# 08 · Agents: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [tool calling](../03-tool-calling/overview.en.md), [LLM agents](../../../llm/modules/08-agents/overview.en.md) · **Time:** ~1 h

## What this module is about

In the previous modules the rules, the history, the tools and the search were assembled by hand in every request. A support assistant is always the same set: a role, the methods of the shop, a memory of the conversation. An agent is the name for this set. After the module the reader can:

- assemble an agent from a model, instructions and tools;
- hold several dialogs with one agent;
- save a dialog and continue it later.

## Model: a position and a case folder

An agent is a position: "a support employee", their duties and available phones. A session is the folder with the case of a particular customer. There is one employee and many folders; taking a folder, they recall the conversation, and putting it on the shelf, they forget it.

```mermaid
flowchart LR
  A["AIAgent: role + tools"]
  S1["Anna's session"] --> A
  S2["Boris's session"] --> A
  A --> M["model"]
  A --> T["methods of the shop"]
```

## Preparation

Next to `app.cs` lies the fake client from [module 01](../01-first-chat/overview.en.md). The library is the package `Microsoft.Agents.AI`; it is built on Microsoft.Extensions.AI, so any `IChatClient` is suitable.

<details>
<summary>The file `FakeChatClient.cs` is the same as in module 01</summary>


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

## The first agent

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

- `AsAIAgent` sets the instructions, the name and the tools once. The tool call loop is already included: `UseFunctionInvocation` is not needed.
- `RunAsync` with a session added the question, the tool call, the result and the answer to the history itself. That is why the agent answered the second question correctly.
- The third call has no session: the history is empty, and the agent does not know what it is about.

`RunStreamingAsync` gives the answer in pieces, as in module 01.

## Save and continue

The customer closed the page and came back tomorrow. A session is turned into JSON and stored anywhere:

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

After the restoration the model received three messages: the previous question, the answer and the new question. The JSON holds the whole conversation, that is personal data: access to it is limited, and a retention period is set.

## When to use it

**Suitable:**

- support where every question needs its own steps;
- analyzing a request: find the order, check the rules, offer a solution;
- an assistant of a developer or an analyst.

**Not suitable, better take something else:**

- an exact sequence → ordinary code: cheaper and verifiable;
- one call of a model → `IChatClient`;
- the price of a mistake is high and it cannot be checked → a person whom a model helps.

| | `IChatClient` | an agent | a workflow, [module 09](../09-workflows/overview.en.md) |
|---|---|---|---|
| who chooses the steps | your code | the model | a graph, a model inside a step |
| history | a list in your code | a session | a session and the state of the steps |
| predictability | high | low | medium |

## Try it yourself

<details>
<summary>Give one session to two customers. What will happen?</summary>


Boris will see answers about Anna's orders: the whole history is shared. A session belongs to one dialog.


</details>

<details>
<summary>Create one more session and ask "What did I ask about?".</summary>


The agent will answer "Which order?": a new session is empty.


</details>

<details>
<summary>Remove the tool from the agent. What will it answer to the question about 1042?</summary>


The fake model will still ask for `find_order`; the layer will report that there is no such tool, and the model will answer based on this message. A real model that does not see a tool does not ask for it.


</details>

## Beginner mistakes

- ❌ An agent for every customer → ✅ one agent, different sessions.
- ❌ A session in the memory of the process → ✅ save it: the server will restart.
- ❌ Three pages of instructions → ✅ a role, rules, examples; reference data by search.
- ❌ An agent where an `if` is enough → ✅ start with the simple.

## Summary

- Agent = model + instructions + tools.
- A session keeps the dialog and turns into JSON.
- The freedom of an agent is convenient and expensive: it is given where the steps are unknown.

**Next:** a refund needs an order: check, ask an employee, execute. How to connect agents and people into a workflow is in [module 09](../09-workflows/overview.en.md).

## Related materials

- [LLM agents](../../../llm/modules/08-agents/overview.en.md)
- [LLM security](../../../llm/modules/16-security/overview.en.md)

## Sources

- [Microsoft Agent Framework](https://learn.microsoft.com/agent-framework/overview/)
- [Agent Framework: sessions](https://learn.microsoft.com/agent-framework/agents/conversations/session)
