---
title: "01 · The first chat: expert"
lang: en
track: dotnet-ai
kind: module
doc: expert
slug: 01-first-chat
part: 1
tags: [dotnet, llm, chat-completion, streaming]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 01 · The first chat: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced](advanced.en.md) · **Time:** ~45 min

## What the library consists of

| Package | Contents | For whom |
|---|---|---|
| `Microsoft.Extensions.AI.Abstractions` | interfaces, messages, content, tools | authors of libraries |
| `Microsoft.Extensions.AI` | a pipeline, function calling, a cache, telemetry, structured output | applications |
| `Microsoft.Extensions.AI.OpenAI` | conversion of OpenAI clients | applications |
| `Microsoft.Extensions.AI.Evaluation.*` | quality evaluation, [module 10](../10-evaluation-and-testing/overview.en.md) | tests |

Besides `IChatClient` there are `IEmbeddingGenerator`, `IImageGenerator`, `ISpeechToTextClient`, `ITextToSpeechClient`, `IRealtimeClient`, `IDecisionClient`, `IHostedFileClient`; some of them are marked experimental.

## Kinds of content

| Type | What it carries |
|---|---|
| `TextContent` | text, possibly with `Annotations`, links to sources |
| `TextReasoningContent` | reasoning; it is returned to the provider unchanged |
| `DataContent`, `UriContent`, `HostedFileContent` | bytes, a link, a file at the provider |
| `FunctionCallContent`, `FunctionResultContent` | a call and a result of a tool |
| `ToolApprovalRequestContent`, `ToolApprovalResponseContent` | a request and a response of an approval |
| `UsageContent` | consumption that comes with the last piece of a stream |
| `ErrorContent` | a non-fatal error |

`RawRepresentation` keeps the original object of the provider, `AdditionalProperties` extra fields, `RawRepresentationFactory` in the options creates the original request. This is a way to special features without giving up the interface.

## Your own layer over a client

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

using IChatClient client = new PoliteClient(new FakeChatClient((_, _) =>
    new(ChatRole.Assistant, "Tomorrow.")));
Console.WriteLine(await client.GetResponseAsync("When?"));
Console.WriteLine(client.GetService<FakeChatClient>() is not null);
Console.WriteLine(client.GetService<ChatClientMetadata>() is null);

sealed class PoliteClient(IChatClient inner) : DelegatingChatClient(inner)
{
    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        var response = await base.GetResponseAsync(messages, options, cancellationToken);
        response.Messages.Add(new(ChatRole.Assistant, "Thank you for the question!"));
        return response;
    }
}
```

```text
Tomorrow.
Thank you for the question!
True
True
```

`DelegatingChatClient` passes everything to the inner client, and you override what is needed. Only the ordinary call is overridden here: with streaming the politeness disappears, so in practice both methods are overridden. `GetService` goes through the layers and finds an inner object; `ChatClientMetadata` tells the name of the provider and the model, and the fake client does not give it.

The contract of the interface: a client is safe for simultaneous calls, does not change the passed messages and options after returning, messages may be enumerated more than once. A service that keeps the history itself returns a `ConversationId`; then the next request passes it and only the new messages.

## Gotchas

```csharp
#:package Microsoft.Extensions.AI@11.1.0
using Microsoft.Extensions.AI;

ChatResponseUpdate[] updates =
[
    new(ChatRole.Assistant, "It will ") { MessageId = "1" },
    new(ChatRole.Assistant, "arrive") { MessageId = "1" },
    new(ChatRole.Assistant, "Anything else?") { MessageId = "2" },
];
ChatResponse joined = updates.ToChatResponse();
Console.WriteLine($"{joined.Messages.Count} messages: {string.Join(" / ", joined.Messages.Select(m => m.Text))}");

ChatMessage onlyCall = new(ChatRole.Assistant, [new FunctionCallContent("1", "find_order")]);
Console.WriteLine($"text: '{onlyCall.Text}', parts: {onlyCall.Contents.Count}");

Console.WriteLine(new ChatRole("USER") == ChatRole.User);
Console.WriteLine(new ChatOptions().Temperature is null);   // null: the default of the provider
```

```text
2 messages: It will arrive / Anything else?
text: '', parts: 1
True
True
```

- `ToChatResponse` divides pieces into messages by `MessageId`.
- `Text` is empty if a message has only a tool call: checking "the response is empty" by it is wrong.
- Roles are compared ignoring case.
- There may be no tokens in `Usage`: a provider does not have to report them.
- The same question gives different responses even with `Temperature = 0`.

## Interview questions

<details>
<summary>Why `IChatClient` if there is a library of the provider?</summary>


A change of provider, one pipeline (a cache, logs, tools), a fake client in tests. The price: special features are available through `RawRepresentation`.


</details>

<details>
<summary>How does a model remember a dialog?</summary>


It does not. The application passes the history, or a `ConversationId` if the service keeps it.


</details>

<details>
<summary>What to do if the history does not fit into the window?</summary>


Keep the last messages, summarize the old ones, move facts to a database and search for what is needed.


</details>

<details>
<summary>Why streaming if the total time is the same?</summary>


The first words are visible at once, an unneeded response can be stopped, there is no timeout of a long request.


</details>

<details>
<summary>Which values of `FinishReason` must be handled?</summary>


`Length`, `ContentFilter`, `ToolCalls`; `Stop` is normal.


</details>

<details>
<summary>How do `Instructions` differ from a system message?</summary>


It is a request option: convenient to set in one place, and it does not get into the history. The provider's client adds it to the system messages.


</details>

<details>
<summary>Is `IChatClient` thread-safe?</summary>


Implementations must withstand simultaneous calls, so a client is registered as a singleton. The history is separate for every dialog.


</details>

<details>
<summary>How to test code with a model?</summary>


A fake `IChatClient` with known answers; the quality of a real model is checked by separate evaluations.


</details>

<details>
<summary>Where to keep the key?</summary>


In a secret store or an environment variable; in a cloud a managed identity without a key is better. A model is not called from a browser or a mobile application.


</details>

<details>
<summary>Microsoft.Extensions.AI, Semantic Kernel or Agent Framework?</summary>


The first is the foundation. Agent Framework is agents and workflows on top of it. Semantic Kernel is the predecessor, and it also relies on these abstractions.


</details>

## Code review checklist

- The application depends on `IChatClient`.
- The history is separated by dialogs and limited in size.
- The input of a person goes only with the role `User`.
- `FinishReason` is checked, a cancellation token is passed.
- There are no keys in the code and logs.
- `Usage` is recorded.
- Your own layer overrides both the ordinary call and streaming.

## Related materials

- [LLM APIs](../../../llm/modules/03-llm-apis/overview.en.md)
- [How LLMs work](../../../llm/modules/01-how-llms-work/overview.en.md)
- [Async/await](../../../csharp/modules/10-async-await/overview.en.md)

## Sources

- [IChatClient](https://learn.microsoft.com/dotnet/api/microsoft.extensions.ai.ichatclient)
- [DelegatingChatClient](https://learn.microsoft.com/dotnet/api/microsoft.extensions.ai.delegatingchatclient)
- [The source code of Microsoft.Extensions.AI](https://github.com/dotnet/extensions/tree/main/src/Libraries)
