---
title: "01 · The first chat: basics"
lang: en
track: dotnet-ai
kind: module
doc: basics
slug: 01-first-chat
part: 1
tags: [dotnet, llm, chat-completion, streaming]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 01 · The first chat: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [async/await](../../../csharp/modules/10-async-await/overview.en.md), [how language models work](../../../llm/modules/01-how-llms-work/overview.en.md) · **Time:** ~1 h

## What this module is about

The support of a shop answers the same questions: where the order is, how to return tea, whether delivery works on holidays. A language model can prepare a part of the answers. The track builds such an assistant; the first step is to learn to talk to a model. After the module the reader can:

- send a message to a model and get a response;
- keep a dialog with memory;
- show a response as it appears.

## The model: letters to a forgetful expert

A language model is an expert who answers by letters and forgets everything at once. For the expert to understand the question "and when will it arrive?", all the past correspondence is put into the envelope. The memory of the dialog is kept by the application, not by the model.

```mermaid
sequenceDiagram
  participant A as application
  participant M as model
  A->>M: [question 1]
  M-->>A: answer 1
  A->>M: [question 1, answer 1, question 2]
  M-->>A: answer 2
```

`IChatClient` from the package Microsoft.Extensions.AI is a mailbox: the letters are the same whoever answers, OpenAI, Anthropic or a model on your own computer.

## Preparation

The examples are single-file programs of .NET 11. Each is saved as `app.cs` and started with `dotnet run app.cs`; the line `#:package` adds packages.

A real model costs money and answers differently every time, so a **fake client** answers in the examples: a function written by the author of the example. The file `FakeChatClient.cs` lies next to `app.cs`:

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

The structure of the class does not matter now; the main thing is the first parameter, a function "messages → answer". The SDK may show the warning CA2266 about a `#!` line; it does not affect the work.

## The first request

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

using IChatClient client = new FakeChatClient((messages, _) =>
    new(ChatRole.Assistant, $"I have received: {messages[^1].Text}"));

ChatResponse response = await client.GetResponseAsync("Where is my order 1042?");
Console.WriteLine(response.Text);
```

```text
I have received: Where is my order 1042?
```

- `using` closes the client at the end of the program.
- A string turns into one user message.
- `response.Text` is the text of the response. The rest of its content is examined in [advanced](advanced.en.md).

## A dialog

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

using IChatClient client = new FakeChatClient((messages, _) =>
{
    var known = messages.Any(m => m.Role == ChatRole.User && m.Text.Contains("1042"));
    return new(ChatRole.Assistant, known ? "Order 1042 is on its way." : "Which order do you mean?");
});

Console.WriteLine(await client.GetResponseAsync("The number is 1042."));
Console.WriteLine(await client.GetResponseAsync("When will it arrive?"));      // the model has forgotten

List<ChatMessage> history = [new(ChatRole.System, "You help customers of a tea shop.")];
foreach (var question in new[] { "The number is 1042.", "When will it arrive?" })
{
    history.Add(new(ChatRole.User, question));
    ChatResponse response = await client.GetResponseAsync(history);
    history.AddMessages(response);
}
foreach (var message in history)
    Console.WriteLine($"{message.Role,-9} | {message.Text}");
```

```text
Order 1042 is on its way.
Which order do you mean?
system    | You help customers of a tea shop.
user      | The number is 1042.
assistant | Order 1042 is on its way.
user      | When will it arrive?
assistant | Order 1042 is on its way.
```

The second line of the output shows the forgetfulness: there was no order number in the second request. With a history the number goes together with the question, and the answer is right.

**Roles** tell the model who the author of a message is:

| Role | Who | Content |
|---|---|---|
| `System` | the developer | rules and tone |
| `User` | a person | a question |
| `Assistant` | the model | an answer |
| `Tool` | a program | the result of a tool, [module 03](../03-tool-calling/overview.en.md) |

`AddMessages` moves everything returned by the model into the history. If this call is forgotten, the model does not see its own answers.

## A response in pieces

A full response of a real model may take tens of seconds. **Streaming** shows the text at once:

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

using IChatClient client = new FakeChatClient((_, _) =>
    new(ChatRole.Assistant, "Your order will arrive tomorrow before noon."));

