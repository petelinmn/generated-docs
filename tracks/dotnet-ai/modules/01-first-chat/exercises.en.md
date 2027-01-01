---
title: "Exercises: 01 · The first chat"
lang: en
track: dotnet-ai
kind: module
doc: exercises
slug: 01-first-chat
part: 1
tags: [dotnet, llm, chat-completion, streaming]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# Exercises: 01 · The first chat

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers. The file `FakeChatClient.cs` is from the section ["Preparation"](basics.en.md#preparation).

## 1. A console chat

**Task:** write a console dialog with streaming and memory; the word `exit` ends the program.

<details>
<summary>Hint</summary>


Collect the pieces into a list and pass it to `AddMessages`.


</details>

<details>
<summary>Solution</summary>


`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

using IChatClient client = new FakeChatClient((messages, _) =>
    new(ChatRole.Assistant, $"answer to question {messages.Count(m => m.Role == ChatRole.User)}"));

Console.SetIn(new StringReader("Hello\nWhere is my order?\nexit\n"));   // remove this line for a live dialog
List<ChatMessage> history = [new(ChatRole.System, "You help customers of a tea shop.")];
while (Console.ReadLine() is { } line && line != "exit")
{
    history.Add(new(ChatRole.User, line));
    List<ChatResponseUpdate> updates = [];
    await foreach (var update in client.GetStreamingResponseAsync(history))
    {
        Console.Write(update.Text);
        updates.Add(update);
    }
    Console.WriteLine();
    history.AddMessages(updates);
}
```

```text
answer to question 1
answer to question 2
```


</details>

## 2. The cost of a dialog

**Task:** add up the consumption of two requests and compute the price at $4 and $20 per million input and output tokens.

<details>
<summary>Hint</summary>


`UsageDetails` has the method `Add`.


</details>

<details>
<summary>Solution</summary>


```csharp
#:package Microsoft.Extensions.AI@11.1.0
using Microsoft.Extensions.AI;

UsageDetails total = new();
foreach (var usage in new UsageDetails[]
{
    new() { InputTokenCount = 1_000, OutputTokenCount = 200 },
    new() { InputTokenCount = 1_300, OutputTokenCount = 150 },
})
    total.Add(usage);

const decimal inputPrice = 4m, outputPrice = 20m;           // per million tokens, an example
var cost = (total.InputTokenCount * inputPrice + total.OutputTokenCount * outputPrice) / 1_000_000m;
Console.WriteLine($"{total.InputTokenCount} + {total.OutputTokenCount} tokens = ${cost:0.0000}");
```

```text
2300 + 350 tokens = $0.0162
```


</details>

## 3. A dialog with limited memory

**Task:** the class `Conversation` keeps at most N messages, always adds the rules and starts the history from a customer's question.

<details>
<summary>Hint</summary>


Keep the rules separately and put them first in every request.


</details>

<details>
<summary>Solution</summary>


`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

using IChatClient client = new FakeChatClient((messages, _) =>
    new(ChatRole.Assistant, $"messages in the request: {messages.Count}"));
Conversation conversation = new(client, "You help customers.", maximum: 4);
for (var i = 1; i <= 4; i++)
    Console.WriteLine(await conversation.AskAsync($"question {i}"));

sealed class Conversation(IChatClient client, string instructions, int maximum)
{
    private readonly List<ChatMessage> _history = [];

    public async Task<string> AskAsync(string question, CancellationToken cancellationToken = default)
    {
        _history.Add(new(ChatRole.User, question));
        while (_history.Count > maximum || _history[0].Role != ChatRole.User)
            _history.RemoveAt(0);                           // start from a question of the customer
        var response = await client.GetResponseAsync(
            [new(ChatRole.System, instructions), .. _history], cancellationToken: cancellationToken);
        _history.AddMessages(response);
        return response.Text;
    }
}
```

```text
messages in the request: 2
messages in the request: 4
messages in the request: 4
messages in the request: 4
```

A request has the rules and at most four messages. Sometimes there are four instead of five: after the cut an answer turned out to be first, and it was removed too.


</details>

## 4. A time meter

**Task:** a layer over a client records the duration of an ordinary call, and for a stream also the time to the first piece.

<details>
<summary>Hint</summary>


`DelegatingChatClient`, `Stopwatch.GetTimestamp`; override both methods.


</details>

<details>
<summary>Solution</summary>


`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using System.Diagnostics;
using Microsoft.Extensions.AI;

List<string> log = [];
using IChatClient client = new TimedClient(new FakeChatClient((_, _) =>
    new(ChatRole.Assistant, "Tomorrow before noon.")), log);
await client.GetResponseAsync("When?");
await foreach (var _ in client.GetStreamingResponseAsync("When?")) { }
Console.WriteLine(string.Join("\n", log));

sealed class TimedClient(IChatClient inner, List<string> log) : DelegatingChatClient(inner)
{
    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        var start = Stopwatch.GetTimestamp();
        try { return await base.GetResponseAsync(messages, options, cancellationToken); }
        finally { Write("whole", start); }
    }

    public override async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null,
        [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var start = Stopwatch.GetTimestamp();
        var first = true;
        await foreach (var update in base.GetStreamingResponseAsync(messages, options, cancellationToken))
        {
            if (first) Write("first piece", start);
            first = false;
            yield return update;
        }
        Write("stream", start);
    }

    private void Write(string name, long start) =>
        log.Add($"{name}: {(Stopwatch.GetElapsedTime(start).TotalSeconds < 5 ? "fast" : "slow")}");
}
```

```text
whole: fast
first piece: fast
stream: fast
```

The time to the first piece is the main thing a user notices.


</details>
