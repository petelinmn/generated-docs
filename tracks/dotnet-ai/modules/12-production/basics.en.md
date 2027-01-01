---
title: "12 · Production: basics"
lang: en
track: dotnet-ai
kind: module
doc: basics
slug: 12-production
part: 3
tags: [dotnet, llm, cost, observability, rate-limiting, local-models]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 12 · Production: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [the pipeline](../04-pipeline-and-di/overview.en.md), [safety](../11-safety/overview.en.md) · **Time:** ~1 h

## What this module is about

The assistant was opened to customers. A week later a bill came three times higher than expected, and on Wednesday it did not answer for an hour, which became known from complaints. After the module the reader can:

- compute the price of an answer and find what raises it;
- limit spending per customer and per day;
- see requests to a model in tracing and metrics.

## Model: a taxi with a meter

An ordinary method is your own car: however often you call it, the price is the same. A model is a taxi: the meter runs for every word there and back, and **on every trip you carry the whole past conversation again**. The car may not come, and the company may change the driver. So one watches the meter, sets a limit and knows the phone of a second taxi.

```mermaid
flowchart LR
  Q["question"] --> L{"limit"}
  L -->|used up| N["a polite refusal"]
  L --> C{"in the cache?"}
  C -->|yes| A["answer"]
  C -->|no| M["model"] --> A
  M --> T["tokens, time, version<br/>→ metrics"]
```

## Preparation

Next to `app.cs` lies the fake client from [module 01](../01-first-chat/basics.en.md#preparation). The layers from this module work with a real provider without changes.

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

## The price of an answer

A provider charges separately for input and output tokens; output ones are usually several times more expensive. `response.Usage` says how many there were. In the [overview](overview.en.md) the layer `CostClient` sums the price by features:

```text
chat: 2 calls, 0.006129
delivery: 1 calls, 0.000075
```

- The name of the feature is passed in `AdditionalProperties`. A total sum would answer "expensive", and this table answers "the chat is expensive".
- The prices in the example are conventional. In a program they are kept in settings together with a date: they change.
- `CountingModel` counts words instead of tokens; with a real provider `Usage` is filled in by itself.

Why does a chat get more expensive? A model has no memory: the program sends the whole history with every question. Let us compute for 20,000 dialogs a day with six questions each:

`app.cs`:

```csharp
// 20 000 dialogs a day, 6 messages each; the whole history is sent every time.
const decimal input = 3m / 1_000_000, cached = 0.3m / 1_000_000, output = 15m / 1_000_000;
const int dialogs = 20_000, turns = 6, system = 1_500, question = 60, answer = 200;

decimal plain = 0, withCache = 0, shortHistory = 0;
for (var turn = 0; turn < turns; turn++)
{
    var history = turn * (question + answer);
    plain += (system + history + question) * input + answer * output;
    withCache += system * cached + (history + question) * input + answer * output;
    shortHistory += system * cached + (Math.Min(history, 2 * (question + answer)) + question) * input + answer * output;
}
Console.WriteLine($"plain: {plain * dialogs:0} a day");
Console.WriteLine($"cached prefix: {withCache * dialogs:0}");
Console.WriteLine($"and the last two turns only: {shortHistory * dialogs:0}");
```

```text
plain: 1156 a day
cached prefix: 670
and the last two turns only: 576
```

- **`plain`** is the whole history and the system prompt at the full price every time.
- **`cached prefix`**: the provider remembers the unchanged start of a request and charges less for it.
- The last line also has a short history. How to shorten it without losing the meaning is in [module 08](../08-agents/overview.en.md).

## A spending limit

First per customer. A limiter from .NET hands out tokens: three at once and one per minute.

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package System.Threading.RateLimiting@11.0.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;
using System.Threading.RateLimiting;
using IChatClient model = new FakeChatClient((_, _) => new(ChatRole.Assistant, "Tomorrow."));
using var limiter = PartitionedRateLimiter.Create<string, string>(customer => RateLimitPartition.GetTokenBucketLimiter(customer, _ => new()
{
    TokenLimit = 3, TokensPerPeriod = 1, ReplenishmentPeriod = TimeSpan.FromMinutes(1), QueueLimit = 0,
}));

foreach (var customer in new[] { "anna", "anna", "anna", "anna", "boris" })
{
    using var lease = limiter.AttemptAcquire(customer);
    Console.WriteLine(lease.IsAcquired
        ? $"{customer}: {await model.GetResponseAsync("When?")}"
        : $"{customer}: 429, retry after {(lease.TryGetMetadata(MetadataName.RetryAfter, out var wait) ? wait.TotalSeconds : 0)} s");
}
```

```text
anna: Tomorrow.
anna: Tomorrow.
anna: Tomorrow.
anna: 429, retry after 60 s
boris: Tomorrow.
```

Anna used up hers, Boris did not suffer. The refusal happened **before** the call to the model and cost nothing. In a web application a ready layer of [rate limiting](../../../aspnet-core/overview.en.md) does the same.

The second limit is common for a day:

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;
using var client = new BudgetClient(new FakeChatClient((_, _) => new(ChatRole.Assistant, "Tomorrow.")), limit: 25);
for (var i = 1; i <= 4; i++)
    Console.WriteLine($"{i}: {await client.GetResponseAsync("one two three four five six seven eight nine")}");

sealed class BudgetClient(IChatClient inner, long limit) : DelegatingChatClient(inner)
{
    private long _spent;

    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        var list = messages.ToList();
        if (Interlocked.Read(ref _spent) >= limit)
            return new(new ChatMessage(ChatRole.Assistant, "The assistant is resting today. Write to an employee."));
        var response = await base.GetResponseAsync(list, options, cancellationToken);
        Interlocked.Add(ref _spent, response.Usage?.TotalTokenCount ?? list.Sum(m => m.Text.Split(' ').Length) + response.Text.Split(' ').Length);
        return response;
    }
}
```

```text
1: Tomorrow.
2: Tomorrow.
3: Tomorrow.
4: The assistant is resting today. Write to an employee.
```

The third question still passed: the sum is checked before a request and grows after it. A small overspend is always possible, so a limit is also set in the provider's account: it works even if your code has a mistake.

## What is visible from outside

`UseOpenTelemetry` records every request by common naming rules. Here a receiver prints them on the screen; in production they go to an [observability system](../../../observability/overview.en.md).

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;
using System.Diagnostics;
using System.Diagnostics.Metrics;

using var spans = new ActivityListener
{
    ShouldListenTo = source => source.Name == "shop.ai",
    Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllData,
    ActivityStopped = span =>
    {
        Console.WriteLine($"span: {span.DisplayName}");
        foreach (var (key, value) in span.TagObjects.Where(tag => tag.Key.StartsWith("gen_ai")).OrderBy(tag => tag.Key))
            Console.WriteLine($"  {key} = {value}");
    },
};
ActivitySource.AddActivityListener(spans);
using var meters = new MeterListener { InstrumentPublished = (instrument, listener) => { if (instrument.Meter.Name == "shop.ai") listener.EnableMeasurementEvents(instrument); } };
meters.SetMeasurementEventCallback<int>((instrument, value, tags, _) => Console.WriteLine($"metric: {instrument.Name} = {value}"));
meters.SetMeasurementEventCallback<double>((instrument, _, _, _) => Console.WriteLine($"metric: {instrument.Name}"));
meters.Start();

using IChatClient client = new NamedModel().AsBuilder().UseOpenTelemetry(sourceName: "shop.ai").Build();
await client.GetResponseAsync("When will the tea arrive?", new() { ModelId = "small" });

sealed class NamedModel() : DelegatingChatClient(new FakeChatClient((_, _) => new(ChatRole.Assistant, "Tomorrow.")))
{
    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        var response = await base.GetResponseAsync(messages, options, cancellationToken);
        response.ModelId = "small-2026-11";
        response.Usage = new() { InputTokenCount = 9, OutputTokenCount = 2 };
        return response;
    }
}
```

```text
metric: gen_ai.client.operation.duration
metric: gen_ai.client.token.usage = 9
metric: gen_ai.client.token.usage = 2
span: chat small
  gen_ai.operation.name = chat
  gen_ai.provider.name =
  gen_ai.request.model = small
  gen_ai.response.model = small-2026-11
  gen_ai.usage.input_tokens = 9
  gen_ai.usage.output_tokens = 2
