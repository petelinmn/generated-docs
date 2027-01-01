---
title: "12 · Production"
lang: en
track: dotnet-ai
kind: module
doc: overview
slug: 12-production
part: 3
levels: [1, 2, 3, 4]
tags: [dotnet, llm, cost, observability, rate-limiting, local-models]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 12 · Production

🌐 [Русский](overview.ru.md) · **English**

> An assistant in production is a bill for tokens, someone else's service that is sometimes silent, and answers that may get worse without a single edit of the code.

## In brief

The module is about what changes after the launch: cost, limits, tracing, provider failures, releasing a new version of a prompt and local models.

## Key ideas

- The price depends on tokens, and it grows because of the dialog history.
- Spending is counted by features and customers and not as one sum.
- Limits are placed before the request to the model.
- The time to the first word matters and not the time to the end of the answer.
- A new model and a new prompt are released to a part of the customers.

## Minimal example

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;
using IChatClient client = new CostClient(new CountingModel(), inputPrice: 3m, outputPrice: 15m);
await client.GetResponseAsync("When will the tea arrive?", new() { AdditionalProperties = new() { ["feature"] = "delivery" } });
await client.GetResponseAsync(string.Join(' ', Enumerable.Repeat("history", 2000)), new() { AdditionalProperties = new() { ["feature"] = "chat" } });
await client.GetResponseAsync("And the price?", new() { AdditionalProperties = new() { ["feature"] = "chat" } });
foreach (var (feature, sum) in ((CostClient)client).Spent)
    Console.WriteLine($"{feature}: {sum.Calls} calls, {sum.Money:0.000000}");

sealed class CostClient(IChatClient inner, decimal inputPrice, decimal outputPrice) : DelegatingChatClient(inner)
{
    public SortedDictionary<string, (int Calls, decimal Money)> Spent { get; } = [];

    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        var response = await base.GetResponseAsync(messages, options, cancellationToken);
        var feature = options?.AdditionalProperties?["feature"]?.ToString() ?? "unknown";
        // Prices are given for a million tokens.
        var money = ((response.Usage?.InputTokenCount ?? 0) * inputPrice + (response.Usage?.OutputTokenCount ?? 0) * outputPrice) / 1_000_000;
        lock (Spent)
        {
            var (calls, sum) = Spent.GetValueOrDefault(feature);
            Spent[feature] = (calls + 1, sum + money);
        }
        return response;
    }
}

// Counts words as tokens: enough to see where the money goes.
sealed class CountingModel() : DelegatingChatClient(new FakeChatClient((_, _) => new(ChatRole.Assistant, "The courier comes tomorrow.")))
{
    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        var list = messages.ToList();
        var response = await base.GetResponseAsync(list, options, cancellationToken);
        response.Usage = new() { InputTokenCount = list.Sum(m => m.Text.Split(' ').Length), OutputTokenCount = response.Text.Split(' ').Length };
        return response;
    }
}
```

```text
chat: 2 calls, 0.006129
delivery: 1 calls, 0.000075
```

Two chat calls cost eighty times more than a question about delivery: one long history weighs more than all the questions.

## When to use it and when not

| Situation | What is needed |
|---|---|
| a prototype for yourself | a spending limit at the provider |
| an assistant on a site | everything from the basic part |
| data must not go outside | a local model |
| thousands of similar documents at night | the provider's batch mode |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | what an answer costs, what to measure, how to limit spending |
| [2. Advanced](advanced.en.md) | a timeout of the first word, choosing a model, a gradual release, a local model |
| [3. Expert](expert.en.md) | the prompt cache, changing a model, analysing failures, reference, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn dotnet-ai 12-production level 5` |
| 6. Tests | not created yet — `/learn dotnet-ai 12-production level 6` |

## Related materials

- [Pipeline and dependency injection](../04-pipeline-and-di/overview.en.md)
- [Evaluation and testing](../10-evaluation-and-testing/overview.en.md)
- [LLM in production](../../../llm/modules/15-production/overview.en.md)
- [Observability](../../../observability/overview.en.md)
