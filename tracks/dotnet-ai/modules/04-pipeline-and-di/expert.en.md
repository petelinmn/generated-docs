---
title: "04 · Pipeline and dependency injection: expert"
lang: en
track: dotnet-ai
kind: module
doc: expert
slug: 04-pipeline-and-di
part: 1
tags: [dotnet, llm, middleware, dependency-injection, caching, retry]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 04 · Pipeline and dependency injection: expert

🌐 [Русский](expert.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · [2. Advanced](advanced.en.md) · **3. Expert** · [4. Quiz](quiz.en.md)

**Prerequisites:** [advanced theory](advanced.en.md) · **Time:** ~45 min

The file `FakeChatClient.cs` is from the section ["Preparation"](basics.en.md#preparation).

## Reference

| Element | Details |
|---|---|
| `ChatClientBuilder(IChatClient)` or `(Func<IServiceProvider, IChatClient>)` | the second variant postpones the creation until `Build` |
| `Use(Func<IChatClient, IChatClient>)` | a layer as a class |
| `Use(Func<IChatClient, IServiceProvider, IChatClient>)` | the same with services |
| `Use(shared)` | one function for both calls; it does not see the response |
| `Use(getResponse, getStreaming)` | two functions; if only one is given, the other is derived from it |
| `AddChatClient(…, lifetime)` | `Singleton` by default |
| `AddKeyedChatClient(key, …)` | several models in one container |
| `ConfigureOptions(o => …)` | works with a copy of the call's options |
| `DistributedCachingChatClient.CacheKeyAdditionalValues` | an addition to the key: the customer, the version of the prompt |
| `RoutingChatClient.Create` | a choice of the client for every request, experimental |

## The cache key and streaming

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package Microsoft.Extensions.Caching.Memory@11.0.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

var calls = 0;
IDistributedCache cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
using IChatClient client = new FakeChatClient((_, _) => new(ChatRole.Assistant, $"answer {++calls}"))
    .AsBuilder().UseDistributedCache(cache).Build();

await Ask("the first", "When?", null);
await Ask("the same", "When?", null);
await Ask("one space more", "When? ", null);
await Ask("temperature 0", "When?", new() { Temperature = 0 });
await Ask("temperature 0 again", "When?", new() { Temperature = 0 });

var pieces = 0;
await foreach (var _ in client.GetStreamingResponseAsync("When?")) pieces++;
Console.WriteLine($"streaming: pieces {pieces}, calls of the model {calls}");

async Task Ask(string name, string question, ChatOptions? options) =>
    Console.WriteLine($"{name,-20} {await client.GetResponseAsync(question, options)}");
```

```text
the first            answer 1
the same             answer 1
one space more       answer 2
temperature 0        answer 3
temperature 0 again  answer 3
streaming: pieces 2, calls of the model 4
```

The key is a hash of the messages and options. An extra space gives a new key, while "temperature 0 again" hit the cache. Streaming is stored under a separate key: the model was called once more although there already was an ordinary answer to the same question. Similar but different questions are united by a **semantic cache** based on the [closeness of vectors](../05-embeddings-and-vector-search/overview.en.md); it may return an answer to another question, so it needs a careful threshold.

The lifetime of an entry is set by the storage: the default implementation stores entries without an expiration, so a limit is set by overriding `WriteCacheAsync` or by a Redis setting.

## Tracing

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using System.Diagnostics;
using Microsoft.Extensions.AI;

using ActivityListener listener = new()
{
    ShouldListenTo = source => source.Name == "TeaShop.AI",
    Sample = (ref ActivityCreationOptions<ActivityContext> _) => ActivitySamplingResult.AllDataAndRecorded,
    ActivityStopped = a => Console.WriteLine($"{a.DisplayName}\n  {string.Join("\n  ", a.TagObjects.Select(t => $"{t.Key} = {t.Value}"))}"),
};
ActivitySource.AddActivityListener(listener);

using IChatClient client = new FakeChatClient((_, _) => new(ChatRole.Assistant, "Tomorrow."))
    .AsBuilder().UseOpenTelemetry(sourceName: "TeaShop.AI").Build();
await client.GetResponseAsync("When will order 1042 arrive?", new() { ModelId = "demo", Temperature = 0 });
```

```text
chat demo
  gen_ai.operation.name = chat
  gen_ai.request.model = demo
  gen_ai.provider.name =
  gen_ai.request.temperature = 0
```

The names of the tags `gen_ai.*` are an OpenTelemetry convention, so ready-made dashboards understand them. There is no text of messages among the tags: it will appear with `EnableSensitiveData = true` or the variable `OTEL_INSTRUMENTATION_GENAI_CAPTURE_MESSAGE_CONTENT=true`, together with personal data. In an application the source is connected through `AddSource("TeaShop.AI")`. The layer is placed inside the tools to see every call, or outside to see the whole.

## Gotchas

- A layer with state in a singleton receives simultaneous calls: its fields need synchronization.
- `messages` is an `IEnumerable`: enumerating it twice may run a database query twice. A retrying layer makes a list first.
- A layer that appends a system message to the passed list will add it as many times as there were attempts: create a new list.
- `Dispose` of the pipeline closes the whole stack down to the provider's client.
- `GetService<FunctionInvokingChatClient>()` finds a layer inside a finished pipeline: this is how its presence is checked.
- `AddHttpClient().AddStandardResilienceHandler()` cuts an attempt off after 10 seconds by default: this is too little for a long response of a model.

## Interview questions

<details>
<summary>In which order do the layers run?</summary>


The first one added is the outermost. A request goes from the outside in, a response goes back.


</details>

<details>
<summary>Where to place a cache relative to tools?</summary>


Inside, if the tools read live data. Outside only for constant answers.


</details>

<details>
<summary>Why does the cache hardly ever hit?</summary>


The key is exact: a date in the prompt, identifiers, the history. Separate the constant from the changing.


</details>

<details>
<summary>How to repeat a broken stream?</summary>


Before the first piece with an ordinary retry. After it, start anew and replace the text on the screen.


</details>

<details>
<summary>A singleton or per request?</summary>


The client and stateless layers are singletons. Tools that know the user are created per request.


</details>

<details>
<summary>How to use two models?</summary>


Named registrations: a cheap one sorts, a strong one answers. Or a routing client.


</details>

<details>
<summary>Why is a layer better than an HTTP handler?</summary>


It sees messages, options and usage and does not depend on the provider. An HTTP handler sees codes and headers.


</details>

<details>
<summary>What to write to the log?</summary>


The duration, the model, the tokens, the finish reason, the identifier of the dialog. Texts only deliberately and cleaned.


</details>

<details>
<summary>How to test your own layer?</summary>


A fake client inside, two tests: an ordinary call and streaming.


</details>

<details>
<summary>The fallback model was used. What to check?</summary>


The format of the answer, the support of tools and schemas, the context limit, an alert about the switch.


</details>

## Code review checklist

- Layers are assembled in one place, and the order is explained.
- Your own layer handles streaming and cancellation.
- The cache does not mix customers and does not store live data.
- Retries are limited and not doubled.
- There is no personal data in the log and the traces.
- Per-request tools have not got into a singleton.
- The time limit is calculated for a long response.

## Related materials

- [DI, configuration, logging](../../../csharp/modules/13-di-config-logging/overview.en.md)
- [Observability in .NET](../../../csharp/modules/22-observability/overview.en.md)
- [LLM in production](../../../llm/modules/15-production/overview.en.md)

## Sources

- [ChatClientBuilder](https://learn.microsoft.com/dotnet/api/microsoft.extensions.ai.chatclientbuilder)
- [Semantic conventions for generative AI](https://opentelemetry.io/docs/specs/semconv/gen-ai/)
- [Build resilient HTTP apps](https://learn.microsoft.com/dotnet/core/resilience/http-resilience)
