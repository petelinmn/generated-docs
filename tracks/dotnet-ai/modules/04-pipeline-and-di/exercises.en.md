---
title: "Exercises: 04 · Pipeline and dependency injection"
lang: en
track: dotnet-ai
kind: module
doc: exercises
slug: 04-pipeline-and-di
part: 1
tags: [dotnet, llm, middleware, dependency-injection, caching, retry]
versions: ".NET 11; Microsoft.Extensions.AI 11.1"
status: draft
updated: 2027-01-01
---

# Exercises: 04 · Pipeline and dependency injection

🌐 [Русский](exercises.ru.md) · **English**

> Solve them yourself; the hints and solutions are in spoilers. The file `FakeChatClient.cs` is from the section ["Preparation"](basics.en.md#preparation).

## 1. A limit for everyone

**Task:** no request of the application may ask for more than 500 tokens of a response, even if the call specifies more.

<details>
<summary>Hint</summary>


`ConfigureOptions` receives a copy of the options.


</details>

<details>
<summary>Solution</summary>


`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;
using IChatClient client = new FakeChatClient((_, options) =>
        new(ChatRole.Assistant, $"limit {options!.MaxOutputTokens}, temperature {options.Temperature}"))
    .AsBuilder()
    .ConfigureOptions(o => o.MaxOutputTokens = Math.Min(o.MaxOutputTokens ?? 500, 500))
    .Build();

Console.WriteLine(await client.GetResponseAsync("Hi"));
Console.WriteLine(await client.GetResponseAsync("Hi", new() { MaxOutputTokens = 100_000, Temperature = 0 }));
```

```text
limit 500, temperature
limit 500, temperature 0
```


</details>

## 2. A length check

**Task:** a layer rejects questions longer than 20 characters both in an ordinary call and in streaming. Use one function.

<details>
<summary>Hint</summary>


The variant of `Use` with the parameter `next`.


</details>

<details>
<summary>Solution</summary>


`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;
using IChatClient client = new FakeChatClient((messages, _) => new(ChatRole.Assistant, $"received: {messages[^1].Text}"))
    .AsBuilder()
    .Use(async (messages, options, next, cancellationToken) =>
    {
        if (messages.Last().Text.Length > 20)
            throw new ArgumentException("The question is too long.");
        await next(messages, options, cancellationToken);
    })
    .Build();

Console.WriteLine(await client.GetResponseAsync("Where is my tea?"));
try { await client.GetResponseAsync(new string('x', 21)); }
catch (ArgumentException error) { Console.WriteLine(error.Message); }
try { await foreach (var _ in client.GetStreamingResponseAsync(new string('x', 21))) { } }
catch (ArgumentException) { Console.WriteLine("streaming is checked too"); }
```

```text
received: Where is my tea?
The question is too long.
streaming is checked too
```


</details>

## 3. Two models

**Task:** a cheap model determines the topic of a letter, a strong one writes the answer. The service gets both from the container.

<details>
<summary>Hint</summary>


`AddKeyedChatClient` and `[FromKeyedServices]`.


</details>

<details>
<summary>Solution</summary>


`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package Microsoft.Extensions.DependencyInjection@11.0.0
#:include FakeChatClient.cs
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;

ServiceCollection services = new();
services.AddKeyedChatClient("cheap", new FakeChatClient((_, _) => new(ChatRole.Assistant, "delivery")));
services.AddKeyedChatClient("smart", new FakeChatClient((_, _) => new(ChatRole.Assistant, "A detailed answer.")));
services.AddTransient<LetterService>();
await using var provider = services.BuildServiceProvider();
Console.WriteLine(await provider.GetRequiredService<LetterService>().ProcessAsync("Where is my tea?"));

sealed class LetterService(
    [FromKeyedServices("cheap")] IChatClient sorter, [FromKeyedServices("smart")] IChatClient writer)
{
    public async Task<string> ProcessAsync(string letter)
    {
        var topic = (await sorter.GetResponseAsync($"Topic of the letter: {letter}")).Text;
        return $"[{topic}] {await writer.GetResponseAsync(letter)}";
    }
}
```

```text
[delivery] A detailed answer.
```


</details>

## 4. At most three at a time

**Task:** the provider allows three simultaneous requests. Write a layer that queues the others and check it with twelve calls.

<details>
<summary>Hint</summary>


`ConcurrencyLimiter` from `System.Threading.RateLimiting`.


</details>

<details>
<summary>Solution</summary>


`app.cs`:

```csharp
#:package Microsoft.Extensions.AI@11.1.0
#:package System.Threading.RateLimiting@11.0.0
#:include FakeChatClient.cs
using System.Threading.RateLimiting;
using Microsoft.Extensions.AI;

int now = 0, most = 0;
using IChatClient client = new LimitedChatClient(new SlowClient(
    new FakeChatClient((_, _) => new(ChatRole.Assistant, "ok")),
    () => most = Math.Max(most, Interlocked.Increment(ref now)), () => Interlocked.Decrement(ref now)), 3);

await Task.WhenAll(Enumerable.Range(0, 12).Select(_ => client.GetResponseAsync("Hi")));
Console.WriteLine($"at most {most} requests at a time");

sealed class LimitedChatClient(IChatClient inner, int limit) : DelegatingChatClient(inner)
{
    private readonly ConcurrencyLimiter _limiter = new(new() { PermitLimit = limit, QueueLimit = 100 });

    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        using var lease = await _limiter.AcquireAsync(1, cancellationToken);
        if (!lease.IsAcquired)
            throw new InvalidOperationException("The queue is full, try later.");
        return await base.GetResponseAsync(messages, options, cancellationToken);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _limiter.Dispose();
        base.Dispose(disposing);
    }
}

sealed class SlowClient(IChatClient inner, Action enter, Action leave) : DelegatingChatClient(inner)
{
    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default)
    {
        enter();
        try { await Task.Delay(50, cancellationToken); return await base.GetResponseAsync(messages, options, cancellationToken); }
        finally { leave(); }
    }
}
```

```text
at most 3 requests at a time
```

For streaming the permit is held until the end of the enumeration — add the second method yourself.


</details>
