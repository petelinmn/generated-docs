---
title: "12 · Production: advanced"
lang: en
track: dotnet-ai
kind: module
doc: advanced
slug: 12-production
part: 3
tags: [dotnet, llm, cost, observability, rate-limiting, local-models]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 12 · Production: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~50 min

## A timeout of the first word

A common timeout does not fit: a long right answer may take a minute. A hang is visible earlier: the first word does not come.

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;
using System.Runtime.CompilerServices;
using var fast = new SlowModel(firstWord: 5);
using var stuck = new SlowModel(firstWord: 60_000);
foreach (var model in new[] { fast, stuck })
{
    try
    {
        await foreach (var update in FirstWithin(model.GetStreamingResponseAsync("When?"), TimeSpan.FromSeconds(1)))
            Console.Write(update.Text);
        Console.WriteLine();
    }
    catch (TimeoutException exception) { Console.WriteLine(exception.Message); }
}

// Only the wait for the first piece is limited: a long answer is not an error.
static async IAsyncEnumerable<ChatResponseUpdate> FirstWithin(
    IAsyncEnumerable<ChatResponseUpdate> source, TimeSpan limit, [EnumeratorCancellation] CancellationToken cancellationToken = default)
{
    using var stop = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
    await using var pieces = source.GetAsyncEnumerator(stop.Token);
    stop.CancelAfter(limit);
    bool any;
    try { any = await pieces.MoveNextAsync(); }
    catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested) { throw new TimeoutException("no first word, try another provider"); }
    stop.CancelAfter(Timeout.InfiniteTimeSpan);
    for (; any; any = await pieces.MoveNextAsync())
        yield return pieces.Current;
}

sealed class SlowModel(int firstWord) : DelegatingChatClient(new FakeChatClient((_, _) => new(ChatRole.Assistant, "The courier comes tomorrow.")))
{
    public override async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        await Task.Delay(firstWord, cancellationToken);
        await foreach (var update in base.GetStreamingResponseAsync(messages, options, cancellationToken)) yield return update;
    }
}
```

```text
The courier comes tomorrow.
no first word, try another provider
```

- After the first piece the limit is removed: `CancelAfter(InfiniteTimeSpan)`.
- A cancellation by the customer and running out of time are different cases; the `when` filter tells them apart.
- Before the first word one can switch to a fallback provider unnoticed. After it one cannot: the customer is already reading the beginning.

Retries and a fallback provider are covered in detail in [module 04](../04-pipeline-and-di/overview.en.md).

## A small and a large model

Most questions are simple. A cascade first asks the cheap model and, if it is unsure, the expensive one.

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;
using IChatClient small = new FakeChatClient((messages, _) => new(ChatRole.Assistant, messages[^1].Text.Length < 40 ? "small: at 70 degrees" : "NOT_SURE"));
using IChatClient large = new FakeChatClient((_, _) => new(ChatRole.Assistant, "large: a detailed answer"));
using var client = new CascadeClient(small, large);
foreach (var question in new[] { "How do I brew sencha?", "Compare the contract terms of two deliveries and count the penalty" })
    Console.WriteLine(await client.GetResponseAsync(question));
Console.WriteLine($"went to the large one: {client.Escalated}");

sealed class CascadeClient(IChatClient small, IChatClient large) : DelegatingChatClient(small)
{
    public int Escalated { get; private set; }

    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        var list = messages.ToList();
        var response = await base.GetResponseAsync(list, options, cancellationToken);
        if (!response.Text.Contains("NOT_SURE")) return response;
        Escalated++;
        return await large.GetResponseAsync(list, options, cancellationToken);
    }
}
```

```text
small: at 70 degrees
large: a detailed answer
went to the large one: 1
```

The weak point is who decides that an answer is bad. A confession of the model itself is unreliable; a checkable sign is better: the answer did not pass the schema, no source was found, the question is from a list of difficult topics. Instead of a cascade, routing by topic before the answer is possible. Both are compared on an [example set](../10-evaluation-and-testing/overview.en.md): with a share of escalations above a half a cascade costs more than one large model.

## A gradual release

A new prompt passed the evaluation, but customers will ask what is not in the set. So 5% see it first.

`app.cs`:

```csharp
using System.Security.Cryptography;
using System.Text;

string[] customers = [.. Enumerable.Range(1, 10_000).Select(n => $"customer-{n}")];
foreach (var percent in new[] { 5, 20, 100 })
    Console.WriteLine($"{percent}%: {customers.Count(name => IsNew(name, "prompt-v8", percent))} of {customers.Length}");
Console.WriteLine($"the 5% stay inside the 20%: {customers.Where(name => IsNew(name, "prompt-v8", 5)).All(name => IsNew(name, "prompt-v8", 20))}");

// string.GetHashCode differs in every process, so it does not fit here.
static bool IsNew(string customer, string experiment, int percent) =>
    BitConverter.ToUInt32(SHA256.HashData(Encoding.UTF8.GetBytes($"{experiment}:{customer}"))) % 100 < percent;
```

```text
5%: 510 of 10000
20%: 2016 of 10000
100%: 10000 of 10000
the 5% stay inside the 20%: True
```

- One customer always sees one version: the decision depends on their name.
- The name of the experiment is a part of the string: in another experiment the five percent are different.
- When the share grows to 20%, the first 5% stay inside.
- The prompt version is recorded in every trace, otherwise the groups cannot be compared.

Going back to the old version is a change of a setting and not a deployment.

## A local model

The code does not change: a local server is one more implementation of `IChatClient`.

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package OllamaSharp@5.*
#:property PublishAot=false
using Microsoft.Extensions.AI;
using OllamaSharp;

using IChatClient client = new OllamaApiClient(new Uri("http://localhost:11434"), "qwen3:4b");
Console.WriteLine(await client.GetResponseAsync("How do I brew sencha? Answer in one sentence."));
```

> ⚠️ To verify: the example is only compiled; running it requires an Ollama server and a downloaded model.

| | Cloud | Your own model |
|---|---|---|
| Data | goes to the provider | stays |
| Price | for tokens | for hardware, even without requests |
| Quality | higher for large ones | enough for narrow tasks |
| A failure | someone else's | yours |
| Version | may change | you change it yourself |

More in [local models](../../../llm/modules/11-local-models/overview.en.md).

## Typical mistakes

| Mistake | What it threatens | The right way |
|---|---|---|
| the `HttpClient` timeout of 100 seconds | long answers are cut | a limit for the first word |
| `GetHashCode` for splitting into groups | strings have a different one in every process | SHA-256 |
| a retry after streaming has started | the text appears twice | only before the first word |
| an API key in the settings of a repository | someone else's spending | a secret store, a managed identity |
| no cancellation when a tab is closed | paying for what nobody reads | pass the `CancellationToken` |

## Related materials

- [Pipeline and dependency injection](../04-pipeline-and-di/overview.en.md)
- [Evaluation and testing](../10-evaluation-and-testing/overview.en.md)
- [LLM in production](../../../llm/modules/15-production/overview.en.md)
- [Observability](../../../observability/overview.en.md)

## Sources

- [OllamaSharp](https://github.com/awaescher/OllamaSharp)
- [CancellationTokenSource.CancelAfter](https://learn.microsoft.com/dotnet/api/system.threading.cancellationtokensource.cancelafter)
- [Microsoft.Extensions.AI](https://learn.microsoft.com/dotnet/ai/microsoft-extensions-ai)
