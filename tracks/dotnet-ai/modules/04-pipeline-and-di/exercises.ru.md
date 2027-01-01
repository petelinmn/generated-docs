---
title: "Упражнения: 04 · Конвейер и внедрение зависимостей"
lang: ru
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

# Упражнения: 04 · Конвейер и внедрение зависимостей

🌐 **Русский** · [English](exercises.en.md)

> Решайте сами; подсказки и решения — под спойлерами. Файл `FakeChatClient.cs` — из раздела [«Подготовка»](basics.ru.md#подготовка).

## 1. Предел для всех

**Задача:** ни один запрос приложения не должен просить больше 500 токенов ответа, даже если в вызове указано больше.

<details>
<summary>Подсказка</summary>


`ConfigureOptions` получает копию настроек.


</details>

<details>
<summary>Решение</summary>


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

## 2. Проверка длины

**Задача:** слой отклоняет вопросы длиннее 20 символов и в обычном вызове, и в стриминге. Используйте одну функцию.

<details>
<summary>Подсказка</summary>


Вариант `Use` с параметром `next`.


</details>

<details>
<summary>Решение</summary>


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

## 3. Две модели

**Задача:** дешёвая модель определяет тему письма, сильная пишет ответ. Сервис получает обе из контейнера.

<details>
<summary>Подсказка</summary>


`AddKeyedChatClient` и `[FromKeyedServices]`.


</details>

<details>
<summary>Решение</summary>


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

## 4. Не больше трёх сразу

**Задача:** поставщик разрешает три одновременных запроса. Напишите слой, который ставит остальные в очередь, и проверьте его двенадцатью вызовами.

<details>
<summary>Подсказка</summary>


`ConcurrencyLimiter` из `System.Threading.RateLimiting`.


</details>

<details>
<summary>Решение</summary>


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

Для стриминга разрешение держат до конца перечисления — добавьте второй метод самостоятельно.


</details>
