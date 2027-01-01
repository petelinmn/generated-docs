---
title: "08 · Agents: expert"
lang: en
track: dotnet-ai
kind: module
doc: expert
slug: 08-agents
part: 2
tags: [dotnet, llm, ai-agents, agent-framework, agent-memory]
versions: ".NET 11; Microsoft Agent Framework 1.29; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 08 · Agents: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~45 min

The file `FakeChatClient.cs` is from the section ["Preparation"](basics.en.md#preparation).

## Reference

| Element | Purpose |
|---|---|
| `AIAgent` | the common class: `RunAsync`, `RunStreamingAsync`, `RunAsync<T>` |
| `ChatClientAgent` | an agent over `IChatClient`, created by `AsAIAgent` |
| `ChatClientAgentOptions` | `ChatOptions`, `ChatHistoryProvider`, `AIContextProviders` |
| `AgentSession.StateBag` | the data of providers, saved together with the session |
| `AsBuilder()…Build()` | layers: `Use`, `UseLogging`, `UseOpenTelemetry`, `UseToolApproval` |
| `AsAIFunction()` | an agent as a tool |
| `AsIChatClient()` | an agent where an `IChatClient` is expected |
| `TextSearchProvider` | a search before the call or as a tool |
| `AgentSessionStore` | the contract of a session store |
| `TodoProvider`, `LoopAgent`, `BackgroundAgentsProvider` | long tasks; some are experimental |

Agents can be remote too: the provider keeps the history, and the session holds only an identifier. The calling code is the same.

## A long history

`app.cs`:

```csharp
#:property NoWarn=MEAI001
#:package Microsoft.Agents.AI@1.29.0
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
AIAgent agent = new FakeChatClient((messages, _) => new(ChatRole.Assistant, $"{messages.Count} messages in the request"))
    .AsAIAgent(new ChatClientAgentOptions
    {
        ChatHistoryProvider = new InMemoryChatHistoryProvider(new() { ChatReducer = new MessageCountingChatReducer(4) }),
    });
AgentSession session = await agent.CreateSessionAsync();
for (var i = 1; i <= 5; i++)
    Console.WriteLine(await agent.RunAsync($"question {i}", session));
```

```text
1 messages in the request
3 messages in the request
5 messages in the request
5 messages in the request
5 messages in the request
```

The reducer from [module 01](../01-first-chat/overview.en.md) works before every request: the past messages are compressed to four, plus the new question. For agents with tools it is important to cut by whole groups "request — result". The strategies from the `Compaction` namespace take this into account: first they collapse old tool results, then retell, then discard.

## Search as context

`app.cs`:

```csharp
#:package Microsoft.Agents.AI@1.29.0
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
TextSearchProvider rules = new((query, _) => Task.FromResult<IEnumerable<TextSearchProvider.TextSearchResult>>(
[
    new() { SourceName = "refund.md", Text = "Tea is returned within 30 days." },
]));
AIAgent agent = new FakeChatClient((messages, _) => new(ChatRole.Assistant,
        $"(the model receives)\n{string.Join("\n---\n", messages.Select(m => m.Text))}"))
    .AsAIAgent(new ChatClientAgentOptions { AIContextProviders = [rules] });
Console.WriteLine(await agent.RunAsync("How do I return tea?"));
```

```text
(the model receives)
How do I return tea?
---
## Additional Context
Consider the following information from source documents when responding to the user:
SourceDocName: refund.md
Contents: Tea is returned within 30 days.
----
Include citations to the source document with document name and link if document name and link is available.
```

`TextSearchProvider` joins [RAG](../../overview.en.md#roadmap) with an agent: it takes your search function and adds what is found itself, as a message with a request to name the sources. The other mode, `OnDemandFunctionCalling`, gives the search as a tool.

## A loop until the result

`app.cs`:

```csharp
#:property NoWarn=MAAI001
#:package Microsoft.Agents.AI@1.29.0
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Agents.AI;
using Microsoft.Extensions.AI;
var step = 0;
AIAgent worker = new FakeChatClient((_, _) => new(ChatRole.Assistant, ++step < 3 ? $"part {step} is ready" : "everything is ready DONE"))
    .AsAIAgent(name: "worker");
LoopAgent agent = new(worker, new CompletionMarkerLoopEvaluator("DONE"), new() { MaxIterations = 5 });
var response = await agent.RunAsync("Describe every tea of the catalog. Write DONE at the end.");
Console.WriteLine($"{step} runs, the last text: {response.Messages[^1].Text}");
```

```text
3 runs, the last text: everything is ready DONE
```

An agent sometimes stops too early. `LoopAgent` runs it again until an evaluator finds the task completed: by a marker, by a to-do list, by the opinion of a second model or by your function. A limit of repetitions is mandatory. The best evaluator is code: the tests have passed, the file has been created, the sum is right.

## Gotchas

- A saved session is bound to the settings of the agent: a change of the history provider or of the state keys makes old sessions unreadable. The version of the agent is stored next to it.
- A cancelled stream does not get into the history by default: there is `PersistPartialMessagesOnCancellation`.
- The name of an agent gets into `AuthorName`, and with `AsAIFunction` into the name of a tool: write it in Latin letters without spaces.
- JSON restored from a browser must not be taken for the history: the user could have written tool answers into it. The session is kept on the server.
- Instructions are not a security boundary: permissions are controlled by tools.

## Interview questions

<details>
<summary>How does an agent differ from a model call with tools?</summary>


In essence in nothing, it is the same loop. An agent adds a role, a session, a memory and common layers.


</details>

<details>
<summary>Is an agent a singleton or per request?</summary>


A singleton: it has no state. A session is per dialog.


</details>

<details>
<summary>Where to keep the history?</summary>


In a database or a cache on the server, by the identifier of the dialog and with a check of the owner.


</details>

<details>
<summary>How to make a long memory?</summary>


Extract facts after an answer, store them apart from the history, add the suitable ones before a call.


</details>

<details>
<summary>When are several agents needed?</summary>


Different permissions, different instructions, too many tools. Not for the beauty of the diagram.


</details>

<details>
<summary>How to stop an agent?</summary>


A limit of steps, tokens and time; cancellation; approval; `Terminate` in a function call.


</details>

<details>
<summary>What makes an agent dangerous?</summary>


Access to personal data, foreign text as input and an ability to send data outside together give a leak. At least one link is removed.


</details>

<details>
<summary>How to debug it?</summary>


Tracing: every call of the model and of a tool with the arguments. The behavior cannot be explained without it.


</details>

<details>
<summary>Agent Framework or Semantic Kernel?</summary>


For new code Agent Framework: it is the successor of Semantic Kernel and AutoGen. Existing code is moved gradually.


</details>

<details>
<summary>How to test an agent?</summary>


Tools with ordinary tests, the loop with a fake model, the quality with a set of tasks and an evaluation of the result.


</details>

<details>
<summary>Is it possible to change the model without changing the agent?</summary>


The code, yes. The behavior is checked anew: models choose tools differently.


</details>

## Code review checklist

- The agent is justified: the steps are really unknown.
- One session per dialog, saved on the server, with an owner and a retention period.
- Context providers do not keep a customer's data in fields.
- Money and deletion are closed by approval and a limit in code.
- There is a limit of steps and time.
- The memory can be viewed and deleted.
- Tracing is on.

## Related materials

- [LLM agents](../../../llm/modules/08-agents/overview.en.md)
- [LLM security](../../../llm/modules/16-security/overview.en.md)

## Sources

- [Source code of Agent Framework](https://github.com/microsoft/agent-framework/tree/main/dotnet)
- [Running agents](https://learn.microsoft.com/agent-framework/agents/running-agents)
- [Migration from Semantic Kernel](https://learn.microsoft.com/agent-framework/migration-guide/from-semantic-kernel/)