List<ChatMessage> history = [new(ChatRole.User, "When will my order arrive?")];
List<ChatResponseUpdate> updates = [];
await foreach (ChatResponseUpdate update in client.GetStreamingResponseAsync(history))
{
    Console.Write($"[{update.Text}]");
    updates.Add(update);
}
Console.WriteLine();
history.AddMessages(updates);
Console.WriteLine($"{history.Count} messages, {updates.Count} pieces");
```

```text
[Your ][order ][will ][arrive ][tomorrow ][before ][noon. ]
2 messages, 7 pieces
```

The separate pieces are in square brackets. For the history they are put together again: `AddMessages` also accepts a list of pieces.

## A real model

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI.OpenAI@11.1.0
#:package Anthropic@13.25.0
#:package OllamaSharp@5.5.7
using Anthropic;
using Microsoft.Extensions.AI;
using OllamaSharp;
using OpenAI;

string provider = args.FirstOrDefault() ?? "ollama";
using IChatClient client = provider switch
{
    "openai" => new OpenAIClient(Environment.GetEnvironmentVariable("OPENAI_API_KEY"))
        .GetChatClient(args[1]).AsIChatClient(),
    "anthropic" => new AnthropicClient().AsIChatClient("claude-opus-5-6"),     // ANTHROPIC_API_KEY
    _ => new OllamaApiClient(new Uri("http://localhost:11434"), "llama3.2"),   // a local model, no key
};
Console.WriteLine(await client.GetResponseAsync("Say hello to a customer of a tea shop."));
```

Only the creation of the client changes; the rest of the code of the track stays the same. The key is kept in an environment variable, not in the code. Ollama runs open models on your own computer: free, but slower and weaker.

> ⚠️ Check: with real providers the example was only built, not run; model names change, so look at the documentation of the providers.

## When to use it

**Suitable:** free text as input or output: answer, retell, classify, extract data.

**Not suitable, take something else:**

- an exact algorithm is known → ordinary code: cheap and predictable;
- the status of an order or a balance → a query to the database; the model can only report it nicely;
- no mistake is acceptable → a person checks the answer.

| Library | When |
|---|---|
| Microsoft.Extensions.AI | the foundation: a common interface, tools, a cache, tracing |
| the library of a provider | its special features are needed |
| Microsoft Agent Framework | agents and workflows, [module 08](../08-agents/overview.en.md) |
| Semantic Kernel | existing projects; for new agents Microsoft develops Agent Framework |

## Try it yourself

<details>
<summary>Remove `history.AddMessages(response)`. What changes in the dialog?</summary>


The answer stays right: the number is in the user's message. But the history has no answers of the assistant, and the model cannot respond to "repeat that".


</details>

<details>
<summary>What does `Console.WriteLine(response)` print instead of `response.Text`?</summary>


The same: `ToString()` of a response returns the text. The dialog example does exactly this.


</details>

<details>
<summary>Change the role of the question to `ChatRole.System`. Why is it dangerous?</summary>


A real model would take the customer's words as rules of the developer. The input of a person always goes with the role `User`.


</details>

## Beginner mistakes

- ❌ Expecting the model to remember the last call → ✅ pass the history.
- ❌ One history list for all customers → ✅ a separate one for every dialog.
- ❌ A key in the code → ✅ an environment variable or a secret store.
- ❌ Creating a provider client in every method → ✅ one instance through [dependency injection](../../../csharp/modules/13-di-config-logging/overview.en.md).

## Summary

- `IChatClient` separates the application from the provider.
- A history is a list of messages with roles, and the application keeps it.
- Streaming gives the text at once, the history is assembled from pieces.

**Next:** how to explain rules to a model and get a C# object instead of text, in [module 02](../02-prompts-and-structured-output/overview.en.md).

## Related materials

- [LLM APIs](../../../llm/modules/03-llm-apis/overview.en.md)
- [How LLMs work](../../../llm/modules/01-how-llms-work/overview.en.md)
- [Async/await](../../../csharp/modules/10-async-await/overview.en.md)

## Sources

- [Microsoft.Extensions.AI libraries](https://learn.microsoft.com/dotnet/ai/microsoft-extensions-ai)
- [Use the IChatClient interface](https://learn.microsoft.com/dotnet/ai/ichatclient)
