---
title: "04 · Pipeline and dependency injection"
lang: en
track: dotnet-ai
kind: module
doc: overview
slug: 04-pipeline-and-di
part: 1
levels: [1, 2, 3, 4]
tags: [dotnet, llm, middleware, dependency-injection, caching, retry]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# 04 · Pipeline and dependency injection

🌐 [Русский](overview.ru.md) · **English**

> Layers are assembled around a model client — cache, log, tools, retries — and the result is registered in the container as an ordinary service.

## In brief

The module is about turning a single model call into a part of an application: with a log, a cache, retries and the model replaced in one place.

## Key ideas

- A layer is an `IChatClient` that wraps another `IChatClient`.
- `AsBuilder()…Build()` assembles the layers; the first one added is the outermost.
- `AddChatClient` registers the pipeline in the container; services ask for `IChatClient`.
- The order of layers changes the behavior: a cache outside the tools remembers live data too.
- Your own layer must handle both the ordinary call and streaming.

## Minimal example

The file `FakeChatClient.cs` from the section "Preparation" of the [basics](basics.en.md) is needed.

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

## When to use it and when not

| Task | Choice |
|---|---|
| one behavior for all calls | a layer |
| a behavior of one place | ordinary code in a service |
| HTTP retries | a setting of the provider or a layer, but not both |

## Material levels

| Level | Contents |
|---|---|
| [1. Basics](basics.en.md) | layers around a client, registration in the container, cache and log |
| [2. Advanced](advanced.en.md) | the order of layers, your own layer, retries, a fallback provider, a web application |
| [3. Expert](expert.en.md) | reference, the cache key, tracing, streaming in layers, gotchas, questions |
| [4. Self-check](quiz.en.md) | quiz and [exercises](exercises.en.md) |
| 5. Runnable examples | not created yet — `/learn dotnet-ai 04-pipeline-and-di level 5` |
| 6. Tests | not created yet — `/learn dotnet-ai 04-pipeline-and-di level 6` |

## Related materials

- [DI, configuration, logging](../../../csharp/modules/13-di-config-logging/overview.en.md)
- [Observability in .NET](../../../csharp/modules/22-observability/overview.en.md)
- [LLM in production](../../../llm/modules/15-production/overview.en.md)
