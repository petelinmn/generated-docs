---
title: "01 · The first chat: advanced"
lang: en
track: dotnet-ai
kind: module
doc: advanced
slug: 01-first-chat
part: 1
tags: [dotnet, llm, chat-completion, streaming]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 01 · The first chat: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

The file `FakeChatClient.cs` is from the section ["Preparation"](basics.en.md#preparation).

## Request options

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

using IChatClient client = new FakeChatClient((_, options) =>
    new(ChatRole.Assistant, $"{options?.Instructions} | {options?.MaxOutputTokens} | {options?.Temperature}"));

ChatOptions common = new() { Instructions = "Answer in one sentence.", MaxOutputTokens = 300 };
Console.WriteLine(await client.GetResponseAsync("Hi", common));

ChatOptions precise = common.Clone();
precise.Temperature = 0;
Console.WriteLine(await client.GetResponseAsync("Hi", precise));
Console.WriteLine(common.Temperature is null);
```

```text
Answer in one sentence. | 300 |
Answer in one sentence. | 300 | 0
True
```

`ChatOptions` are passed with every call. A field that is not set is `null`: the value of the provider applies. A provider may not support an option; then it is skipped or causes an error. `Clone()` protects the common sample from editing.

| Field | Meaning |
|---|---|
| `Instructions` | rules; they complement the system message |
| `MaxOutputTokens` | a limit on the length of the response |
| `Temperature`, `TopP`, `TopK` | diversity of responses; some new models reject them |
| `Reasoning` | the depth of reasoning and its output |
| `ModelId` | another model for this request |
| `StopSequences`, `Seed` | stop strings; reproducibility if supported |
| `ResponseFormat`, `Tools`, `ToolMode` | modules 02 and 03 |

## A response from the inside

```csharp
#:package Microsoft.Extensions.AI@11.1.0
using Microsoft.Extensions.AI;

ChatResponse response = new(new ChatMessage(ChatRole.Assistant,
[
    new TextReasoningContent("The order left the warehouse yesterday."),
    new TextContent("It will arrive "),
    new TextContent("tomorrow."),
]))
{
    ModelId = "demo-model",
    FinishReason = ChatFinishReason.Length,
    Usage = new() { InputTokenCount = 420, OutputTokenCount = 60, ReasoningTokenCount = 45 },
};

Console.WriteLine(response.Text);                           // only the text parts
foreach (AIContent content in response.Messages[0].Contents)
    Console.WriteLine($"  {content.GetType().Name}");
Console.WriteLine($"{response.FinishReason}: {response.Usage!.InputTokenCount} in, {response.Usage.OutputTokenCount} out");
if (response.FinishReason == ChatFinishReason.Length)
    Console.WriteLine("The answer was cut off by the limit.");
```

```text
It will arrive tomorrow.
  TextReasoningContent
  TextContent
  TextContent
length: 420 in, 60 out
The answer was cut off by the limit.
```

A message consists of parts (`AIContent`): text, reasoning, a tool call, a file. `Text` joins only the text ones. `FinishReason` must be checked: `Length` means the response is cut off, `ContentFilter` that it was rejected by a filter, `ToolCalls` that the model asks for a tool, `Stop` is an ordinary end.

A **token** is a piece of a word, the unit of payment. `Usage` shows the consumption; the cost is computed from it, [module 12](../12-production/overview.en.md).

## Pictures and files

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

using IChatClient client = new FakeChatClient((messages, _) =>
{
    var picture = messages[^1].Contents.OfType<DataContent>().Single();
    return new(ChatRole.Assistant, $"I see a file {picture.MediaType}, {picture.Data.Length} bytes.");
});

byte[] photo = [0x89, 0x50, 0x4E, 0x47];                    // File.ReadAllBytes("box.png")
ChatMessage message = new(ChatRole.User,
[
    new TextContent("Is the box damaged?"),
    new DataContent(photo, "image/png"),
]);
Console.WriteLine(await client.GetResponseAsync(message));
```

```text
I see a file image/png, 4 bytes.
```

`DataContent` carries the bytes themselves, `UriContent` a link. The model must be able to work with images; a large file costs many tokens.

## A long dialog

The history grows with every question, and the price and the delay with it. A model also has a limit, the **context window**.

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:property NoWarn=MEAI001
using Microsoft.Extensions.AI;

List<ChatMessage> history = [new(ChatRole.System, "You help customers.")];
for (var i = 1; i <= 5; i++)
{
    history.Add(new(ChatRole.User, $"question {i}"));
    history.Add(new(ChatRole.Assistant, $"answer {i}"));
}

IChatReducer reducer = new MessageCountingChatReducer(4);
var shorter = await reducer.ReduceAsync(history, CancellationToken.None);
Console.WriteLine($"{history.Count} -> {shorter.Count()}");
Console.WriteLine(string.Join(", ", shorter.Select(m => m.Text)));
```

```text
11 -> 5
You help customers., question 4, answer 4, question 5, answer 5
```

`MessageCountingChatReducer` keeps the system message and the last N; `SummarizingChatReducer` replaces the old part with a short summary, for which it calls a model itself. Both are marked experimental, hence `NoWarn=MEAI001`. More about what to put into a request is in [context engineering](../../../llm/modules/12-context-engineering/overview.en.md).

## Cancellation and errors

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

using IChatClient client = new FakeChatClient((_, _) =>
    new(ChatRole.Assistant, string.Join(' ', Enumerable.Repeat("word", 10_000))));

using CancellationTokenSource stop = new();
var received = 0;
try
{
    await foreach (var _ in client.GetStreamingResponseAsync("Tell me everything", cancellationToken: stop.Token))
        if (++received == 5)
            stop.Cancel();                                  // the customer has closed the window
}
catch (OperationCanceledException)
{
    Console.WriteLine($"stopped after {received} pieces");
}
```

```text
stopped after 5 pieces
```

A cancellation token is always passed: a stopped request no longer spends money. Network and limit errors come as exceptions of the provider's library: there is no common type, so retries are set up at the provider or in the [pipeline](../04-pipeline-and-di/overview.en.md).

## Common mistakes

| Mistake | Consequence | The right way |
|---|---|---|
| not checking `FinishReason` | a cut response is shown as complete | handle `Length` |
| cutting the history in the middle of a question–answer pair | loss of meaning, an error with tool calls | cut at questions |
| a shared mutable `ChatOptions` | settings of one request get into another | `Clone()` |
| no cancellation token | paying for unneeded responses | `HttpContext.RequestAborted` |

## Related materials

- [LLM APIs](../../../llm/modules/03-llm-apis/overview.en.md)
- [How LLMs work](../../../llm/modules/01-how-llms-work/overview.en.md)
- [Async/await](../../../csharp/modules/10-async-await/overview.en.md)

## Sources

- [Use the IChatClient interface](https://learn.microsoft.com/dotnet/ai/ichatclient)
- [ChatOptions](https://learn.microsoft.com/dotnet/api/microsoft.extensions.ai.chatoptions)