```

- The model `small` was requested, and `small-2026-11` answered: a name without a date points to the current version, and the provider may change it. Record both.
- The metrics are duration and tokens. Charts and alerts are built from them.
- The texts of the question and the answer are not here: they may contain personal data and are turned on separately.

The minimum set of charts: spending per day by features, the time to the first word, the share of errors and refusals, the share of answers with a negative mark from a customer.

## When to use

**Fits:** any assistant used by outsiders.

**Simpler is possible:** an internal tool for ten people needs only a limit at the provider and a log.

| A way to lower the price | Saving | What we pay with |
|---|---|---|
| a shorter history | big in chats | it forgets the beginning |
| the provider's prompt cache | big with a long prompt | the order of request parts |
| a smaller model | several times | quality, evaluation is needed |
| your own cache of answers | on repeats | outdated answers |
| `MaxOutputTokens` | protects from extremes | a cut answer |

## Try it yourself

<details>
<summary>Raise `turns` to 12 in the calculation. How many times does `plain` grow?</summary>

More than twice: an ever longer history is added to every question.

</details>

<details>
<summary>Set `TokenLimit = 1`. What does Anna see?</summary>

One answer and three refusals.

</details>

<details>
<summary>Remove `feature` from the question about delivery. Where does the sum go?</summary>

To the line `unknown`. If it grows, someone forgot to sign a call.

</details>

## Beginner mistakes

- ❌ Looking only at the total bill → ✅ by features and customers.
- ❌ Retrying endlessly on error 429 → ✅ wait for the given time, two or three attempts.
- ❌ The name of a model in twenty places → ✅ in settings.
- ❌ Waiting for the whole answer → ✅ streaming: the first word comes in fractions of a second.

## Summary

- Spending grows because of the history and not because of questions.
- A limit per customer, a limit per day and a limit at the provider complement each other.
- Tokens, time and the model version are recorded, without personal data.

This is the last module of the roadmap. The path of the track: the first request → tools → a pipeline → your own data → agents → measurement → protection → production. A good continuation is to build an assistant for your own task and start with an example set from [module 10](../10-evaluation-and-testing/overview.en.md).

## Related materials

- [Pipeline and dependency injection](../04-pipeline-and-di/overview.en.md)
- [Evaluation and testing](../10-evaluation-and-testing/overview.en.md)
- [LLM in production](../../../llm/modules/15-production/overview.en.md)
- [Observability](../../../observability/overview.en.md)

## Sources

- [Microsoft.Extensions.AI: IChatClient](https://learn.microsoft.com/dotnet/ai/ichatclient)
- [OpenTelemetry: generative AI semantic conventions](https://opentelemetry.io/docs/specs/semconv/gen-ai/)
- [Rate limiting in .NET](https://learn.microsoft.com/dotnet/core/extensions/http-ratelimiter)
