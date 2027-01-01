---
title: "04 · Pipeline and dependency injection: basics"
lang: en
track: dotnet-ai
kind: module
doc: basics
slug: 04-pipeline-and-di
part: 1
tags: [dotnet, llm, middleware, dependency-injection, caching, retry]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 04 · Pipeline and dependency injection: basics

🌐 [Русский](basics.ru.md) · **English**

**Levels:** [overview](overview.en.md) · **1. Basics** · [2. Advanced](advanced.en.md) · [3. Expert](expert.en.md) · [4. Quiz](quiz.en.md)

**Prerequisites:** [tool calling](../03-tool-calling/overview.en.md), [dependency injection](../../../csharp/modules/13-di-config-logging/overview.en.md) · **Time:** ~1 h

## What this module is about

In the previous modules the client was created right in the program. In the shop's application dozens of places turn to the model, and all of them need the same: a log, a cache, tools. The `UseFunctionInvocation` layer from [module 03](../03-tool-calling/overview.en.md) is a particular case of a general technique. After the module the reader can:

- assemble a client from layers;
- register it in the container and receive it in a service;
- add a cache and a log without touching the code of the calls.

## Model: a nesting doll

Every doll is an `IChatClient` with the next one inside, and in the very middle there is the model. A request goes from the outside in, a response goes back. Any doll can write something down, change something or answer itself without opening the next one. That is how a cache saves money: the answer is found, and the model is never reached.

```mermaid
flowchart LR
  S["SupportService"] --> C["cache"]
  C --> L["log"]
  L --> M["model"]
  C -. "the answer is ready" .-> S
```

The middleware of a web request in ASP.NET Core is built in the same way.

## Preparation

Next to `app.cs` lies the fake client from [module 01](../01-first-chat/overview.en.md).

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

## The order of layers

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;
using IChatClient model = new FakeChatClient((_, _) =>
{
    Console.WriteLine("    model");
    return new(ChatRole.Assistant, "Tomorrow.");
});

using IChatClient client = model.AsBuilder()
    .Use(inner => new Trace("outer", inner))
    .Use(inner => new Trace("inner", inner))
    .Build();
Console.WriteLine(await client.GetResponseAsync("When will the tea arrive?"));

sealed class Trace(string name, IChatClient inner) : DelegatingChatClient(inner)
{
    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        Console.WriteLine($"  {name}: request");
        var response = await base.GetResponseAsync(messages, options, cancellationToken);
        Console.WriteLine($"  {name}: response");
        return response;
    }
}
```

```text
  outer: request
  inner: request
    model
  inner: response
  outer: response
Tomorrow.
```

The layer added first turned out to be the outermost: it sees the request first and the response last. `DelegatingChatClient` passes all calls inside, and `Trace` adds printing to them.

## In the container

`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package Microsoft.Extensions.Hosting@11.0.0
#:package Microsoft.Extensions.Caching.Memory@11.0.0
#:property PublishAot=false
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder();
builder.Logging.ClearProviders().AddSimpleConsole(o => o.SingleLine = true).SetMinimumLevel(LogLevel.Debug);

builder.Services.AddDistributedMemoryCache();
builder.Services
    .AddChatClient(new FakeChatClient((_, _) =>
    {
        Console.WriteLine("the model is working");          // with a real provider this costs money
        return new(ChatRole.Assistant, "You have 30 days to return the tea.");
    }))
    .UseDistributedCache()
    .UseLogging();
builder.Services.AddSingleton<SupportService>();

using var host = builder.Build();
var support = host.Services.GetRequiredService<SupportService>();
Console.WriteLine(await support.AnswerAsync("How do I return the tea?"));
Console.WriteLine(await support.AnswerAsync("How do I return the tea?"));

sealed class SupportService(IChatClient client)
{
    private static readonly ChatOptions Options = new() { Instructions = "You help customers of a tea shop." };

    public async Task<string> AnswerAsync(string question, CancellationToken cancellationToken = default) =>
        (await client.GetResponseAsync(question, Options, cancellationToken)).Text;
}
```

```text
the model is working
dbug: Microsoft.Extensions.AI.LoggingChatClient[1723383095] GetResponseAsync invoked.
dbug: Microsoft.Extensions.AI.LoggingChatClient[1553703230] GetResponseAsync completed.
You have 30 days to return the tea.
You have 30 days to return the tea.
```

- `AddChatClient` returns the same builder, and the layers are added right at the registration. By default there is one client per application.
- `SupportService` asks for `IChatClient` and knows neither the provider nor the layers. The provider is changed in one place.
- "the model is working" is printed once: the second answer comes from the cache. The cache is the outer layer, so the log is silent the second time too. The console log writes from a separate thread, and its lines may appear below the call itself.
- `UseDistributedCache` finds `IDistributedCache` in the container. For several servers Redis is registered instead of memory.

The log level matters: `Debug` reports only the fact of a call, while `Trace` writes all messages entirely, with the personal data of customers.

## Ready-made layers

| Method | What it does |
|---|---|
| `UseFunctionInvocation` | runs tools |
| `UseDistributedCache` | answers a repeated request from the cache |
| `UseLogging` | writes to the log |
| `UseOpenTelemetry` | tracing and metrics |
| `ConfigureOptions` | sets options for every request |
| `UseChatReducer` | shortens the history |
| `Use(...)` | your own layer |

## When to use it

**Suitable:**

- the same behavior for all calls: a log, limits, tracing;
- changing the model without editing the services;
- a cache of frequent identical questions.

**Not suitable, better take something else:**

- the logic of one scenario → a method of a service;
- the question is always different → an ordinary cache will not work: the key is the exact request;
- a cache of a search or a database → a cache in the tool itself.

| Place for a behavior | Plus | Minus |
|---|---|---|
| a pipeline layer | once for all calls | knows nothing about the scenario |
| a service of the application | knows the scenario | repeated in each one |
| an HTTP handler | sees the network | does not see the messages |

## Try it yourself

<details>
<summary>Swap `UseDistributedCache` and `UseLogging`. What will change in the log?</summary>


The log will be the outer layer and will record both calls, while the model will still work once.


</details>

<details>
<summary>Add a question mark to the end of the second question. How many times will the model work?</summary>


Twice: the cache key is computed from the exact text.


</details>

<details>
<summary>Remove `AddDistributedMemoryCache`. When will the error appear?</summary>


When the client is first taken from the container: there is no `IDistributedCache` service.


</details>

## Beginner mistakes

- ❌ `new` client in every service → ✅ one registration.
- ❌ The history of a dialog in the fields of the singleton `SupportService` → ✅ store it separately for every customer.
- ❌ The `Trace` level on a production server → ✅ `Debug` or `Information`.
- ❌ A cache for answers with personal data → ✅ do not cache or include the customer in the key.

## Summary

- A layer wraps a client; the first one added is the outermost.
- `AddChatClient` makes the pipeline an ordinary service.
- A cache, a log and tools are added with one line each.

**Next:** the fundamentals are complete — the assistant answers, calls methods and is built into an application. But it does not know the rules of the shop written in documents. How to search text by meaning is in [module 05](../05-embeddings-and-vector-search/overview.en.md).

## Related materials

- [DI, configuration, logging](../../../csharp/modules/13-di-config-logging/overview.en.md)
- [Observability in .NET](../../../csharp/modules/22-observability/overview.en.md)
- [LLM in production](../../../llm/modules/15-production/overview.en.md)

## Sources

- [IChatClient: middleware and pipeline](https://learn.microsoft.com/dotnet/ai/ichatclient)
- [Distributed caching](https://learn.microsoft.com/dotnet/core/extensions/caching)
