---
title: "04 · Pipeline and dependency injection: advanced"
lang: en
track: dotnet-ai
kind: module
doc: advanced
slug: 04-pipeline-and-di
part: 1
tags: [dotnet, llm, middleware, dependency-injection, caching, retry]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 04 · Pipeline and dependency injection: advanced

🌐 [Русский](advanced.ru.md) · **English**

**Levels:** [overview](overview.en.md) · [1. Basics](basics.en.md) · **2. Advanced** · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [basics](basics.en.md) · **Time:** ~45 min

The file `FakeChatClient.cs` is from the section ["Preparation"](basics.en.md#preparation).

## A cache and tools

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

var stock = 7;
AIFunction left = AIFunctionFactory.Create(() => stock--, "stock");

foreach (var cacheOutside in new[] { true, false })
{
    stock = 7;
    var modelCalls = 0;
    IChatClient model = new FakeChatClient((messages, _) =>
    {
        modelCalls++;
        return messages[^1].Role == ChatRole.Tool
            ? new(ChatRole.Assistant, $"{((FunctionResultContent)messages[^1].Contents[0]).Result} packs are left")
            : new(ChatRole.Assistant, [new FunctionCallContent("1", "stock")]);
    });
    IDistributedCache cache = new MemoryDistributedCache(Options.Create(new MemoryDistributedCacheOptions()));
    var builder = model.AsBuilder();
    using IChatClient client = cacheOutside
        ? builder.UseDistributedCache(cache).UseFunctionInvocation().Build()
        : builder.UseFunctionInvocation().UseDistributedCache(cache).Build();

    Console.WriteLine($"cache outside the tools: {cacheOutside}");
    for (var i = 0; i < 2; i++)
        Console.WriteLine($"  {await client.GetResponseAsync("How much sencha is left?", new() { Tools = [left] })}");
    Console.WriteLine($"  calls of the model: {modelCalls}");
}
```

```text
cache outside the tools: True
  7 packs are left
  7 packs are left
  calls of the model: 2
cache outside the tools: False
  7 packs are left
  6 packs are left
  calls of the model: 3
```

With the cache outside, the second customer received an outdated stock: the ready answer was remembered together with the result of the tool. With the cache inside, the tool works every time, and separate calls of the model are taken from the cache. In the second round the first request matched and the second one differed in the result, so the model was called three times and not four.

The usual order from the outside in: tracing → tools → cache → retries → model.

## Retries

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package Polly.Core@8.7.0
#:include FakeChatClient.cs
using System.Net;
using Microsoft.Extensions.AI;
using Polly;
using Polly.Retry;

var attempts = 0;
using IChatClient model = new FakeChatClient((_, _) => ++attempts < 3
    ? throw new HttpRequestException("too many requests", null, HttpStatusCode.TooManyRequests)
    : new(ChatRole.Assistant, "Tomorrow."));

ResiliencePipeline retry = new ResiliencePipelineBuilder()
    .AddRetry(new RetryStrategyOptions
    {
        MaxRetryAttempts = 3,
        Delay = TimeSpan.FromMilliseconds(50),              // seconds in production
        BackoffType = DelayBackoffType.Exponential,
        UseJitter = true,
        ShouldHandle = new PredicateBuilder().Handle<HttpRequestException>(e =>
            e.StatusCode is HttpStatusCode.TooManyRequests or >= HttpStatusCode.InternalServerError),
        OnRetry = a => { Console.WriteLine($"attempt {a.AttemptNumber + 1} failed: {a.Outcome.Exception!.Message}"); return default; },
    })
    .AddTimeout(TimeSpan.FromSeconds(30))                   // the limit of one attempt
    .Build();

using IChatClient client = model.AsBuilder().Use(inner => new RetryingChatClient(inner, retry)).Build();
Console.WriteLine(await client.GetResponseAsync("When?"));

sealed class RetryingChatClient(IChatClient inner, ResiliencePipeline retry) : DelegatingChatClient(inner)
{
    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        var list = messages as IList<ChatMessage> ?? [.. messages];   // it will be enumerated several times
        return await retry.ExecuteAsync(
            async token => await base.GetResponseAsync(list, options, token), cancellationToken);
    }
}
```

```text
attempt 1 failed: too many requests
attempt 2 failed: too many requests
Tomorrow.
```

Only temporary failures are repeated: 429, 5xx, a broken connection. A retry will not fix an error 400. A random addition to the pause (jitter) keeps all clients from coming back at the same time. Many provider clients already retry themselves: check the settings, otherwise three attempts will turn into nine.

The layer wraps only the ordinary call. A stream cannot be repeated after the first piece: the customer already sees the beginning.

## A fallback provider

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package Microsoft.Extensions.DependencyInjection@11.0.0
#:property NoWarn=MEAI001
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;

ServiceCollection services = new();
services.AddKeyedChatClient("main", new FakeChatClient((_, _) => throw new HttpRequestException("503")));
services.AddKeyedChatClient("reserve", new FakeChatClient((_, _) => new(ChatRole.Assistant, "answer of the reserve model")));
services.AddChatClient(provider => new OrderedFailoverChatClient(
    [
        provider.GetRequiredKeyedService<IChatClient>("main"),
        provider.GetRequiredKeyedService<IChatClient>("reserve"),
    ], false));

await using var provider = services.BuildServiceProvider();
Console.WriteLine(await provider.GetRequiredService<IChatClient>().GetResponseAsync("Hello"));
```

```text
answer of the reserve model
```

`AddKeyedChatClient` gives a client a name. `OrderedFailoverChatClient` tries the clients in order; the second parameter decides whether to dispose the nested clients — here the container owns them. The class is experimental, hence `NoWarn=MEAI001`. A fallback model answers differently, so prompts are checked on both.

## In a web application

`app.cs`:

```csharp
#:sdk Microsoft.NET.Sdk.Web
#:package Microsoft.Extensions.AI@11.1.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;

var builder = WebApplication.CreateSlimBuilder(args);
builder.Logging.ClearProviders();
builder.WebHost.UseUrls("http://127.0.0.1:0");              // a free port
builder.Services.AddChatClient(new FakeChatClient((messages, _) =>
    new(ChatRole.Assistant, $"Your question: {messages[^1].Text}")));

var app = builder.Build();
app.MapPost("/chat", (Question question, IChatClient client, CancellationToken cancellationToken) =>
    TypedResults.ServerSentEvents(Pieces(client, question.Text, cancellationToken)));
await app.StartAsync();

using HttpClient http = new() { BaseAddress = new(app.Urls.First()) };
var answer = await http.PostAsJsonAsync("/chat", new Question("Where is my tea?"));
Console.WriteLine(answer.Content.Headers.ContentType);
Console.WriteLine((await answer.Content.ReadAsStringAsync()).Trim());
await app.StopAsync();

static async IAsyncEnumerable<string> Pieces(IChatClient client, string question,
    [System.Runtime.CompilerServices.EnumeratorCancellation] CancellationToken cancellationToken)
{
    await foreach (var update in client.GetStreamingResponseAsync(question, cancellationToken: cancellationToken))
        yield return update.Text;
}

record Question(string Text);
```

```text
text/event-stream
data: Your

data: question:

data: Where

data: is

data: my

data: tea?
```

`TypedResults.ServerSentEvents` sends the pieces as they appear: a `data:` line for each. The `CancellationToken` is cancelled when the browser has closed the connection, and the request to the model stops. Response compression and the buffer of a proxy get in the way of streaming; they are turned off for this address.

## Typical mistakes

| Mistake | What it threatens with | The right way |
|---|---|---|
| a cache outside the tools with live data | old stock and statuses | the cache inside |
| a layer only for the ordinary call | streaming goes past it | override both |
| retries both in the client and in a layer | attempts multiply | one place |
| a singleton with a per-request dependency | someone else's data | create the tools in the request |

## Related materials

- [DI, configuration, logging](../../../csharp/modules/13-di-config-logging/overview.en.md)
- [Observability in .NET](../../../csharp/modules/22-observability/overview.en.md)
- [LLM in production](../../../llm/modules/15-production/overview.en.md)

## Sources

- [Custom IChatClient middleware](https://learn.microsoft.com/dotnet/ai/ichatclient)
- [Resilience pipelines (Polly)](https://www.pollydocs.org/pipelines/)
- [Server-sent events in Minimal APIs](https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis/responses)
